# Seeds the isolated E2E database (FoodStuffsE2E) through the running app's API, so every row goes through the same
# validation, auditing and search indexing as real data. Dot-sourced by run.ps1 right after the app has applied its
# migrations. Names start with "e2e-seed" so they are obvious, and the suites never delete them. Tag names are
# already title-cased ("E2e-Seed ...") because the grocery item and recipe pages title-case them on save.

function Invoke-E2eApi([string] $BaseUrl, [string] $Path, $Body) {
  Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/$Path" -SkipCertificateCheck -ContentType 'application/json' `
    -WebSession $script:E2eSession -Headers $script:E2eHeaders -Body ($Body | ConvertTo-Json -Depth 6)
}

function Initialize-E2eSeedData([string] $BaseUrl) {
  # Unsafe requests need the antiforgery token (and its cookie), which the app hands out with its info.
  $info = Invoke-RestMethod -Uri "$BaseUrl/api/app/info" -SkipCertificateCheck -SessionVariable e2eSession
  $script:E2eSession = $e2eSession
  $script:E2eHeaders = @{ ($info.antiforgeryTokenHeaderName ?? 'X-Csrf-Token') = $info.antiforgeryToken }

  $categories = 'E2e-Seed Dinner', 'E2e-Seed Dessert', 'E2e-Seed Breakfast'
  $colors = '#3366cc', '#dc3912', '#109618'
  for ($i = 0; $i -lt $categories.Count; $i++) {
    [void] (Invoke-E2eApi $BaseUrl 'categories' @{ id = 0; name = $categories[$i]; showOnCards = $true; color = $colors[$i] })
  }

  $locations = 'E2e-Seed Pantry', 'E2e-Seed Fridge', 'E2e-Seed Freezer'
  foreach ($name in $locations) {
    [void] (Invoke-E2eApi $BaseUrl 'storage-locations' @{ id = 0; name = $name })
  }

  $stores = 'E2e-Seed Costco', 'E2e-Seed Farmers Market', 'E2e-Seed Corner Store'
  foreach ($name in $stores) {
    [void] (Invoke-E2eApi $BaseUrl 'grocery-stores' @{ id = 0; name = $name })
  }

  $items = @(
    @{ name = 'e2e-seed Chicken'; inventory = 0; locations = @($locations[2]); stores = @($stores[0]) }
    @{ name = 'e2e-seed Rice'; inventory = 2; locations = @($locations[0]); stores = @($stores[0], $stores[2]) }
    @{ name = 'e2e-seed Broccoli'; inventory = 0; locations = @($locations[1]); stores = @($stores[1]) }
    @{ name = 'e2e-seed Milk'; inventory = 1; locations = @($locations[1]); stores = @($stores[2]) }
    @{ name = 'e2e-seed Butter'; inventory = 3; locations = @($locations[1], $locations[2]); stores = @($stores[0]) }
    @{ name = 'e2e-seed Flour'; inventory = 1; locations = @($locations[0]); stores = @() }
    @{ name = 'e2e-seed Sugar'; inventory = 0; locations = @($locations[0]); stores = @($stores[0]) }
    @{ name = 'e2e-seed Eggs'; inventory = 12; locations = @($locations[1]); stores = @($stores[1], $stores[2]) }
  )

  $itemIds = @{}
  foreach ($item in $items) {
    $saved = Invoke-E2eApi $BaseUrl 'grocery-items' @{
      id = 0
      name = $item.name
      inventoryQuantity = $item.inventory
      storageLocations = $item.locations
      groceryStores = $item.stores
    }
    $itemIds[$item.name] = $saved.id
  }

  # The first recipe has several grocery items (the field error suite needs a recipe with at least two).
  $recipes = @(
    @{ name = 'e2e-seed Chicken and Rice'; forMealPlanning = $true; category = $categories[0]; items = @('e2e-seed Chicken', 'e2e-seed Rice', 'e2e-seed Broccoli') }
    @{ name = 'e2e-seed Sugar Cookies'; forMealPlanning = $true; category = $categories[1]; items = @('e2e-seed Flour', 'e2e-seed Sugar', 'e2e-seed Butter') }
    @{ name = 'e2e-seed Scrambled Eggs'; forMealPlanning = $false; category = $categories[2]; items = @('e2e-seed Eggs', 'e2e-seed Milk') }
  )

  $recipeIds = @()
  foreach ($recipe in $recipes) {
    $order = 0
    $saved = Invoke-E2eApi $BaseUrl 'recipes' @{
      id = 0
      name = $recipe.name
      directions = '<p>Seeded by the E2E runner.</p>'
      sides = ''
      cookTimeMinutes = 30
      prepTimeMinutes = 10
      isForMealPlanning = $recipe.forMealPlanning
      mealPlanningSidesCount = 1
      categories = @($recipe.category)
      groceryItems = @($recipe.items | ForEach-Object { @{ id = $itemIds[$_]; quantity = 2; order = $order++ } })
    }
    $recipeIds += $saved.entity.id
  }

  [void] (Invoke-E2eApi $BaseUrl 'meal-plans' @{
    id = 0
    name = 'e2e-seed Week'
    excludedGroceryItems = @(@{ id = $itemIds['e2e-seed Flour']; quantity = 1 })
    recipes = @(
      @{ id = $recipeIds[0]; order = 0; isComplete = $false }
      @{ id = $recipeIds[1]; order = 1; isComplete = $false }
    )
  })

  # The indexes were built at startup from an empty database.
  [void] (Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/app/rebuild-indexes" -SkipCertificateCheck `
    -WebSession $script:E2eSession -Headers $script:E2eHeaders)
}
