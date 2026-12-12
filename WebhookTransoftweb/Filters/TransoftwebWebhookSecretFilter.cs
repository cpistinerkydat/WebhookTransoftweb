using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebhookTransoftweb.Filters
{
	/// <summary>
	/// Rechaza la notificación si el header X-Transoft-Webhook-Secret no coincide con el secreto configurado
	/// en "Transoftweb:WebhookSecret". Corre antes del model binding, así que un request no autenticado
	/// recibe 401 sin que se procese el body. Si el secreto no está configurado, rechaza todo (falla cerrado).
	/// </summary>
	public class TransoftwebWebhookSecretFilter(IConfiguration configuration, ILogger<TransoftwebWebhookSecretFilter> logger) : IAuthorizationFilter
	{
		public const string HeaderName = "X-Transoft-Webhook-Secret";
		public const string ConfigKey = "Transoftweb:WebhookSecret";

		public void OnAuthorization(AuthorizationFilterContext context)
		{
			var expected = configuration[ConfigKey];
			if (string.IsNullOrEmpty(expected))
			{
				logger.LogError("No está configurado {ConfigKey}: se rechazan todas las notificaciones.", ConfigKey);
				context.Result = new StatusCodeResult(StatusCodes.Status503ServiceUnavailable);
				return;
			}

			var received = context.HttpContext.Request.Headers[HeaderName].ToString();

			// Se comparan los hashes en tiempo constante para no filtrar ni el contenido ni el largo del secreto.
			var matches = CryptographicOperations.FixedTimeEquals(
				SHA256.HashData(Encoding.UTF8.GetBytes(received)),
				SHA256.HashData(Encoding.UTF8.GetBytes(expected)));

			if (!matches)
			{
				// Nunca se registra el valor recibido, solo si vino o no.
				logger.LogWarning("Notificación rechazada: header {HeaderName} {Motivo}.",
					HeaderName, string.IsNullOrEmpty(received) ? "ausente" : "inválido");
				context.Result = new UnauthorizedResult();
			}
		}
	}
}
