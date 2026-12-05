<script lang="ts" setup>
import type { PropType } from 'vue';
import type { LocationQuery } from 'vue-router';
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome';
import { storeToRefs } from 'pinia';
import { computed, nextTick, onUnmounted, ref, watch } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import AppPageHeading from '@/components/AppPageHeading.vue';
import AppScrollToTop from '@/components/AppScrollToTop.vue';
import AppSearchInput from '@/components/AppSearchInput.vue';
import EntityTablePager from '@/components/EntityTablePager.vue';
import RecipeCard from '@/components/RecipeCard.vue';
import RecipeSearchCategoriesFilter from '@/components/RecipeSearchCategoriesFilter.vue';
import RecipeSearchGroceryItemsFilter from '@/components/RecipeSearchGroceryItemsFilter.vue';
import Choices from '@/models/Choices';
import { toBooleanOrNull, toInt, toNumber, toNumberOrNull } from '@/models/FormatHelper';
import RecipesSearchRequest from '@/models/RecipesSearchRequest';
import useRecipeStore from '@/stores/recipeStore';

const props = defineProps({
  query: {
    type: Object as PropType<LocationQuery>,
    required: false,
    default: () => ({}),
  },
});

const recipeStore = useRecipeStore();
const router = useRouter();
const route = useRoute();

const { listResponse, listRequest, listFacets, usePagedResults, accumulatedItems, accumulatedItemsQueryKey, accumulatedPage } = storeToRefs(recipeStore);
const { sortOptions } = Choices;

const categoriesFilterModel = ref({
  categories: [] as Array<number>,
  matchAllCategories: false,
});

const groceryItemsFilterModel = ref({
  groceryItemIds: [] as Array<number>,
  matchAllGroceryItems: false,
});

const isFetchingMore = ref(false);
const loadMoreTriggerElement = ref<Element | undefined>();
let loadMoreObserver: IntersectionObserver | null = null;
let isSettingFromQuery = false;

const displayedItems = computed(() => {
  if (usePagedResults.value) {
    return listResponse.value.items;
  }
  return accumulatedItems.value;
});

const hasMoreResults = computed(() => {
  const totalCount = listResponse.value.totalCount || 0;
  const take = listRequest.value.take || listResponse.value.take || 1;

  return accumulatedItems.value.length < totalCount
    && accumulatedPage.value * take < totalCount;
});

// The observer only fires when visibility changes, so re-observe to get a fresh check
// in case the trigger is still in view after new items were added.
async function recheckLoadMoreTrigger() {
  await nextTick();

  if (loadMoreObserver && loadMoreTriggerElement.value) {
    loadMoreObserver.unobserve(loadMoreTriggerElement.value);
    loadMoreObserver.observe(loadMoreTriggerElement.value);
  }
}

async function fetchNextPage() {
  if (isFetchingMore.value || !hasMoreResults.value) {
    return;
  }

  isFetchingMore.value = true;
  const pageBefore = accumulatedPage.value;

  try {
    // Page isn't in the URL for infinite scroll, so it can't be derived from listRequest after going back.
    recipeStore.setListRequest({
      ...listRequest.value,
      page: pageBefore + 1,
    });

    await recipeStore.fetchRecipesList();
  } finally {
    isFetchingMore.value = false;
  }

  // Skip on failure so a persistent error doesn't loop.
  if (accumulatedPage.value > pageBefore) {
    await recheckLoadMoreTrigger();
  }
}

function setupLoadMoreObserver() {
  if (!loadMoreTriggerElement.value) {
    return;
  }

  loadMoreObserver = new IntersectionObserver(
    async (entries) => {
      if (entries.some(entry => entry.isIntersecting)) {
        await fetchNextPage();
      }
    },
    {
      // Start loading before the user reaches the bottom.
      rootMargin: '0px 0px 400px 0px',
      threshold: 0,
    },
  );

  loadMoreObserver.observe(loadMoreTriggerElement.value);
}

function tearDownLoadMoreObserver() {
  if (loadMoreObserver) {
    loadMoreObserver.disconnect();
    loadMoreObserver = null;
  }
}

const resultCountText = computed(() => {
  const itemSet = listResponse.value;

  const totalCount = itemSet.totalCount || 0;

  // If NaN or less than 0.
  if (!(totalCount > 0)) {
    return 'Found no recipes.';
  }

  if (!usePagedResults.value) {
    return `Found ${totalCount} recipes.`;
  }

  const base = ((itemSet.page || 0) - 1) * (itemSet.take || 0);
  const start = base + 1;
  const end = base + (itemSet.count || 0);

  return `Showing ${start}-${end} of ${totalCount} recipes.`;
});

function navigateSearch(toResults: boolean) {
  const routeParams = {
    query: recipeStore.currentQueryParams,
    hash: undefined as string | undefined,
  };

  if (toResults) {
    routeParams.hash = '#search-results';
  }
  router.push(routeParams);
}

function resetSearch() {
  recipeStore.setListRequest({
    ...new RecipesSearchRequest(),
    take: listRequest.value.take,
    isPagingEnabled: listRequest.value.isPagingEnabled,
  });

  recipeStore.resetAccumulatedItems();

  // selectedCategories gets its new value from query params.

  navigateSearch(false);
}

function startSearchNoHash() {
  recipeStore.setListRequest({
    ...listRequest.value,
    page: 1,
  });

  recipeStore.resetAccumulatedItems();

  navigateSearch(false);
}

function startSearch() {
  recipeStore.setListRequest({
    ...listRequest.value,
    page: 1,
  });

  recipeStore.resetAccumulatedItems();

  navigateSearch(true);
}

function changePage(page: number) {
  recipeStore.setListRequest({ ...listRequest.value, page });

  navigateSearch(true);
}

function changeTake(take: number) {
  recipeStore.setListRequest({
    ...listRequest.value,
    isPagingEnabled: toInt(take) > 1,
    take,
    page: 1,
  });

  navigateSearch(true);
}

function changeSort(event: Event) {
  const { value } = event.target as HTMLSelectElement;

  recipeStore.setListRequest({
    ...listRequest.value,
    sortBy: value,
    page: 1,
  });

  navigateSearch(false);
}

function setListRequestFromQuery() {
  const categories
    = props.query.categories
      ?.toString()
      ?.split(',')
      .flatMap((x) => {
        const n = toNumberOrNull(x);
        return n
          ? [n]
          : [];
      }) || [];

  categoriesFilterModel.value.categories = categories;
  categoriesFilterModel.value.matchAllCategories = props.query.matchAllCategories === 'true';

  const groceryItemIds
    = props.query.groceryItemIds
      ?.toString()
      ?.split(',')
      .flatMap((x) => {
        const n = toNumberOrNull(x);
        return n
          ? [n]
          : [];
      }) || [];

  groceryItemsFilterModel.value.groceryItemIds = groceryItemIds;
  groceryItemsFilterModel.value.matchAllGroceryItems = props.query.matchAllGroceryItems === 'true';

  const page = toNumber(Number(props.query.page), 1);

  if (page > 1) {
    usePagedResults.value = true;
  }

  recipeStore.setListRequest({
    ...new RecipesSearchRequest(),
    ...props.query,
    isForMealPlanning: toBooleanOrNull(props.query.isForMealPlanning, new RecipesSearchRequest().isForMealPlanning),
    categories,
    groceryItemIds,
    page,
    take: toNumber(Number(props.query.take), Choices.defaultPaginationTake.value),
  });
}

const categoryFacets = computed(() => {
  return listFacets.value.find(x => x.fieldName === 'Categories')?.values || [];
});

const groceryItemFacets = computed(() => {
  return listFacets.value.find(x => x.fieldName === 'GroceryItemRelations')?.values || [];
});

const mealPlanningFilterText = computed(() => {
  const choiceString = Choices.getBooleanChoiceText(listRequest.value.isForMealPlanning);
  return choiceString === 'All'
    ? ''
    : ` (${choiceString})`;
});

const activeFilterCount = computed(() => {
  let count = 0;

  if (listRequest.value.isForMealPlanning !== null && typeof listRequest.value.isForMealPlanning !== 'undefined') {
    count += 1;
  }

  if (categoriesFilterModel.value.categories.length > 0) {
    count += 1;
  }

  if (groceryItemsFilterModel.value.groceryItemIds.length > 0) {
    count += 1;
  }

  return count;
});

function getMealFacetCount(facetValue: boolean | null) {
  if (facetValue == null) {
    return null;
  }

  const count
    = recipeStore.listFacets
      .find(x => x.fieldName === 'IsForMealPlanning')
      ?.values
      ?.find(x => x.fieldValue?.toLowerCase() === facetValue.toString().toLowerCase())
      ?.count || 0;

  return ` (${count})`;
}

watch(usePagedResults, async (paged) => {
  if (isSettingFromQuery) {
    return;
  }

  if (paged) {
    recipeStore.setListRequest({
      ...listRequest.value,
      page: 1,
    });

    await recipeStore.fetchRecipesList();
  }

  navigateSearch(false);
});

watch(
  categoriesFilterModel,
  () => {
    const { categories, matchAllCategories } = listRequest.value;

    const initialModel = {
      categories,
      matchAllCategories,
    };

    if (JSON.stringify(initialModel) !== JSON.stringify(categoriesFilterModel.value)) {
      recipeStore.setListRequest({
        ...listRequest.value,
        ...categoriesFilterModel.value,
        page: 1,
      });

      navigateSearch(false);
    }
  },
  { deep: true },
);

watch(
  groceryItemsFilterModel,
  () => {
    const { groceryItemIds, matchAllGroceryItems } = listRequest.value;

    const initialModel = {
      groceryItemIds,
      matchAllGroceryItems,
    };

    if (JSON.stringify(initialModel) !== JSON.stringify(groceryItemsFilterModel.value)) {
      recipeStore.setListRequest({
        ...listRequest.value,
        ...groceryItemsFilterModel.value,
        page: 1,
      });

      navigateSearch(false);
    }
  },
  { deep: true },
);

watch(
  props,
  async () => {
    isSettingFromQuery = true;
    setListRequestFromQuery();

    const queryKey = JSON.stringify(props.query);
    const isRestoringFromBack = !usePagedResults.value
      && queryKey === accumulatedItemsQueryKey.value
      && accumulatedItems.value.length > 0;

    if (!isRestoringFromBack) {
      recipeStore.resetAccumulatedItems();
      await recipeStore.fetchRecipesList();
      recipeStore.setAccumulatedItemsQueryKey(queryKey);
    }

    isSettingFromQuery = false;
  },
  { immediate: true },
);

watch(loadMoreTriggerElement, (el) => {
  tearDownLoadMoreObserver();
  if (el) {
    setupLoadMoreObserver();
  }
});

onUnmounted(() => {
  tearDownLoadMoreObserver();
});
</script>

<template>
  <div class="container-xxl">
    <AppPageHeading />
    <div id="skip-filters" class="container-xxl visually-hidden-focusable">
      <router-link
        class="d-inline-flex p-2 m-1"
        :to="{ hash: '#search-results', query: route.query }"
      >
        Skip to search results
      </router-link>
    </div>

    <!-- Two column layout -->
    <div class="search-page-grid mt-3">
      <!-- Left rail filters - desktop only -->
      <div class="d-none d-lg-block">
        <div class="mb-3">
          <span id="isForMealPlanningLabelDesktop" class="form-label d-block mb-1">For Meal Planning{{ mealPlanningFilterText }}</span>
          <div class="btn-group" role="group" aria-labelledby="isForMealPlanningLabelDesktop">
            <template v-for="option in Choices.boolean" :key="option.value?.toString()">
              <input
                :id="`isForMealPlanning-desktop-${option.value}`"
                v-model="listRequest.isForMealPlanning"
                class="btn-check"
                type="radio"
                name="isForMealPlanning_Desktop"
                autocomplete="off"
                :value="option.value"
                @change="startSearchNoHash"
              >
              <label
                class="btn btn-outline-secondary btn-sm"
                :for="`isForMealPlanning-desktop-${option.value}`"
              >
                {{ option.text }}{{ getMealFacetCount(option.value) }}
              </label>
            </template>
          </div>
        </div>
        <div class="mb-3">
          <ul id="filterTabsDesktop" class="nav nav-tabs nav-justified" role="tablist" aria-label="Filters">
            <li class="nav-item" role="presentation">
              <button
                id="categoriesTabDesktop"
                class="nav-link active"
                data-bs-toggle="tab"
                data-bs-target="#categoriesTabPaneDesktop"
                type="button"
                role="tab"
                aria-controls="categoriesTabPaneDesktop"
                aria-selected="true"
              >
                Categories<span v-if="categoriesFilterModel.categories.length"> ({{ categoriesFilterModel.categories.length }})</span>
              </button>
            </li>
            <li class="nav-item" role="presentation">
              <button
                id="groceryItemsTabDesktop"
                class="nav-link"
                data-bs-toggle="tab"
                data-bs-target="#groceryItemsTabPaneDesktop"
                type="button"
                role="tab"
                aria-controls="groceryItemsTabPaneDesktop"
                aria-selected="false"
              >
                Grocery Items<span v-if="groceryItemsFilterModel.groceryItemIds.length"> ({{ groceryItemsFilterModel.groceryItemIds.length }})</span>
              </button>
            </li>
          </ul>
          <div class="tab-content border border-top-0 rounded-bottom p-3">
            <RecipeSearchCategoriesFilter
              v-model="categoriesFilterModel"
              :facet-values="categoryFacets"
              tab-pane-id="categoriesTabPaneDesktop"
              active
            />
            <RecipeSearchGroceryItemsFilter
              v-model="groceryItemsFilterModel"
              :facet-values="groceryItemFacets"
              tab-pane-id="groceryItemsTabPaneDesktop"
            />
          </div>
        </div>
        <div class="d-flex gap-3">
          <div class="form-check form-switch mb-0">
            <label class="form-check-label" for="usePagedResultsDesktop">Paged</label>
            <input
              id="usePagedResultsDesktop"
              v-model="usePagedResults"
              :checked="usePagedResults"
              class="form-check-input"
              type="checkbox"
            >
          </div>
        </div>
      </div>

      <!-- Main content area -->
      <div class="recipe-grid-container">
        <div class="grid mb-3 gap-sm">
          <div class="g-col-12 g-col-lg-9 d-flex gap-2">
            <div class="flex-grow-1">
              <label for="searchText" class="form-label visually-hidden">Search</label>
              <AppSearchInput
                id="searchText"
                v-model="listRequest.searchText"
                type="search"
                inputmode="search"
                enterkeyhint="search"
                placeholder="Search..."
                @keydown.stop.prevent.enter="startSearch"
                @clear="startSearch"
              />
            </div>
            <button
              class="btn btn-outline-secondary flex-shrink-0 d-lg-none position-relative"
              type="button"
              data-bs-toggle="offcanvas"
              data-bs-target="#recipeSearchOptions"
              aria-controls="recipeSearchOptions"
              aria-label="Sort and Filters"
            >
              <FontAwesomeIcon icon="fa-filter" />
              <span
                v-if="activeFilterCount > 0"
                class="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-primary"
              >
                {{ activeFilterCount }}
                <span class="visually-hidden">active filters</span>
              </span>
            </button>
          </div>
          <div class="g-col-12 g-col-lg-3 d-none d-lg-block">
            <label for="recipeSort" class="form-label visually-hidden">Sort</label>
            <select
              id="recipeSort"
              :value="listRequest.sortBy"
              name="recipeSort"
              class="form-select"
              aria-label="Sort recipes by"
              @change="changeSort"
            >
              <option
                v-for="sortOption in sortOptions"
                :key="sortOption.value"
                :value="sortOption.value"
              >
                {{ sortOption.text }}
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
          <router-link :to="{ name: 'recipeNew' }" class="btn btn-secondary">
            New
          </router-link>
        </div>

        <Teleport to="body">
          <div
            id="recipeSearchOptions"
            class="offcanvas offcanvas-end"
            tabindex="-1"
            aria-labelledby="recipeSearchOptionsLabel"
          >
            <div class="offcanvas-header">
              <h5 id="recipeSearchOptionsLabel" class="offcanvas-title">
                Sort &amp; Filters
              </h5>
              <button
                type="button"
                class="btn-close"
                data-bs-dismiss="offcanvas"
                aria-label="Close"
              />
            </div>
            <div class="offcanvas-body">
              <div class="mb-3">
                <label for="recipeSortMobile" class="form-label">Sort</label>
                <select
                  id="recipeSortMobile"
                  :value="listRequest.sortBy"
                  name="recipeSortMobile"
                  class="form-select"
                  aria-label="Sort recipes by"
                  @change="changeSort"
                >
                  <option
                    v-for="sortOption in sortOptions"
                    :key="sortOption.value"
                    :value="sortOption.value"
                  >
                    {{ sortOption.text }}
                  </option>
                </select>
              </div>

              <!-- Mobile filters - only visible on screens smaller than lg, otherwise shown in the left rail -->
              <div class="d-lg-none">
                <div class="mb-3">
                  <span id="isForMealPlanningLabel" class="form-label d-block mb-1">For Meal Planning{{ mealPlanningFilterText }}</span>
                  <div class="btn-group" role="group" aria-labelledby="isForMealPlanningLabel">
                    <template v-for="option in Choices.boolean" :key="option.value?.toString()">
                      <input
                        :id="`isForMealPlanning-${option.value}`"
                        v-model="listRequest.isForMealPlanning"
                        class="btn-check"
                        type="radio"
                        name="isForMealPlanning"
                        autocomplete="off"
                        :value="option.value"
                        @change="startSearchNoHash"
                      >
                      <label class="btn btn-outline-secondary btn-sm" :for="`isForMealPlanning-${option.value}`">
                        {{ option.text }}{{ getMealFacetCount(option.value) }}
                      </label>
                    </template>
                  </div>
                </div>
                <ul id="filterTabsMobile" class="nav nav-tabs nav-justified" role="tablist" aria-label="Filters">
                  <li class="nav-item" role="presentation">
                    <button
                      id="categoriesTabMobile"
                      class="nav-link active"
                      data-bs-toggle="tab"
                      data-bs-target="#categoriesTabPaneMobile"
                      type="button"
                      role="tab"
                      aria-controls="categoriesTabPaneMobile"
                      aria-selected="true"
                    >
                      Categories<span v-if="categoriesFilterModel.categories.length"> ({{ categoriesFilterModel.categories.length }})</span>
                    </button>
                  </li>
                  <li class="nav-item" role="presentation">
                    <button
                      id="groceryItemsTabMobile"
                      class="nav-link"
                      data-bs-toggle="tab"
                      data-bs-target="#groceryItemsTabPaneMobile"
                      type="button"
                      role="tab"
                      aria-controls="groceryItemsTabPaneMobile"
                      aria-selected="false"
                    >
                      Grocery Items<span v-if="groceryItemsFilterModel.groceryItemIds.length"> ({{ groceryItemsFilterModel.groceryItemIds.length }})</span>
                    </button>
                  </li>
                </ul>
                <div class="tab-content border border-top-0 rounded-bottom p-3 mb-3">
                  <RecipeSearchCategoriesFilter
                    v-model="categoriesFilterModel"
                    :facet-values="categoryFacets"
                    tab-pane-id="categoriesTabPaneMobile"
                    active
                  />
                  <RecipeSearchGroceryItemsFilter
                    v-model="groceryItemsFilterModel"
                    :facet-values="groceryItemFacets"
                    tab-pane-id="groceryItemsTabPaneMobile"
                  />
                </div>
              </div>

              <!-- View toggles - only visible on screens smaller than lg, otherwise shown in the left rail -->
              <div class="d-flex gap-3 d-lg-none">
                <div class="form-check form-switch mb-0">
                  <label class="form-check-label" for="usePagedResults">Paged</label>
                  <input
                    id="usePagedResults"
                    v-model="usePagedResults"
                    :checked="usePagedResults"
                    class="form-check-input"
                    type="checkbox"
                  >
                </div>
              </div>
            </div>
          </div>
        </Teleport>

        <div id="search-results" class="mt-3">
          <small class="text-muted">{{ resultCountText }}</small>
        </div>
        <div class="grid mt-3">
          <RecipeCard
            v-for="(recipe, i) in displayedItems"
            :key="recipe.id"
            :recipe="recipe"
            :lazy="i > 6"
            class="recipe-grid-item"
          />
        </div>
        <div v-if="!usePagedResults" ref="loadMoreTriggerElement" class="m-0" />
        <div v-if="!usePagedResults && isFetchingMore" class="m-0 mt-4 text-center">
          <div class="spinner-border m-0" role="status">
            <span class="visually-hidden">Loading...</span>
          </div>
        </div>
        <div v-if="!usePagedResults && hasMoreResults && !isFetchingMore" class="m-0 mt-4 text-center">
          <button type="button" class="btn btn-outline-secondary" @click="fetchNextPage()">
            Load more
          </button>
        </div>
        <EntityTablePager
          v-if="(listResponse.items?.length || 0) > 0 && usePagedResults"
          :list-request="listRequest"
          :total-count="toInt(listResponse.totalCount)"
          :on-change-page="changePage"
          :on-change-take="changeTake"
        />
      </div>
    </div>
  </div>
  <AppScrollToTop />
</template>
