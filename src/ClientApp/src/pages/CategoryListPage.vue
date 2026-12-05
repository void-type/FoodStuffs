<script lang="ts" setup>
import type { PropType } from 'vue';
import type { LocationQuery } from 'vue-router';
import type { HttpResponse } from '@/api/http-client';
import type { ModalParameters } from '@/models/ModalParameters';
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome';
import { storeToRefs } from 'pinia';
import { computed, watch } from 'vue';
import { useRouter } from 'vue-router';
import AppPageHeading from '@/components/AppPageHeading.vue';
import AppScrollToTop from '@/components/AppScrollToTop.vue';
import AppSearchInput from '@/components/AppSearchInput.vue';
import AppSortableTableHeader from '@/components/AppSortableTableHeader.vue';
import EntityTablePager from '@/components/EntityTablePager.vue';
import TagBadge from '@/components/TagBadge.vue';
import ApiHelper from '@/models/ApiHelper';
import CategoriesListRequest from '@/models/CategoriesListRequest';
import Choices from '@/models/Choices';
import { toBooleanOrNull, toInt, toNumber } from '@/models/FormatHelper';
import TableSortHelper from '@/models/TableSortHelper';
import useAppStore from '@/stores/appStore';
import useCategoryStore from '@/stores/categoryStore';
import useMessageStore from '@/stores/messageStore';

const props = defineProps({
  query: {
    type: Object as PropType<LocationQuery>,
    required: false,
    default: () => ({}),
  },
});

const appStore = useAppStore();
const messageStore = useMessageStore();
const categoryStore = useCategoryStore();
const router = useRouter();
const api = ApiHelper.client;

const { useDarkMode } = storeToRefs(appStore);

const { listResponse, listRequest } = storeToRefs(categoryStore);

const resultCountText = computed(() => {
  const itemSet = listResponse.value;

  const totalCount = itemSet.totalCount || 0;

  // If NaN or less than 0.
  if (!(totalCount > 0)) {
    return 'Found no categories.';
  }

  const base = ((itemSet.page || 0) - 1) * (itemSet.take || 0);
  const start = base + 1;
  const end = base + (itemSet.count || 0);

  return `Showing ${start}-${end} of ${totalCount} categories.`;
});

function navigateSearch() {
  router.push({
    query: categoryStore.currentQueryParams,
  });
}

function resetSearch() {
  categoryStore.listRequest = {
    ...new CategoriesListRequest(),
    take: listRequest.value.take,
    isPagingEnabled: listRequest.value.isPagingEnabled,
  };

  navigateSearch();
}

function startSearch() {
  categoryStore.listRequest = {
    ...listRequest.value,
    page: 1,
  };

  navigateSearch();
}

function changePage(page: number) {
  categoryStore.listRequest = { ...listRequest.value, page };

  navigateSearch();
}

function changeSort(sortBy: string) {
  categoryStore.listRequest = {
    ...listRequest.value,
    ...TableSortHelper.next(listRequest.value, sortBy),
    page: 1,
  };

  navigateSearch();
}

function changeTake(take: number) {
  categoryStore.listRequest = {
    ...listRequest.value,
    isPagingEnabled: toInt(take) > 1,
    take,
    page: 1,
  };

  navigateSearch();
}

function setListRequestFromQuery() {
  categoryStore.listRequest = {
    ...new CategoriesListRequest(),
    ...props.query,
    isUnused: toBooleanOrNull(props.query.isUnused),
    sortDescending: props.query.sortDescending === 'true',
    page: toNumber(Number(props.query.page), 1),
    take: toNumber(Number(props.query.take), Choices.defaultPaginationTake.value),
  };
}

async function onDeleteCategory(id: number | null | undefined) {
  async function deleteCategory() {
    if (!id) {
      return;
    }

    try {
      const response = await api().categoriesDelete({ id });
      await categoryStore.fetchCategoriesList();

      if (response.data.message) {
        messageStore.setSuccessMessage(response.data.message);
      }
    } catch (error) {
      messageStore.setApiFailureMessages(error as HttpResponse<unknown, unknown>);
    }
  }

  const parameters: ModalParameters = {
    title: 'Delete category',
    description: 'Do you really want to delete this category?',
    okAction: () => deleteCategory(),
  };

  appStore.showModal(parameters);
}

watch(
  props,
  async () => {
    setListRequestFromQuery();
    await categoryStore.fetchCategoriesList();
  },
  { immediate: true },
);
</script>

<template>
  <div class="container-xxl">
    <AppPageHeading />
    <div class="mt-3">
      <div class="grid mb-3 gap-sm">
        <div class="g-col-12 g-col-md-6">
          <label for="nameSearch" class="form-label">Name</label>
          <AppSearchInput
            id="nameSearch"
            v-model="listRequest.name"
            @keydown.stop.prevent.enter="startSearch"
            @clear="startSearch"
          />
        </div>
        <div class="g-col-6 g-col-md-3">
          <label class="form-label" for="isUnused">Unused</label>
          <select
            id="isUnused"
            v-model="listRequest.isUnused"
            class="form-select"
            @change="startSearch"
          >
            <option
              v-for="option in Choices.boolean"
              :key="option.value?.toString()"
              :value="option.value"
            >
              {{ option.text }}
            </option>
          </select>
        </div>
      </div>
      <div class="btn-toolbar">
        <button class="btn btn-primary me-2" type="button" @click.stop.prevent="startSearch()">
          Search
        </button>
        <button class="btn btn-secondary me-2" type="button" @click.stop.prevent="resetSearch()">
          Reset
        </button>
        <router-link :to="{ name: 'categoryNew' }" class="btn btn-secondary">
          New
        </router-link>
      </div>
    </div>
    <div class="mt-3">
      {{ resultCountText }}
    </div>
    <table
      v-if="(listResponse.items?.length || 0) > 0"
      class="table mt-4" :class="{ 'table-dark': useDarkMode }"
    >
      <thead>
        <tr>
          <AppSortableTableHeader
            label="Name"
            sort-key="name"
            :sort-by="listRequest.sortBy"
            :sort-descending="listRequest.sortDescending"
            @sort="changeSort"
          />
          <AppSortableTableHeader
            label="Show on cards"
            sort-key="showOnCards"
            :sort-by="listRequest.sortBy"
            :sort-descending="listRequest.sortDescending"
            @sort="changeSort"
          />
          <AppSortableTableHeader
            label="Recipes"
            sort-key="recipeCount"
            :sort-by="listRequest.sortBy"
            :sort-descending="listRequest.sortDescending"
            @sort="changeSort"
          />
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="category in listResponse.items" :key="category.id">
          <td>
            <TagBadge :tag="category" :to="{ name: 'categoryEdit', params: { id: category.id } }" />
          </td>
          <td>
            <template v-if="category.showOnCards">
              <FontAwesomeIcon icon="fa-check" aria-hidden="true" />
              <span class="visually-hidden">Yes</span>
            </template>
            <span v-else class="visually-hidden">No</span>
          </td>
          <td>{{ category.recipeCount }}</td>
          <td>
            <button class="btn btn-sm btn-danger" @click="() => onDeleteCategory(category.id)">
              Delete
            </button>
          </td>
        </tr>
      </tbody>
    </table>
    <EntityTablePager
      v-if="(listResponse.items?.length || 0) > 0"
      :list-request="listRequest"
      :total-count="toInt(listResponse.totalCount)"
      :on-change-page="changePage"
      :on-change-take="changeTake"
    />
  </div>
  <AppScrollToTop />
</template>

<style lang="scss" scoped></style>
