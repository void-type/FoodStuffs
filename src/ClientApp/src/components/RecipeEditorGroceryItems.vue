<script lang="ts" setup>
import type { PropType } from 'vue';
import type { SearchGroceryItemsResultItem } from '@/api/data-contracts';
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome';
import { Collapse } from 'bootstrap';
import { computed, nextTick, onBeforeUnmount, onMounted, ref } from 'vue';
import { VueDraggable } from 'vue-draggable-plus';
import { clamp } from '@/models/FormatHelper';
import RecipeGroceryItemWorking from '@/models/RecipeGroceryItemWorking';
import RouterHelper from '@/models/RouterHelper';
import AppInputNumberWithButtons from './AppInputNumberWithButtons.vue';
import AppSortHandle from './AppSortHandle.vue';
import GroceryItemInventoryQuantity from './GroceryItemInventoryQuantity.vue';
import RecipeEditorGroceryItemSelect from './RecipeEditorGroceryItemSelect.vue';

const props = defineProps({
  isFieldInError: {
    type: Function,
    required: true,
  },
  suggestions: {
    type: Array as PropType<Array<SearchGroceryItemsResultItem>>,
    required: false,
    default: () => [],
  },
  onCreateItem: {
    type: Function,
    required: true,
  },
});

const model = defineModel({
  type: Array as PropType<Array<RecipeGroceryItemWorking>>,
  required: true,
});

function showInAccordion(index: number, focus: boolean = false) {
  const safeIndex = clamp(index, 0, model.value.length - 1);
  const item = model.value[safeIndex];

  if (item) {
    const elementId = `#item-${item.uiKey}`;
    nextTick(() => {
      Collapse.getOrCreateInstance(`${elementId}-accordion-collapse`, { toggle: false }).show();

      if (focus) {
        const nameInput = document.querySelector(`${elementId}-name`) as HTMLElement;
        if (nameInput !== null) {
          nameInput.focus();
        }
      }
    });
  }
}

function onNewClick(itemId: number | null) {
  const newItem = new RecipeGroceryItemWorking();
  newItem.order = model.value.length + 1;

  if (itemId !== null) {
    newItem.id = itemId;
  }

  const newLength = model.value.push(newItem);

  showInAccordion(newLength - 1, itemId === null);
}

function updateOrdersByIndex() {
  model.value.forEach((x, i) => {
    x.order = i + 1;
  });
}

function onDeleteClick(uiKey: string) {
  const index = model.value.findIndex(x => x.uiKey === uiKey);
  model.value.splice(index, 1);
  updateOrdersByIndex();
  showInAccordion(index);
}

const usedIds = computed(() => model.value.map(x => x.id));

function getGroceryItem(id: number | undefined) {
  return props.suggestions.find(x => x.id === id);
}

function onSortEnd() {
  nextTick(() => {
    updateOrdersByIndex();
  });
}

function onShow(event: Event) {
  if (event.target instanceof HTMLElement) {
    const target = event.target as HTMLElement;
    const focusableElement = target.querySelector('.first-form-item') as HTMLElement;
    if (focusableElement) {
      focusableElement.focus();
    }
  }
}

function getInventoryQuantity(itemId: number | undefined) {
  if (!itemId) {
    return 0;
  }
  const groceryItem = props.suggestions.find(x => x.id === itemId);
  return groceryItem?.inventoryQuantity ?? 0;
}

function setInventoryQuantity(itemId: number | undefined, quantity: number) {
  if (!itemId) {
    return;
  }
  const groceryItem = props.suggestions.find(x => x.id === itemId);
  if (groceryItem) {
    groceryItem.inventoryQuantity = quantity;
  }
}

const groceryItemList = ref<HTMLElement | null>(null);

onMounted(() => {
  if (groceryItemList.value) {
    groceryItemList.value.addEventListener('shown.bs.collapse', onShow);
  }
});

onBeforeUnmount(() => {
  if (groceryItemList.value) {
    groceryItemList.value.removeEventListener('shown.bs.collapse', onShow);
  }
});
</script>

<template>
  <div ref="groceryItemList">
    <div v-if="model.length < 1" id="grocery-item-list" class="card p-4 text-center border">
      No grocery items.
    </div>
    <VueDraggable
      v-else
      id="grocery-item-list"
      v-model="model"
      :animation="200"
      group="item"
      ghost-class="ghost"
      handle=".sort-handle"
      class="accordion"
      @end="onSortEnd"
    >
      <div v-for="item in model" :key="item.uiKey" class="accordion-item">
        <div :id="`item-${item.uiKey}-accordion-header`" class="h2 accordion-header">
          <button
            class="accordion-button collapsed"
            :class="{ 'text-danger': isFieldInError(`groceryItems-${item.id}-quantity`) }"
            type="button"
            data-bs-toggle="collapse"
            :data-bs-target="`#item-${item.uiKey}-accordion-collapse`"
            aria-expanded="false"
            :aria-controls="`item-${item.uiKey}-accordion-collapse`"
          >
            <AppSortHandle class="pe-3" />{{ item.quantity }}x {{ getGroceryItem(item.id)?.name }}
          </button>
        </div>
        <div
          :id="`item-${item.uiKey}-accordion-collapse`"
          class="accordion-collapse collapse"
          :aria-labelledby="`item-${item.uiKey}-accordion-header`"
          data-bs-parent="#grocery-item-list"
        >
          <div class="grid p-3 gap-sm">
            <div class="g-col-12 g-col-md-12">
              <label :for="`item-${item.uiKey}-name`" class="form-label">Grocery item</label>
              <RecipeEditorGroceryItemSelect
                v-model="item.id"
                :is-field-in-error="(name: string) => isFieldInError(`groceryItems-${name}`)"
                :item="item"
                :item-name="getGroceryItem(item.id)?.name"
                :suggestions="suggestions"
                :used-ids="usedIds"
                :on-create-item="onCreateItem"
              />
            </div>
            <AppInputNumberWithButtons
              :id="`item-${item.uiKey}-quantity`"
              v-model="item.quantity"
              label="Quantity"
              class="g-col-12 g-col-md-6"
              :min="1"
              :invalid="isFieldInError(`groceryItems-${item.id}-quantity`)"
            />
            <GroceryItemInventoryQuantity
              v-if="item.id"
              :id="`item-${item.uiKey}-inventoryQuantity`"
              :model-value="getInventoryQuantity(item.id)"
              :item-id="item.id"
              class="g-col-12 g-col-md-6"
              @update:model-value="setInventoryQuantity(item.id, $event || 0)"
            />
            <div class="btn-toolbar g-col-12">
              <router-link
                :to="RouterHelper.editGroceryItem(item)"
                class="btn btn-secondary btn-sm"
              >
                Edit
              </router-link>
              <button
                type="button"
                class="btn btn-danger btn-sm ms-auto"
                @click.stop.prevent="onDeleteClick(item.uiKey)"
              >
                Remove
              </button>
            </div>
          </div>
        </div>
      </div>
    </VueDraggable>
    <button
      type="button"
      class="btn btn-secondary btn-sm btn-add-item"
      aria-label="add grocery item"
      @click.stop.prevent="onNewClick(null)"
    >
      <FontAwesomeIcon icon="fa-plus" />
    </button>
  </div>
</template>

<style lang="scss" scoped>
.accordion {
  .accordion-button {
    padding: 0.75em;
  }
}

div#grocery-item-list,
div#grocery-item-list .accordion-item:last-of-type {
  border-bottom-left-radius: 0;
}

.btn.btn-sm.btn-add-item {
  min-width: 4rem;
  border-top-left-radius: 0;
  border-top-right-radius: 0;
}

.ghost {
  background: var(--bs-accordion-active-bg);
}
</style>
