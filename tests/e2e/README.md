# Browser regression suites

Self-checking browser tests for UI flows that unit tests can't cover. They drive a local app with
[`playwright-cli`](https://github.com/microsoft/playwright-cli).

| Suite    | File                       | Covers |
|----------|----------------------------|--------|
| `guard`  | `unsaved-changes-guard.js` | Leave/unload prompt on the Recipe, Category, Grocery Item/Store, Storage Location and Meal Plan edit pages (including the current meal plan), and right after creating a record. |
| `images` | `images.js`                | Recipe and grocery item image upload (single and multiple), rejection of non-images, pin, delete, carousel position, deleting a grocery item removes its images, failed upload, and how error responses show (problem details 400 and 500, 500 without a body). |
| `shortcut` | `save-shortcut.js`       | Ctrl+S saves from inside a field (and the rich text editor) on the Recipe, Category, Grocery Item/Store, Storage Location and Meal Plan edit pages, and is ignored with a dialog open. |
| `tags`   | `tag-editor.js`            | Keyboard flow of the tag editor: arrow keys highlight suggestions, Enter or Tab then Enter on Add adds, Escape closes, focus returns to the field. Creates no data. |
| `lists`  | `list-pages.js`            | Every list page (recipes, grocery items, categories, stores, storage locations, meal plans, recycle bin) loads with no error message and no failed API call. Creates no data. |
| `fields` | `field-errors.js`          | A failed save marks the field in error: the meal plan name, and the grocery item row and quantity input on a recipe. Saves nothing (the requests are invalid). |

## Running

1. Build the client into `src/FoodStuffs.Web/wwwroot` (`build/build.ps1`, or `pnpm run build-only` in `src/ClientApp` after changing it).
2. Install the CLI once: `npm install -g @playwright/cli@latest`.
3. Run:

```powershell
./tests/e2e/run.ps1                  # all suites
./tests/e2e/run.ps1 -Suite images    # one suite
./tests/e2e/run.ps1 -Suite guard -Only mealplan,recipe   # only some entities (guard and shortcut suites)
./tests/e2e/run.ps1 -NoPublish       # reuse the app published by the previous run
./tests/e2e/run.ps1 -Suite none -KeepRunning   # just start and seed the app, for manual checks
```

The runner prints each check as `PASS`/`FAIL` and exits non-zero if any check fails or a suite doesn't finish.

## Isolation

`run.ps1` starts the app itself, so a suite can't run against a development or production instance:

- It publishes the app and runs it with `ASPNETCORE_ENVIRONMENT=E2E`. User secrets only load in `Development`, so none do.
  Settings come from `src/FoodStuffs.Web/appsettings.E2E.json`, which has no secrets: Home Assistant is off and its host is invalid,
  so nothing is sent outside the machine. The search indexes live in the published app folder, not the development ones.
- It uses its own LocalDB database, `FoodStuffsE2E`. The runner drops it, lets the app create it, and seeds it through
  the app's API (`seed.ps1`), then rebuilds the search indexes. The database name and URL (`https://localhost:5004`)
  are fixed because the script drops the database.
- It refuses to start if something is already listening on that port, and stops unless the app returns the seeded data.
- It uses its own `playwright-cli` session (`foodstuffs-e2e`), so it doesn't touch a browser another project is using.

The app's output is in `artifacts/e2e` (`app-console.log` and the Serilog file).

## How it works

- Each suite is one `async (page) => { ... }` function run with `playwright-cli run-code`.
- Existing records to edit are discovered through the API. `seed.ps1` creates them (names start with `e2e-seed` and the
  suites never delete them), including a recipe with several grocery items and a meal plan.
- The CLI can return before a script finishes (native `beforeunload` dialogs make it report a pending modal), so
  scripts save their results to `localStorage` under `e2eResults` and the runner polls that until it sees `DONE`.
- A fresh browser is opened per suite so one suite can't leave a dirty page behind for the next.
- Suites that save create `zz-e2e-<timestamp>` records and delete them. Deleting a recipe moves it to the recycle bin without a dialog, so the suites check that, then purge the test recipe through the API. The shortcut suite uses the unsaved-changes dialog for its "dialog open" check on recipes.

## Adding a suite

1. Copy the structure of an existing script: log with `PASS`/`FAIL` lines, `flush()` results, end with `DONE`.
2. Register it in the `$suites` table in `run.ps1` and the `-Suite` `ValidateSet`.
3. Make it clean up everything it creates, and prefer in-place cleanup over navigating away from a dirty page.
4. Add data it needs to `seed.ps1`.

## Known quirks

- When several images upload at once, which one the carousel lands on depends on which response arrives last, so
  the multi-upload check doesn't assert the active slide.
