# Repository instructions for GitHub Copilot

## Project purpose

This repository is a small ASP.NET Core MVC app targeting .NET 9. Its real application logic is a single webhook receiver for Transoftweb tracking-status notifications. The default MVC `HomeController` and `Views/` scaffold are not the main focus unless a task explicitly mentions the web UI.

## Commands

Run commands from the repository root or from `WebhookTransoftweb/`.

- Build: `dotnet build`
- Run: `dotnet run --project WebhookTransoftweb`
- Run with hot reload: `dotnet watch run --project WebhookTransoftweb`

There are currently no test projects or lint commands configured in this solution.

Default development URLs from `WebhookTransoftweb/Properties/launchSettings.json`:

- HTTP: `http://localhost:5254`
- HTTPS: `https://localhost:7293`

To manually test the webhook, send a JSON POST to `http://localhost:<port>/api/transoftweb/notification`. For external webhook testing against a local app, expose the selected local port with `ngrok http <port>`.

## Architecture

- Single project: `WebhookTransoftweb/WebhookTransoftweb.csproj` using `Microsoft.NET.Sdk.Web`, `net9.0`, nullable reference types, and implicit usings.
- `Program.cs` is the default minimal-hosting MVC setup: `AddControllersWithViews`, HTTPS redirection, static assets, authorization middleware, and the default MVC route `{controller=Home}/{action=Index}/{id?}`.
- `Controllers/WebhookController.cs` contains the core behavior:
  - Route: `api/transoftweb/notification`
  - Action: `POST Receive([FromBody] WebhookTrackingStatusInfo payload)`
  - Reads `X-Transoft-Webhook-Secret` from request headers.
  - Serializes the received payload as indented JSON using a JSON encoder configured for Basic Latin and Latin-1 supplement characters.
  - Appends the timestamp, webhook secret header, and JSON payload to `log.txt` under `AppDomain.CurrentDomain.BaseDirectory`, which is the build output folder beside the executable, not the repository root.
  - Retries `File.AppendAllText` forever on `IOException`, sleeping 100 ms between attempts. A persistently locked or inaccessible log file can leave the request waiting indefinitely, so preserve or intentionally redesign this behavior when changing logging.
- `Models/WebhookTransoftweb/` defines the webhook payload shape:
  - `WebhookTrackingStatusInfo`: top-level `NotificationCode` and `Data`.
  - `WebhookTrackingStatusData`: `TrackingCode`, `Status`, `StatusDescription`, `StatusDate`, and `ShipmentId`.

## Codebase conventions

- Webhook payload models live under `WebhookTransoftweb/Models/WebhookTransoftweb/` but use the namespace `Models.WebhookTransoftweb`. Import them with `using Models.WebhookTransoftweb;`, not a namespace rooted at `WebhookTransoftweb`.
- Webhook model properties are `required string` values. Payloads missing required fields will fail model binding/validation under the `[ApiController]` conventions.
- The webhook response is currently Spanish: `Webhook recibido correctamente`. Preserve existing Spanish user-facing text unless the task asks for localization changes.
- `log.txt` is intentionally ignored by `.gitignore`; do not commit runtime webhook logs.
