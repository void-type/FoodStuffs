# FoodStuffs

[![License](https://img.shields.io/github/license/void-type/FoodStuffs.svg)](https://github.com/void-type/FoodStuffs/blob/main/LICENSE.txt)
[![ReleaseVersion](https://img.shields.io/github/release/void-type/FoodStuffs.svg)](https://github.com/void-type/FoodStuffs/releases)
[![Build Status](https://github.com/void-type/FoodStuffs/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/void-type/FoodStuffs/actions/workflows/build.yml)

A web application for managing recipes.

FoodStuffs is based on ASP.NET Core and Vue.

This application demonstrates the [VoidCore](https://github.com/void-type/VoidCore) libraries.

## Features

- Meal cards to build weekly shopping list.
- Category tags on recipes. Appear as facets in search.
- Images for recipes and grocery items with automatic cropping/compression.
- Copy recipes.
- Recycle bin for deleted recipes. Restore them or delete them permanently from the Admin menu. Recipes are purged automatically after 90 days, configurable with `RecycleBin:RetentionDays` (0 turns it off).
- Home page has random sort and infinite scroll for recipe discovery.
- Paginated and robust search backed by Lucene.
- Recent recipe history list.
- Unsaved change detection.
- Responsive UI using Bootstrap grid.
- Dark mode.
- Printer-friendly views.

## Build and Run

### Make a Database

This project uses Entity Framework Code First.

Pending migrations are applied automatically when the web app starts, including after deployment.

To create or update a database without starting the app, run `./build/dbApplyMigration.ps1`.

#### Database update history

Note that prior to v9, this project used Database First and SQL scripts.

v9 and onwards uses EF Code First with EF migrations, but there may be SQL scripts or migrator console apps that need to be run.

Check Git history for older migration tools.

### Local build (production and development)

Install the following tools:

- [.NET SDK](https://www.microsoft.com/net/download)
- [Node](https://nodejs.org/en/) 24 or newer
- [pnpm](https://pnpm.io/installation). The version is pinned in `src/ClientApp/package.json` and pnpm switches to it automatically.

The client app uses pnpm with supply-chain settings in `src/ClientApp/pnpm-workspace.yaml`: new releases wait 3 days before they install, dependency build scripts are blocked unless allowed, and the build fails on known vulnerabilities and bad registry signatures. Run `./build/updateDependencies.ps1` to update dependencies.

See the /build folder for scripts used to test and build this project.

There are [VSCode](https://code.visualstudio.com/) tasks for each script. The build task (ctrl + shift + b) performs the standard production CI build.

Run build.ps1 to make a production build.

```powershell
./build/build.ps1
```

CI runs on [GitHub Actions](https://github.com/void-type/FoodStuffs/actions/workflows/build.yml). To tag and create a GitHub release, run the Release workflow manually on main. The release notes list the commit subjects since the previous release tag (`build/releaseNotes.ps1`). Start a commit subject with `[skip notes]` to leave it out. Deployment is done from a local build with the scripts below.

### IIS Deployment

Use the deployment/setup scripts as templates to deploy to your environment.

```powershell
./build/setupWebServer.ps1

./build/deployAppToProduction.ps1
```

### Docker multi-stage build

You don't need .NET or Node locally to run this application in [Docker](https://www.docker.com/).

```powershell
docker build
```

## Health Check

`GET /health` returns 200 when healthy and 503 when unhealthy. The JSON body lists each check (database connectivity and readable Lucene indexes). The description and any error message of each check are included, so an external monitor can alert on it and relay the details. VoidCore 18 hides them by default; `MapHealthEndpoint(includeDetails: ...)` in `Program.cs` turns them on for everyone until the app has authentication. Then restrict them to signed-in users.

The error messages can include server names, so only expose this endpoint to trusted monitors.
