# WebhookTransoftweb

Una aplicación ASP.NET Core (.NET 9) para recibir y procesar notificaciones de estado de tracking vía webhook.

## Características

- API endpoint para recibir notificaciones de estados de tracking
- Validación del header `X-Transoft-Webhook-Secret` contra un secreto configurado (las notificaciones sin el secreto correcto se rechazan con 401)
- Registro automático de notificaciones recibidas en un archivo de log (el secreto nunca se registra)
- Modelo de datos estructurado para el procesamiento de notificaciones

## Tecnologías

- ASP.NET Core Razor Pages (.NET 9)
- C# 13.0
- JSON para la serialización/deserialización de datos

## Estructura del proyecto

- `Controllers/WebhookController.cs`: Controlador que recibe las notificaciones webhook
- `Filters/TransoftwebWebhookSecretFilter.cs`: Valida el header `X-Transoft-Webhook-Secret` antes de procesar la notificación
- `Models/WebhookTransoftweb/`: Modelos de datos para las notificaciones

## Configuración del secreto

El endpoint compara el header `X-Transoft-Webhook-Secret` con el valor de la clave de configuración `Transoftweb:WebhookSecret`. Ese valor **no** se guarda en el repositorio:

- **Desarrollo**: usar User Secrets (desde la carpeta `WebhookTransoftweb/`):
  `dotnet user-secrets set "Transoftweb:WebhookSecret" "<secreto>"`
- **Servidor**: variable de entorno `Transoftweb__WebhookSecret`.

Si el secreto no está configurado, el endpoint rechaza todas las notificaciones con 503 (no queda abierto por omisión).

## Cómo probar

### Localmente

1. Clonar el repositorio
2. Configurar el secreto (ver arriba)
3. Ejecutar el proyecto con `dotnet run` o desde Visual Studio
4. Utilizar herramientas como Postman para enviar una solicitud POST, con el header `X-Transoft-Webhook-Secret`, a:
   `http://localhost:[puerto]/api/transoftweb/notification`

### Exponer el endpoint a internet usando ngrok

Para probar el endpoint desde internet sin necesidad de un servidor, puedes usar ngrok:

1. **Instalar ngrok**:
   - Descargar desde [ngrok.com](https://ngrok.com/download)
   - Extraer el archivo y seguir las instrucciones de registro

2. **Ejecutar tu aplicación localmente**:dotnet run   Toma nota del puerto (por ejemplo, 5000)

3. **Abrir un túnel con ngrok**:ngrok http 5000   Reemplaza "5000" con el puerto donde se ejecuta tu aplicación

4. **Usar la URL proporcionada**:
   ngrok te dará dos URLs (HTTP y HTTPS), como:https://abc123.ngrok.io -> http://localhost:5000
5. **Enviar solicitudes al endpoint público**:https://abc123.ngrok.io/api/transoftweb/notification
La ventaja de ngrok es que proporciona automáticamente HTTPS y es accesible desde cualquier lugar en internet, facilitando las pruebas con servicios externos que necesiten enviar webhooks a tu API.

### Headers requeridos

| Header | Descripción |
|--------|-------------|
| `X-Transoft-Webhook-Secret` | Secreto compartido enviado por Transoftweb. Debe coincidir con `Transoftweb:WebhookSecret`; si falta o no coincide, se responde 401. No se registra en el log ni en la consola. |

### Ejemplo de payload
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

## Licencia

Este proyecto está bajo la Licencia MIT.