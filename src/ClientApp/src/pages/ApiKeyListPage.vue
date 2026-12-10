<script lang="ts" setup>
import type { ListApiKeysResponse } from '@/api/data-contracts';
import type { HttpResponse } from '@/api/http-client';
import type { ModalParameters } from '@/models/ModalParameters';
import { Collapse } from 'bootstrap';
import { nextTick, onMounted, reactive } from 'vue';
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
  keys: [] as Array<ListApiKeysResponse>,
  errors: [] as Array<string>,
  createdKey: '',
  createdKeyName: '',
  hasCopied: false,
});

const hasNewKey = () => data.keys.some(k => k.id === 0 && (k.name || '').trim().length > 0);

useUnsavedChangesGuard(hasNewKey);
useSaveShortcut(saveNew);

async function getKeys() {
  try {
    const response = await api().apiKeysList();
    data.keys = response.data;
  } catch (error) {
    messageStore.setApiFailureMessages(error as HttpResponse<unknown, unknown>);
  }
}

async function newKey() {
  if (data.keys.some(k => k.id === 0)) {
    return;
  }

  data.keys.unshift({
    id: 0,
    name: '',
    keyPrefix: '',
    createdBy: '',
    createdOn: new Date().toISOString(),
  });

  await nextTick();
  const collapseEl = document.getElementById('collapse-0');
  if (collapseEl) {
    new Collapse(collapseEl, { toggle: false }).show();
  }
}

async function createKey(key: ListApiKeysResponse): Promise<boolean> {
  data.errors = [];

  try {
    const response = await api().apiKeysCreate({ name: key.name || '' });
    if (response.data.message) {
      messageStore.setSuccessMessage(response.data.message);
    }

    data.createdKey = response.data.key || '';
    data.createdKeyName = key.name || '';
    data.hasCopied = false;

    await getKeys();
    return true;
  } catch (error) {
    const response = error as HttpResponse<unknown, unknown>;
    messageStore.setApiFailureMessages(response);

    ProblemDetailsHelper.fieldFailuresFrom(response.error)
      .forEach(x => data.errors.push(`${x.uiHandle}-${key.id}`));
    return false;
  }
}

async function saveNew() {
  const key = data.keys.find(k => k.id === 0);

  if (key) {
    await createKey(key);
  }
}

async function copyKey() {
  await navigator.clipboard.writeText(data.createdKey);
  data.hasCopied = true;
}

function dismissKey() {
  data.createdKey = '';
  data.createdKeyName = '';
}

async function reallyDeleteKey(key: ListApiKeysResponse) {
  try {
    const response = await api().apiKeysDelete({ id: key.id || 0 });
    if (response.data.message) {
      messageStore.setSuccessMessage(response.data.message);
    }

    await getKeys();
  } catch (error) {
    messageStore.setApiFailureMessages(error as HttpResponse<unknown, unknown>);
  }
}

function deleteKey(key: ListApiKeysResponse) {
  const parameters: ModalParameters = {
    title: 'Delete API key',
    description: `Do you really want to delete ${key.name}? Anything using it will stop working.`,
    okAction: () => reallyDeleteKey(key),
  };

  appStore.showModal(parameters);
}

onMounted(getKeys);
</script>

<template>
  <div class="container-xxl">
    <AppPageHeading />
    <p class="text-muted">
      API keys let scripts and integrations call the API without signing in. Send the key in the <code>X-Api-Key</code> header.
    </p>
    <div
      v-if="data.createdKey"
      class="alert alert-success"
      role="status"
    >
      <p class="mb-2">
        <strong>{{ data.createdKeyName }}</strong> was created. Copy the key now. It can't be shown again.
      </p>
      <div class="input-group">
        <input
          id="createdKey"
          type="text"
          readonly
          class="form-control font-monospace"
          :value="data.createdKey"
          aria-label="New API key"
          @focus="($event.target as HTMLInputElement).select()"
        >
        <button class="btn btn-outline-secondary" type="button" @click="copyKey()">
          {{ data.hasCopied ? 'Copied' : 'Copy' }}
        </button>
        <button class="btn btn-outline-secondary" type="button" @click="dismissKey()">
          Done
        </button>
      </div>
    </div>
    <div class="mt-4">
      <button class="btn btn-secondary" @click="newKey()">
        New
      </button>
      <div id="apiKeysAccordion" class="accordion mt-3">
        <div v-for="key in data.keys" :key="key.id" class="accordion-item">
          <h2 :id="`heading-${key.id}`" class="accordion-header">
            <button
              class="accordion-button collapsed"
              type="button"
              data-bs-toggle="collapse"
              :data-bs-target="`#collapse-${key.id}`"
              :aria-expanded="false"
              :aria-controls="`collapse-${key.id}`"
            >
              <div class="d-flex align-items-center w-100">
                <span class="me-auto">{{ key.name || "New API key" }}</span>
                <code v-if="key.keyPrefix" class="me-3">{{ key.keyPrefix }}…</code>
              </div>
            </button>
          </h2>
          <div
            :id="`collapse-${key.id}`"
            class="accordion-collapse collapse"
            :aria-labelledby="`heading-${key.id}`"
            data-bs-parent="#apiKeysAccordion"
          >
            <div class="accordion-body">
              <div v-if="!key.id" class="grid gap-sm">
                <div class="g-col-12 g-col-md-6 g-col-lg-4">
                  <label :for="`name-${key.id}`" class="form-label">Name</label>
                  <input
                    :id="`name-${key.id}`"
                    v-model="key.name"
                    required
                    type="text"
                    maxlength="200"
                    class="form-control form-control-sm"
                    placeholder="What will use this key?"
                    :class="{
                      'is-invalid': data.errors.includes(`name-${key.id}`),
                    }"
                  >
                </div>
                <div class="g-col-12">
                  <button class="btn btn-sm btn-primary" @click="createKey(key)">
                    Create
                  </button>
                </div>
              </div>
              <div v-else class="grid gap-sm">
                <div class="g-col-12">
                  <div>
                    <small>Created: {{ DateHelper.dateTimeForView(key.createdOn) }} by {{ key.createdBy }}</small>
                  </div>
                  <div>
                    <small>
                      {{ key.lastUsedOn ? `Last used ${DateHelper.dateTimeForView(key.lastUsedOn)}` : 'Never used.' }}
                    </small>
                  </div>
                </div>
                <div class="g-col-12">
                  <div class="btn-toolbar">
                    <button class="btn btn-sm btn-danger ms-auto" @click="deleteKey(key)">
                      Delete
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
        <div v-if="data.keys.length < 1" class="text-center mt-4">
          No API keys.
        </div>
      </div>
    </div>
  </div>
</template>

<style lang="scss" scoped></style>
