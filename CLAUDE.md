# CLAUDE.md

Este archivo brinda guía a Claude Code (claude.ai/code) para trabajar con el código de este repositorio.

## Qué es esto

Una pequeña aplicación ASP.NET Core (.NET 9, C# 13) cuyo propósito real es un único receptor de webhooks: recibe notificaciones de estado de tracking de Transoftweb y las agrega a un archivo de log. El controlador/vistas Home de MVC son solo el scaffold por defecto del proyecto y no son el foco de este repo.

## Comandos

Ejecutar desde la raíz del repo o desde `WebhookTransoftweb/`:

- Build: `dotnet build`
- Run: `dotnet run --project WebhookTransoftweb`
- Run con hot reload: `dotnet watch run --project WebhookTransoftweb`

No hay proyectos de test en esta solución.

Puertos por defecto (según `WebhookTransoftweb/Properties/launchSettings.json`): `http://localhost:5254`, `https://localhost:7293`.

### Probar el webhook manualmente

Enviar un POST con un payload JSON a `http://localhost:<puerto>/api/transoftweb/notification`, por ejemplo con Postman o curl, incluyendo el header `X-Transoft-Webhook-Secret` con el mismo valor que `Transoftweb:WebhookSecret` (sin él, la respuesta es 401, o 503 si el secreto no está configurado):

```json
{
  "NotificationCode": "123",
  "Data": {
    "TrackingCode": "ABC123",
    "Status": "Delivered",
    "StatusDescription": "Entregado en domicilio",
    "StatusComment": "Recibió el portero",
    "StatusDate": "2024-06-01T14:30:00",
    "ShipmentId": "...",
    "EventId": "..."
  }
}
```

Para exponer el endpoint local a internet y probar el envío real de webhooks, usar ngrok (`ngrok http <puerto>`) — ver README.md para el detalle completo.

## Arquitectura

- Proyecto único: `WebhookTransoftweb/WebhookTransoftweb.csproj` (ASP.NET Core MVC, `Microsoft.NET.Sdk.Web`).
- `Program.cs` es el template estándar de minimal hosting (`AddControllersWithViews`, ruta MVC por defecto `{controller=Home}/{action=Index}/{id?}`) — no se agregaron servicios ni middleware personalizados.
- **`Controllers/WebhookController.cs`** es la lógica real de la aplicación:
  - Ruta: `[Route("api/transoftweb/notification")]`, una única acción `[HttpPost]` llamada `Receive`.
  - Antes del model binding, `Filters/TransoftwebWebhookSecretFilter.cs` (aplicado con `[TypeFilter]`) compara el header `X-Transoft-Webhook-Secret` en tiempo constante con la configuración `Transoftweb:WebhookSecret` (User Secrets en desarrollo, `Transoftweb__WebhookSecret` en servidor; nunca en `appsettings*.json`). Si falta o no coincide → 401; si el secreto no está configurado → 503 para todo. El valor del secreto nunca debe escribirse en el log ni en la consola.
  - Bindea el cuerpo del request a `WebhookTrackingStatusInfo`.
  - Re-serializa el payload a JSON indentado y lo agrega, con timestamp UTC, a `log.txt` en `AppDomain.CurrentDomain.BaseDirectory` (es decir, la carpeta de salida del build junto al ejecutable, no la raíz del repo).
  - La escritura del log está envuelta en un `while` que reintenta ante `IOException` cada 100ms hasta lograrlo — no tiene límite de reintentos, por lo que un archivo de log bloqueado/inaccesible de forma persistente dejaría el request colgado indefinidamente. Tener esto en cuenta antes de cambiar la estrategia de logging.
  - `HomeController.cs` y la carpeta `Views/` son el scaffold por defecto sin modificar (Index/Privacy/Error) y en general pueden ignorarse salvo que la tarea sea específicamente sobre ellos.
- **Los modelos** están en `Models/WebhookTransoftweb/` pero usan el namespace `Models.WebhookTransoftweb` — notar que esto difiere del namespace raíz del proyecto (`WebhookTransoftweb`), por lo que el import de estos tipos es `using Models.WebhookTransoftweb;`, no `using WebhookTransoftweb.Models.WebhookTransoftweb;`.
  - `WebhookTrackingStatusInfo`: payload de nivel superior — `NotificationCode` + `Data`.
  - `WebhookTrackingStatusData`: el cuerpo de la notificación — `TrackingCode`, `Status`, `StatusDescription`, `StatusDate`, `ShipmentId`, `EventId` (todas `required`) y `StatusComment` (opcional, `string?`). Si falta alguna de las `required`, el model binding falla.
  - `Models/ErrorViewModel.cs` no tiene relación — pertenece a la página de error del scaffold de MVC, en el namespace `WebhookTransoftweb.Models`.
