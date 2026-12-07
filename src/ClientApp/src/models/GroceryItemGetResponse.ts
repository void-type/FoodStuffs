import type {
  GetGroceryItemResponse,
  GetGroceryItemResponseRecipe,
} from '@/api/data-contracts';

export default class GroceryItemGetResponse implements GetGroceryItemResponse {
  public id = 0;

  public name: string = '';

  public inventoryQuantity: number = 0;

  public createdBy: string = '';

  public createdOn = '';

  public modifiedBy: string = '';

  public modifiedOn = '';

  public recipes: GetGroceryItemResponseRecipe[] = [];

  public storageLocations: string[] = [];

  public groceryStores: string[] = [];

  public pinnedImage: string | null = null;

  public images: string[] = [];
}
