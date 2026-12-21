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
- Sign in with any OpenID Connect provider, such as Google. Manage who can sign in and API keys for scripts from the user menu.
- Dark mode.
- Printer-friendly views.

## Authentication

Sign-in uses OpenID Connect with a cookie session, so any provider with a discovery document works (Google, Pocket ID, Authentik, Keycloak, and others). The provider proves who someone is and the app's own user list decides who has access. Manage the list from the user menu. The first user comes from `Authentication:BootstrapEmails`, which adds missing emails at startup. Bootstrap users are permanent: the app can't delete them or change their email until you remove them from the setting and restart.

Set these in user secrets or the production environment, not in source control:

```jsonc
"Authentication": {
  "Authority": "https://accounts.google.com",
  "ClientId": "...",
  "ClientSecret": "...",
  "BootstrapEmails": ["you@example.com"]
}
```

Register `https://<host>/signin-oidc` as the redirect URI at the provider. Optional settings are in `AuthenticationSettings`, including the scopes, the email and name claims, `RequireVerifiedEmail`, `Prompt`, `SessionLifetime`, and `DataProtectionKeysPath`. Set `DataProtectionKeysPath` where the default key location doesn't last, such as a container, or everyone is signed out on each deploy.

The app won't start unless a provider is configured or `Authentication:Disabled` is `true`. Disabled mode treats every request as `Authentication:DisabledUserEmail` with every role, for local development and E2E tests. Swagger is protected like everything else, so set `Authentication:Disabled` when running `pnpm generate-api-client`.

Scripts and integrations can use an API key instead of signing in. Create one from the user menu and send it in the `X-Api-Key` header. Only a hash is stored, so the key is shown once. Requests with a key skip the antiforgery token and can't use the endpoints that manage users and keys (`[InteractiveOnly]`).

The web app can run behind a proxy that ends TLS, such as Caddy. It reads `X-Forwarded-Proto` and `X-Forwarded-For` from trusted proxies only, and the proxy must pass the original `Host` header. A proxy on the same machine is trusted without any settings. When the proxy is on another machine or the app runs in a container, add the proxy's IP address or network to `ReverseProxy:TrustedProxies`, for example `["192.168.1.10", "172.16.0.0/12"]`. If the provider rejects sign-in because the redirect URI starts with `http://`, the proxy isn't trusted or isn't sending `X-Forwarded-Proto`.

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

./build/build.ps1

./build/deployWebToProduction.ps1

./build/setupWebSite.ps1 -CertificateThumbprint <thumbprint>
```

Run the two setup scripts on the app server. On the first deploy, the health warning is expected because the site doesn't exist yet.

The app runs background jobs, so the setup scripts have IIS keep it running: no idle timeout, preload on, and no overlapped recycle. The deploy scripts request `/health` afterward, because IIS doesn't preload the app again after a deploy.

For a site made before these settings, enable the `IIS-ApplicationInit` Windows feature, set the app pool's idle timeout to 0, disable overlapped recycle, and turn on preload for the site.

### Docker multi-stage build

You don't need .NET or Node locally to run this application in [Docker](https://www.docker.com/).

```powershell
docker build
```

## Health Check

`GET /health` returns 200 when healthy and 503 when unhealthy. The JSON body lists each check (database connectivity and readable Lucene indexes). Anyone can request it so external monitors work without signing in, but the description and any error message of each check are only included for signed-in users. VoidCore 18 hides them by default; `MapHealthEndpoint(includeDetails: ...)` in `Program.cs` turns them on for signed-in users.

The error messages can include server names, so a monitor that needs them should send an API key.
