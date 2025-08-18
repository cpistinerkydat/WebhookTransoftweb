# WebhookTransoftweb

Una aplicación ASP.NET Core (.NET 9) para recibir y procesar notificaciones de estado de tracking vía webhook.

## Características

- API endpoint para recibir notificaciones de estados de tracking
- Registro automático de notificaciones recibidas en un archivo de log
- Modelo de datos estructurado para el procesamiento de notificaciones

## Tecnologías

- ASP.NET Core Razor Pages (.NET 9)
- C# 13.0
- JSON para la serialización/deserialización de datos

## Estructura del proyecto

- `Controllers/WebhookController.cs`: Controlador que recibe las notificaciones webhook
- `Models/WebhookTransoftweb/`: Modelos de datos para las notificaciones

## Cómo probar

### Localmente

1. Clonar el repositorio
2. Ejecutar el proyecto con `dotnet run` o desde Visual Studio
3. Utilizar herramientas como Postman para enviar una solicitud POST a:
   `http://localhost:[puerto]/api/transoftweb/notification`

### Ejemplo de payload

```json
{
  "NotificationCode": "123",
  "Data": {
    "TrackingCode": "ABC123",
    "Status": "Delivered",
    "StatusDescription": "Entregado en domicilio",
    "StatusDate": "2024-06-01T14:30:00"
  }
}
```

## Licencia

Este proyecto está bajo la Licencia MIT.