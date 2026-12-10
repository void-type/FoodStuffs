<script lang="ts" setup>
import type { ListUsersResponse } from '@/api/data-contracts';
import type { HttpResponse } from '@/api/http-client';
import type { ModalParameters } from '@/models/ModalParameters';
import { Collapse } from 'bootstrap';
import { computed, nextTick, onMounted, reactive, ref } from 'vue';
import AppPageHeading from '@/components/AppPageHeading.vue';
import useSaveShortcut from '@/composables/useSaveShortcut';
import useUnsavedChangesGuard from '@/composables/useUnsavedChangesGuard';
import ApiHelper from '@/models/ApiHelper';
import DateHelper from '@/models/DateHelper';
import ProblemDetailsHelper from '@/models/ProblemDetailsHelper';
import useAppStore from '@/stores/appStore';
import useMessageStore from '@/stores/messageStore';

const appStore = useAppStore();
const messageStore = useMessageStore();
const api = ApiHelper.client;

const data = reactive({
  users: [] as Array<ListUsersResponse>,
  errors: [] as Array<string>,
  originalEmails: new Map<number, string>(),
  hasDirtyUsers: false,
});

useUnsavedChangesGuard(() => data.hasDirtyUsers);
useSaveShortcut(saveAllDirty);

const searchText = ref('');

const filteredUsers = computed(() => {
  const search = searchText.value.trim().toLowerCase();

  if (!search) {
    return data.users;
  }

  return data.users.filter(u => (u.email || '').toLowerCase().includes(search));
});

function isUserDirty(user: ListUsersResponse): boolean {
  if (user.id === 0) {
    return true;
  }

  const original = data.originalEmails.get(user.id || 0);

  return original !== undefined && original !== user.email;
}

function updateDirtyState() {
  data.hasDirtyUsers = data.users.some(user => isUserDirty(user));
}

function sortUsers() {
  data.users.sort((a, b) => (a.email || '').localeCompare(b.email || ''));
}

async function getUsers() {
  try {
    const response = await api().usersList();
    data.users = response.data;
    sortUsers();
    data.originalEmails = new Map(data.users.map(u => [u.id || 0, u.email || '']));
    updateDirtyState();
  } catch (error) {
    messageStore.setApiFailureMessages(error as HttpResponse<unknown, unknown>);
  }
}

async function newUser() {
  if (data.users.some(u => u.id === 0)) {
    return;
  }

  data.users.unshift({ id: 0, email: '' });
  updateDirtyState();

  await nextTick();
  const collapseEl = document.getElementById('collapse-0');
  if (collapseEl) {
    new Collapse(collapseEl, { toggle: false }).show();
  }
}

async function reallyDeleteUser(user: ListUsersResponse) {
  try {
    const response = await api().usersDelete({ id: user.id || 0 });
    if (response.data.message) {
      messageStore.setSuccessMessage(response.data.message);
    }

    await getUsers();
  } catch (error) {
    messageStore.setApiFailureMessages(error as HttpResponse<unknown, unknown>);
  }
}

function deleteUser(user: ListUsersResponse) {
  const parameters: ModalParameters = {
    title: 'Delete user',
    description: `Do you really want to delete ${user.email}? They won't be able to sign in.`,
    okAction: () => reallyDeleteUser(user),
  };

  appStore.showModal(parameters);
}

async function saveUser(user: ListUsersResponse): Promise<boolean> {
  data.errors = [];

  try {
    const response = await api().usersSave({ id: user.id || 0, email: user.email || '' });
    if (response.data.message) {
      messageStore.setSuccessMessage(response.data.message);
    }

    // The server normalizes the email, so reload to show what was saved.
    await getUsers();
    return true;
  } catch (error) {
    const response = error as HttpResponse<unknown, unknown>;
    messageStore.setApiFailureMessages(response);

    ProblemDetailsHelper.fieldFailuresFrom(response.error)
      .forEach(x => data.errors.push(`${x.uiHandle}-${user.id}`));
    return false;
  }
}

async function saveAllDirty() {
  for (const user of data.users.filter(u => isUserDirty(u))) {
    if (!await saveUser(user)) {
      break;
    }
  }
}

onMounted(getUsers);
</script>

<template>
  <div class="container-xxl">
    <AppPageHeading />
    <p class="text-muted">
      Anyone listed here can sign in and use the app. Add the email they sign in with.
    </p>
    <div class="mt-4">
      <button
        class="btn btn-primary"
        :disabled="!data.hasDirtyUsers"
        @click="saveAllDirty()"
      >
        Save All
      </button>
      <button class="btn btn-secondary ms-2" @click="newUser()">
        New
      </button>
      <div class="mt-3">
        <label for="userSearch" class="form-label visually-hidden">Search</label>
        <input
          id="userSearch"
          v-model="searchText"
          type="search"
          inputmode="search"
          class="form-control"
          placeholder="Search users..."
        >
      </div>
      <div id="usersAccordion" class="accordion mt-3">
        <div v-for="user in filteredUsers" :key="user.id" class="accordion-item">
          <h2 :id="`heading-${user.id}`" class="accordion-header">
            <button
              class="accordion-button collapsed"
              type="button"
              data-bs-toggle="collapse"
              :data-bs-target="`#collapse-${user.id}`"
              :aria-expanded="false"
              :aria-controls="`collapse-${user.id}`"
            >
              <div class="d-flex align-items-center w-100">
                <span class="me-auto">
                  {{ user.email || "New user" }}<span
                    v-if="isUserDirty(user)"
                    class="badge bg-warning text-dark ms-2"
                    role="button"
                    @click.stop="saveUser(user)"
                  >Unsaved</span>
                </span>
                <small v-if="user.displayName" class="text-muted me-3">{{ user.displayName }}</small>
              </div>
            </button>
          </h2>
          <div
            :id="`collapse-${user.id}`"
            class="accordion-collapse collapse"
            :aria-labelledby="`heading-${user.id}`"
            data-bs-parent="#usersAccordion"
          >
            <div class="accordion-body">
              <div class="grid gap-sm">
                <div class="g-col-12 g-col-md-6 g-col-lg-4">
                  <label :for="`email-${user.id}`" class="form-label">Email</label>
                  <input
                    :id="`email-${user.id}`"
                    v-model="user.email"
                    required
                    type="email"
                    class="form-control form-control-sm"
                    :class="{
                      'is-invalid': data.errors.includes(`email-${user.id}`),
                    }"
                    @input="updateDirtyState"
                  >
                </div>
                <div v-if="user.id" class="g-col-12">
                  <small class="text-muted">
                    {{ user.lastSignInOn ? `Last signed in ${DateHelper.dateTimeForView(user.lastSignInOn)}` : 'Has not signed in yet.' }}
                  </small>
                </div>
                <div class="g-col-12">
                  <div class="btn-toolbar">
                    <button class="btn btn-sm btn-primary me-2" @click="saveUser(user)">
                      Save
                    </button>
                    <button
                      v-if="user.id"
                      class="btn btn-sm btn-danger ms-auto"
                      @click="deleteUser(user)"
                    >
                      Delete
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
        <div v-if="data.users.length < 1" class="text-center mt-4">
          No users.
        </div>
        <div v-else-if="filteredUsers.length < 1" class="text-center mt-4">
          No users match your search.
        </div>
      </div>
    </div>
  </div>
</template>

<style lang="scss" scoped></style>
