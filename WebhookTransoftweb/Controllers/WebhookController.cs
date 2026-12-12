using Microsoft.AspNetCore.Mvc;
using Models.WebhookTransoftweb;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using WebhookTransoftweb.Filters;

namespace WebhookTransoftweb.Controllers
{
	[ApiController]
	[Route("api/transoftweb/notification")]
	[TypeFilter(typeof(TransoftwebWebhookSecretFilter))]
	public class WebhookController : ControllerBase
	{
		[HttpPost]
		public IActionResult Receive([FromBody] WebhookTrackingStatusInfo payload)
		{
			// Serializar el objeto recibido a JSON
			var options = new JsonSerializerOptions
			{
				Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Latin1Supplement),
				WriteIndented = true // For readability
			};

			var json = JsonSerializer.Serialize(payload, options);

			// El header X-Transoft-Webhook-Secret ya fue validado por TransoftwebWebhookSecretFilter
			// y nunca se escribe en el log ni en la consola.
			var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt");
			var logEntry = $"{DateTime.UtcNow:O} - Webhook recibido:\n{json}\n\n";

			var appendOK = false;

			// Intentar guardar el log en un bucle hasta que se logre
			while (!appendOK) 
			{
				try
				{
					// Intentar guardar el log
					System.IO.File.AppendAllText(logPath, logEntry, Encoding.UTF8);
					appendOK = true; // Si se guarda correctamente, salir del bucle
				}
				catch (IOException)
				{
					// Si hay un error de IO, esperar 100 ms y reintentar
					Thread.Sleep(100);
				}	
			}
			
			Console.WriteLine($"Webhook recibido: {json}");

			return Ok(new { message = "Webhook recibido correctamente" });
		}
	}
}