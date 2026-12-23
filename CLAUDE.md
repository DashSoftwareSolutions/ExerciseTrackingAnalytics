# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

ASP.NET Core MVC / Web API app (.NET 10) that imports a user's Strava activities into its own PostgreSQL database and reports on them (activity dashboard), plus a food diary that nets food calories against exercise calories.

## Commands

Run from the repo root. The solution file is inside `src/ExerciseTrackingAnalytics/`, not at the root.

```bash
dotnet build src/ExerciseTrackingAnalytics/ExerciseTrackingAnalytics.sln
dotnet run --project src/ExerciseTrackingAnalytics      # https://localhost:7126, http://localhost:5081

# Tests (xUnit; test classes are named *Fixture)
dotnet test src/ExerciseTrackingAnalytics/ExerciseTrackingAnalytics.sln
dotnet test test/ExerciseTrackingAnalytics.Tests --filter "FullyQualifiedName~TimeSpanExtensionsFixture"

# EF Core migrations (needs dotnet-ef 10.x)
dotnet ef migrations add <Name> --project src/ExerciseTrackingAnalytics
dotnet ef database update --project src/ExerciseTrackingAnalytics
```

There is no separate lint step and no JS build. Migrations are not applied at startup.

## Configuration

`ConnectionStrings:DefaultConnection` (appsettings) must not contain the password; `Program.cs` injects it from a separate key. These keys are read from configuration and are not in the appsettings files (the project has a `UserSecretsId`):

- `ExerciseStatsDbPassword`
- `ApplicationDataProtectionMasterKey`
- `StravaClientId`, `StravaClientSecret`
- `StravaWebhookVerificationToken`

## Architecture

**Request flow:** page controllers (`DashboardController`, `ExerciseController`, `FoodDiaryController`, `WeightController`) only return a Razor shell. Page JavaScript then fetches data from the `*ApiController`s (`/api/...`), which follow controller → `BusinessLogic` → `Data/Repositories`. Each class has an interface and is registered by hand in `Program.cs`.

- **Business logic** catches exceptions, logs them, and returns `BusinessLogicResponse<T>` with an `ErrorType` and a user-facing message rather than throwing. API controllers turn failures into `Problem(...)` using the `GetHttpStatus()` extension.
- **View models** map to and from entities with static `FromModel` / `ToModel` methods; entities are not returned from the API directly. Enums serialize as strings.
- **Current user** comes from the `HttpContext.User.GetUserId()` extension.
- **Repositories** use EF Core, except for aggregate SQL, which uses Dapper on a new `NpgsqlConnection`. Raw SQL must double-quote the PascalCase table and column names.

**Dates and time zones:** timestamps are stored as UTC in `TIMESTAMP` (without time zone) columns. Npgsql requires such values to have `DateTimeKind.Unspecified`, so call `DateTime.SpecifyKind(..., Unspecified)` before writing or querying. The browser sends its IANA time zone as the `tz` query parameter (default `America/Los_Angeles`), and business logic uses NodaTime to convert local day boundaries to UTC. `ITimeProvider` / `TimeProvider` are the app's own types in `Services/Time`; the class name clashes with `System.TimeProvider`, so qualify it.

**Strava:**
- OAuth login is a custom handler in `Security/Authentication/Strava`.
- `StravaApiService` gets the current user's tokens, refreshing and saving them when expired. It depends on `HttpContext`, so it cannot run outside a request as written.
- `StravaActivitySyncService` runs when the user triggers it (`POST /api/strava-activity-sync`). It inserts recent activities not already stored, making one extra API call per activity because the list endpoint omits calories.
- `StravaWebhookController` verifies subscriptions, but only logs incoming events; it does not import them.

**Identity and tokens:** Identity uses custom entities with `Guid` keys (`Models/Identity`) and scaffolded Razor Pages in `Areas/Identity`. `ApplicationUserManager` overrides the Identity token methods with Dapper SQL against `AspNetUserTokens`, encrypting `access_token` and `refresh_token`. Always go through it to read or write tokens. `ProtectPersonalData` is on, so changing the data protection application name, purpose string or keys makes existing encrypted data unreadable.

**Exercise statistics:** `/exercise/{day|week|month|year}` groups activities in SQL by the user's local dates; business logic adds the empty periods. Weeks start on Monday, as in Strava, PostgreSQL and Luxon.

**Foods:** a `MasterFood` with a null `OwnerUserId` is shared with everyone; otherwise it is private to that user. Name + version is unique among shared foods and per owner, enforced by two filtered indexes. Searches use the lowercased `NameNormalized` and `BarcodeNormalized` columns.

**Weight:** a user has at most one `WeightEntry` per date and one `WeightGoal` per start date, so the API saves both with `PUT` by date (add or replace). The goal with the newest start date is the current one. `WeightHistory` computes progress; whether a goal means losing or gaining depends on the weight when it started.

**Front end:** Knockout view models, Luxon for dates, and Bootstrap 5, written as inline scripts in each view's `Scripts` section. `wwwroot/js/site.js` holds shared code (the Strava sync modal, API error messages, exercise statistics and weight summary formatting). Libraries load from CDNs in `Views/Shared/_Layout.cshtml` (Chart.js only on the Exercise and Weight pages); the local `~/lib` references there are commented out, so editing `libman.json` does not change what the pages load.

The food diary's Add Food modal has three uses: add a searched food, create a new food, or edit an existing entry (`newFoodEntry.entryId` is set). New foods are always private to the user; `MasterFood.IsShared` is not used yet.
