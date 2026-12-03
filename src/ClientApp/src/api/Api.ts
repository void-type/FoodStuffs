/*
 * ---------------------------------------------------------------
 * ## THIS FILE WAS GENERATED VIA SWAGGER-TYPESCRIPT-API        ##
 * ##                                                           ##
 * ## AUTHOR: acacode                                           ##
 * ## SOURCE: https://github.com/acacode/swagger-typescript-api ##
 * ---------------------------------------------------------------
 */

import type {AddCategoryToAllRecipesRequest,
  AppVersion,
  CategoriesDeleteParams,
  CategoriesGetParams,
  CategoriesListParams,
  EntityMessageOfInteger,
  EntityMessageOfString,
  EntityResponseOfGetMealPlanResponse,
  EntityResponseOfGetRecipeResponse,
  GetCategoryResponse,
  GetGroceryAisleResponse,
  GetGroceryItemResponse,
  GetGroceryStoreResponse,
  GetMealPlanResponse,
  GetRecipeResponse,
  GetStorageLocationResponse,
  GroceryAislesDeleteParams,
  GroceryAislesGetParams,
  GroceryAislesListParams,
  GroceryItemsDeleteParams,
  GroceryItemsGetParams,
  GroceryItemsSearchParams,
  GroceryItemsSuggestParams,
  GroceryStoresDeleteParams,
  GroceryStoresGetParams,
  GroceryStoresListParams,
  HomeAssistantSetReminderThawMeatParams,
  IItemSetOfIFailure,
  IItemSetOfListCategoriesResponse,
  IItemSetOfListGroceryAislesResponse,
  IItemSetOfListGroceryStoresResponse,
  IItemSetOfListMealPlansResponse,
  IItemSetOfListStorageLocationsResponse,
  IItemSetOfSuggestGroceryItemsResultItem,
  IItemSetOfSuggestRecipesResultItem,
  ImagesDeleteParams,
  ImagesGetParams,
  ImagesPinParams,
  ImagesUploadParams,
  ListDeletedRecipesResponse,
  MealPlansAddRecipeParams,
  MealPlansDeleteParams,
  MealPlansGetParams,
  MealPlansListParams,
  MealPlansRemoveRecipeParams,
  ProblemDetails,
  RecipesDeleteParams,
  RecipesGetParams,
  RecipesListDeletedParams,
  RecipesPermanentlyDeleteParams,
  RecipesRestoreParams,
  RecipesSearchParams,
  RecipesSuggestParams,
  SaveCategoryRequest,
  SaveGroceryAisleRequest,
  SaveGroceryItemInventoryRequest,
  SaveGroceryItemRequest,
  SaveGroceryStoreRequest,
  SaveMealPlanRequest,
  SaveRecipeRequest,
  SaveStorageLocationRequest,
  SearchGroceryItemsResponse,
  SearchRecipesResponse,
  StorageLocationsDeleteParams,
  StorageLocationsGetParams,
  StorageLocationsListParams,
  UserMessage,
  ValidationProblemDetails,
  WebClientInfo,} from "./data-contracts";
import { ContentType, HttpClient } from "./http-client";
import type { RequestParams } from "./http-client";

export class Api<
  SecurityDataType = unknown,
> extends HttpClient<SecurityDataType> {
  /**
   * No description
   *
   * @tags App
   * @name AppGetInfo
   * @summary Get information to bootstrap the SPA client like application name and user data.
   * @request GET:/api/app/info
   * @response `200` `WebClientInfo`
   * @response `400` `ValidationProblemDetails`
   * @response `500` `ProblemDetails`
   */
  appGetInfo = (params: RequestParams = {}) =>
    this.request<WebClientInfo, ValidationProblemDetails | ProblemDetails>({
      path: `/api/app/info`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags App
   * @name AppGetVersion
   * @summary Get the version of the application.
   * @request GET:/api/app/version
   * @response `200` `AppVersion`
   * @response `400` `ValidationProblemDetails`
   * @response `500` `ProblemDetails`
   */
  appGetVersion = (params: RequestParams = {}) =>
    this.request<AppVersion, ValidationProblemDetails | ProblemDetails>({
      path: `/api/app/version`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags App
   * @name AppRebuildIndexes
   * @summary Rebuild the search indexes.
   * @request POST:/api/app/rebuild-indexes
   * @response `200` `UserMessage`
   * @response `400` `ValidationProblemDetails`
   * @response `500` `ProblemDetails`
   */
  appRebuildIndexes = (params: RequestParams = {}) =>
    this.request<UserMessage, ValidationProblemDetails | ProblemDetails>({
      path: `/api/app/rebuild-indexes`,
      method: "POST",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Categories
   * @name CategoriesList
   * @summary List categories. All parameters are optional and some have defaults.
   * @request GET:/api/categories
   * @response `200` `IItemSetOfListCategoriesResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  categoriesList = (
    query: CategoriesListParams = {},
    params: RequestParams = {},
  ) =>
    this.request<
      IItemSetOfListCategoriesResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/categories`,
      method: "GET",
      query: query,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Categories
   * @name CategoriesSave
   * @summary Save a category. Will update if found, otherwise a new item will be created.
   * @request POST:/api/categories
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  categoriesSave = (data: SaveCategoryRequest, params: RequestParams = {}) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/categories`,
      method: "POST",
      body: data,
      type: ContentType.Json,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Categories
   * @name CategoriesGet
   * @summary Get a category.
   * @request GET:/api/categories/{id}
   * @response `200` `GetCategoryResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  categoriesGet = ({ id }: CategoriesGetParams, params: RequestParams = {}) =>
    this.request<GetCategoryResponse, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/categories/${id}`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Categories
   * @name CategoriesDelete
   * @summary Delete a category.
   * @request DELETE:/api/categories/{id}
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  categoriesDelete = (
    { id }: CategoriesDeleteParams,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/categories/${id}`,
      method: "DELETE",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Categories
   * @name CategoriesAddToAllRecipes
   * @summary Add category to all recipes.
   * @request POST:/api/categories/add-to-all-recipes
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  categoriesAddToAllRecipes = (
    data: AddCategoryToAllRecipesRequest,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/categories/add-to-all-recipes`,
      method: "POST",
      body: data,
      type: ContentType.Json,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryAisles
   * @name GroceryAislesList
   * @summary List grocery aisles. All parameters are optional and some have defaults.
   * @request GET:/api/grocery-aisles
   * @response `200` `IItemSetOfListGroceryAislesResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryAislesList = (
    query: GroceryAislesListParams = {},
    params: RequestParams = {},
  ) =>
    this.request<
      IItemSetOfListGroceryAislesResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/grocery-aisles`,
      method: "GET",
      query: query,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryAisles
   * @name GroceryAislesSave
   * @summary Save a grocery aisle. Will update if found, otherwise a new item will be created.
   * @request POST:/api/grocery-aisles
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryAislesSave = (
    data: SaveGroceryAisleRequest,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/grocery-aisles`,
      method: "POST",
      body: data,
      type: ContentType.Json,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryAisles
   * @name GroceryAislesGet
   * @summary Get a grocery aisle.
   * @request GET:/api/grocery-aisles/{id}
   * @response `200` `GetGroceryAisleResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryAislesGet = (
    { id }: GroceryAislesGetParams,
    params: RequestParams = {},
  ) =>
    this.request<GetGroceryAisleResponse, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/grocery-aisles/${id}`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryAisles
   * @name GroceryAislesDelete
   * @summary Delete a grocery aisle.
   * @request DELETE:/api/grocery-aisles/{id}
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryAislesDelete = (
    { id }: GroceryAislesDeleteParams,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/grocery-aisles/${id}`,
      method: "DELETE",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryItems
   * @name GroceryItemsSearch
   * @summary Search for grocery items using the following criteria. All are optional and some have defaults.
   * @request GET:/api/grocery-items
   * @response `200` `SearchGroceryItemsResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryItemsSearch = (
    query: GroceryItemsSearchParams = {},
    params: RequestParams = {},
  ) =>
    this.request<
      SearchGroceryItemsResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/grocery-items`,
      method: "GET",
      query: query,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryItems
   * @name GroceryItemsSave
   * @summary Save a grocery item. Will update if found, otherwise a new item will be created.
   * @request POST:/api/grocery-items
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryItemsSave = (
    data: SaveGroceryItemRequest,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/grocery-items`,
      method: "POST",
      body: data,
      type: ContentType.Json,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryItems
   * @name GroceryItemsSuggest
   * @summary Suggest grocery items based on search.
   * @request GET:/api/grocery-items/suggest
   * @response `200` `IItemSetOfSuggestGroceryItemsResultItem`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryItemsSuggest = (
    query: GroceryItemsSuggestParams = {},
    params: RequestParams = {},
  ) =>
    this.request<
      IItemSetOfSuggestGroceryItemsResultItem,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/grocery-items/suggest`,
      method: "GET",
      query: query,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryItems
   * @name GroceryItemsGet
   * @summary Get a grocery item.
   * @request GET:/api/grocery-items/{id}
   * @response `200` `GetGroceryItemResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryItemsGet = (
    { id }: GroceryItemsGetParams,
    params: RequestParams = {},
  ) =>
    this.request<GetGroceryItemResponse, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/grocery-items/${id}`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryItems
   * @name GroceryItemsDelete
   * @summary Delete a grocery item.
   * @request DELETE:/api/grocery-items/{id}
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryItemsDelete = (
    { id }: GroceryItemsDeleteParams,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/grocery-items/${id}`,
      method: "DELETE",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryItems
   * @name GroceryItemsSaveInventory
   * @summary Update a grocery item inventory.
   * @request POST:/api/grocery-items/inventory
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryItemsSaveInventory = (
    data: SaveGroceryItemInventoryRequest,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/grocery-items/inventory`,
      method: "POST",
      body: data,
      type: ContentType.Json,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryItems
   * @name GroceryItemsRebuild
   * @summary Rebuild the grocery item search index.
   * @request POST:/api/grocery-items/rebuild-index
   * @response `200` `UserMessage`
   * @response `400` `ValidationProblemDetails`
   * @response `500` `ProblemDetails`
   */
  groceryItemsRebuild = (params: RequestParams = {}) =>
    this.request<UserMessage, ValidationProblemDetails | ProblemDetails>({
      path: `/api/grocery-items/rebuild-index`,
      method: "POST",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryStores
   * @name GroceryStoresList
   * @summary List grocery stores. All parameters are optional and some have defaults.
   * @request GET:/api/grocery-stores
   * @response `200` `IItemSetOfListGroceryStoresResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryStoresList = (
    query: GroceryStoresListParams = {},
    params: RequestParams = {},
  ) =>
    this.request<
      IItemSetOfListGroceryStoresResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/grocery-stores`,
      method: "GET",
      query: query,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryStores
   * @name GroceryStoresSave
   * @summary Save a grocery store. Will update if found, otherwise a new item will be created.
   * @request POST:/api/grocery-stores
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryStoresSave = (
    data: SaveGroceryStoreRequest,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/grocery-stores`,
      method: "POST",
      body: data,
      type: ContentType.Json,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryStores
   * @name GroceryStoresGet
   * @summary Get a grocery store.
   * @request GET:/api/grocery-stores/{id}
   * @response `200` `GetGroceryStoreResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryStoresGet = (
    { id }: GroceryStoresGetParams,
    params: RequestParams = {},
  ) =>
    this.request<GetGroceryStoreResponse, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/grocery-stores/${id}`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags GroceryStores
   * @name GroceryStoresDelete
   * @summary Delete a grocery store.
   * @request DELETE:/api/grocery-stores/{id}
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  groceryStoresDelete = (
    { id }: GroceryStoresDeleteParams,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/grocery-stores/${id}`,
      method: "DELETE",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags HomeAssistant
   * @name HomeAssistantIsEnabled
   * @summary Get whether Home Assistant integration is enabled. This can be used by the client to conditionally show Home Assistant-related features.
   * @request GET:/api/home-assistant/is-enabled
   * @response `200` `boolean`
   * @response `400` `ValidationProblemDetails`
   * @response `500` `ProblemDetails`
   */
  homeAssistantIsEnabled = (params: RequestParams = {}) =>
    this.request<boolean, ValidationProblemDetails | ProblemDetails>({
      path: `/api/home-assistant/is-enabled`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags HomeAssistant
   * @name HomeAssistantGetReminderThawMeatState
   * @summary Get the current state of the "Remind to Thaw Meat" input boolean in Home Assistant.
   * @request GET:/api/home-assistant/reminder-thaw-meat-state
   * @response `200` `boolean`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  homeAssistantGetReminderThawMeatState = (params: RequestParams = {}) =>
    this.request<boolean, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/home-assistant/reminder-thaw-meat-state`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags HomeAssistant
   * @name HomeAssistantSetReminderThawMeat
   * @summary Set the state of the "Remind to Thaw Meat" input boolean in Home Assistant.
   * @request POST:/api/home-assistant/set-reminder-thaw-meat
   * @response `200` `void`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  homeAssistantSetReminderThawMeat = (
    query: HomeAssistantSetReminderThawMeatParams = {},
    params: RequestParams = {},
  ) =>
    this.request<void, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/home-assistant/set-reminder-thaw-meat`,
      method: "POST",
      query: query,
      ...params,
    });
  /**
   * No description
   *
   * @tags Images
   * @name ImagesGet
   * @summary Get an image.
   * @request GET:/api/images/{name}
   * @response `200` `File`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  imagesGet = ({ name }: ImagesGetParams, params: RequestParams = {}) =>
    this.request<Blob, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/images/${name}`,
      method: "GET",
      ...params,
    });
  /**
   * No description
   *
   * @tags Images
   * @name ImagesDelete
   * @summary Delete an image.
   * @request DELETE:/api/images/{name}
   * @response `200` `EntityMessageOfString`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  imagesDelete = ({ name }: ImagesDeleteParams, params: RequestParams = {}) =>
    this.request<EntityMessageOfString, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/images/${name}`,
      method: "DELETE",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Images
   * @name ImagesUpload
   * @summary Upload an image using a multi-part form file.
   * @request POST:/api/images
   * @response `200` `EntityMessageOfString`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  imagesUpload = (
    query: ImagesUploadParams = {},
    data: {
      /** @format binary */
      file?: File | null;
    },
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfString, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/images`,
      method: "POST",
      query: query,
      body: data,
      type: ContentType.FormData,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Images
   * @name ImagesPin
   * @summary Pin an image for a recipe. This image will be the default image for the recipe.
   * @request POST:/api/images/pin/{name}
   * @response `200` `EntityMessageOfString`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  imagesPin = ({ name }: ImagesPinParams, params: RequestParams = {}) =>
    this.request<EntityMessageOfString, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/images/pin/${name}`,
      method: "POST",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags MealPlans
   * @name MealPlansList
   * @summary List meal plans. All parameters are optional and some have defaults.
   * @request GET:/api/meal-plans
   * @response `200` `IItemSetOfListMealPlansResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  mealPlansList = (
    query: MealPlansListParams = {},
    params: RequestParams = {},
  ) =>
    this.request<
      IItemSetOfListMealPlansResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/meal-plans`,
      method: "GET",
      query: query,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags MealPlans
   * @name MealPlansSave
   * @summary Save a meal plan. Will update if found, otherwise a new meal plan will be created.
   * @request POST:/api/meal-plans
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  mealPlansSave = (data: SaveMealPlanRequest, params: RequestParams = {}) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/meal-plans`,
      method: "POST",
      body: data,
      type: ContentType.Json,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags MealPlans
   * @name MealPlansGet
   * @summary Get a meal plan.
   * @request GET:/api/meal-plans/{id}
   * @response `200` `GetMealPlanResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  mealPlansGet = ({ id }: MealPlansGetParams, params: RequestParams = {}) =>
    this.request<GetMealPlanResponse, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/meal-plans/${id}`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags MealPlans
   * @name MealPlansDelete
   * @summary Delete a meal plan.
   * @request DELETE:/api/meal-plans/{id}
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  mealPlansDelete = (
    { id }: MealPlansDeleteParams,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/meal-plans/${id}`,
      method: "DELETE",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags MealPlans
   * @name MealPlansAddRecipe
   * @summary Add a recipe to a meal plan.
   * @request POST:/api/meal-plans/{id}/add-recipe/{recipeId}
   * @response `200` `EntityResponseOfGetMealPlanResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  mealPlansAddRecipe = (
    { id, recipeId }: MealPlansAddRecipeParams,
    params: RequestParams = {},
  ) =>
    this.request<
      EntityResponseOfGetMealPlanResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/meal-plans/${id}/add-recipe/${recipeId}`,
      method: "POST",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags MealPlans
   * @name MealPlansRemoveRecipe
   * @summary Remove a recipe from a meal plan.
   * @request POST:/api/meal-plans/{id}/remove-recipe/{recipeId}
   * @response `200` `EntityResponseOfGetMealPlanResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  mealPlansRemoveRecipe = (
    { id, recipeId }: MealPlansRemoveRecipeParams,
    params: RequestParams = {},
  ) =>
    this.request<
      EntityResponseOfGetMealPlanResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/meal-plans/${id}/remove-recipe/${recipeId}`,
      method: "POST",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Recipes
   * @name RecipesSearch
   * @summary Search for recipes using the following criteria. All are optional and some have defaults.
   * @request GET:/api/recipes
   * @response `200` `SearchRecipesResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  recipesSearch = (
    query: RecipesSearchParams = {},
    params: RequestParams = {},
  ) =>
    this.request<SearchRecipesResponse, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/recipes`,
      method: "GET",
      query: query,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Recipes
   * @name RecipesSave
   * @summary Save a recipe. Will update if found, otherwise a new recipe will be created.
   * @request POST:/api/recipes
   * @response `200` `EntityResponseOfGetRecipeResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  recipesSave = (data: SaveRecipeRequest, params: RequestParams = {}) =>
    this.request<
      EntityResponseOfGetRecipeResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/recipes`,
      method: "POST",
      body: data,
      type: ContentType.Json,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Recipes
   * @name RecipesSuggest
   * @summary Suggest recipes based on search.
   * @request GET:/api/recipes/suggest
   * @response `200` `IItemSetOfSuggestRecipesResultItem`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  recipesSuggest = (
    query: RecipesSuggestParams = {},
    params: RequestParams = {},
  ) =>
    this.request<
      IItemSetOfSuggestRecipesResultItem,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/recipes/suggest`,
      method: "GET",
      query: query,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Recipes
   * @name RecipesGet
   * @summary Get a recipe.
   * @request GET:/api/recipes/{id}
   * @response `200` `GetRecipeResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  recipesGet = ({ id }: RecipesGetParams, params: RequestParams = {}) =>
    this.request<GetRecipeResponse, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/recipes/${id}`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Recipes
   * @name RecipesDelete
   * @summary Delete a recipe by moving it to the recycle bin.
   * @request DELETE:/api/recipes/{id}
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  recipesDelete = ({ id }: RecipesDeleteParams, params: RequestParams = {}) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/recipes/${id}`,
      method: "DELETE",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Recipes
   * @name RecipesListDeleted
   * @summary List the recipes in the recycle bin, most recently deleted first.
   * @request GET:/api/recipes/deleted
   * @response `200` `ListDeletedRecipesResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  recipesListDeleted = (
    query: RecipesListDeletedParams = {},
    params: RequestParams = {},
  ) =>
    this.request<
      ListDeletedRecipesResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/recipes/deleted`,
      method: "GET",
      query: query,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Recipes
   * @name RecipesEmptyRecycleBin
   * @summary Permanently delete every recipe in the recycle bin.
   * @request DELETE:/api/recipes/deleted
   * @response `200` `UserMessage`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  recipesEmptyRecycleBin = (params: RequestParams = {}) =>
    this.request<UserMessage, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/recipes/deleted`,
      method: "DELETE",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Recipes
   * @name RecipesRestore
   * @summary Restore a recipe from the recycle bin.
   * @request POST:/api/recipes/{id}/restore
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  recipesRestore = ({ id }: RecipesRestoreParams, params: RequestParams = {}) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/recipes/${id}/restore`,
      method: "POST",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Recipes
   * @name RecipesPermanentlyDelete
   * @summary Permanently delete a recipe that is in the recycle bin.
   * @request DELETE:/api/recipes/{id}/permanent
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  recipesPermanentlyDelete = (
    { id }: RecipesPermanentlyDeleteParams,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/recipes/${id}/permanent`,
      method: "DELETE",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags Recipes
   * @name RecipesRebuild
   * @summary Rebuild the recipe search index.
   * @request POST:/api/recipes/rebuild-index
   * @response `200` `UserMessage`
   * @response `400` `ValidationProblemDetails`
   * @response `500` `ProblemDetails`
   */
  recipesRebuild = (params: RequestParams = {}) =>
    this.request<UserMessage, ValidationProblemDetails | ProblemDetails>({
      path: `/api/recipes/rebuild-index`,
      method: "POST",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags StorageLocations
   * @name StorageLocationsList
   * @summary List storage locations. All parameters are optional and some have defaults.
   * @request GET:/api/storage-locations
   * @response `200` `IItemSetOfListStorageLocationsResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  storageLocationsList = (
    query: StorageLocationsListParams = {},
    params: RequestParams = {},
  ) =>
    this.request<
      IItemSetOfListStorageLocationsResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/storage-locations`,
      method: "GET",
      query: query,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags StorageLocations
   * @name StorageLocationsSave
   * @summary Save a storage location. Will update if found, otherwise a new item will be created.
   * @request POST:/api/storage-locations
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  storageLocationsSave = (
    data: SaveStorageLocationRequest,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/storage-locations`,
      method: "POST",
      body: data,
      type: ContentType.Json,
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags StorageLocations
   * @name StorageLocationsGet
   * @summary Get a storage location.
   * @request GET:/api/storage-locations/{id}
   * @response `200` `GetStorageLocationResponse`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  storageLocationsGet = (
    { id }: StorageLocationsGetParams,
    params: RequestParams = {},
  ) =>
    this.request<
      GetStorageLocationResponse,
      IItemSetOfIFailure | ProblemDetails
    >({
      path: `/api/storage-locations/${id}`,
      method: "GET",
      format: "json",
      ...params,
    });
  /**
   * No description
   *
   * @tags StorageLocations
   * @name StorageLocationsDelete
   * @summary Delete a storage location.
   * @request DELETE:/api/storage-locations/{id}
   * @response `200` `EntityMessageOfInteger`
   * @response `400` `IItemSetOfIFailure`
   * @response `500` `ProblemDetails`
   */
  storageLocationsDelete = (
    { id }: StorageLocationsDeleteParams,
    params: RequestParams = {},
  ) =>
    this.request<EntityMessageOfInteger, IItemSetOfIFailure | ProblemDetails>({
      path: `/api/storage-locations/${id}`,
      method: "DELETE",
      format: "json",
      ...params,
    });
}
