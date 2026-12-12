
namespace Models.WebhookTransoftweb
{
	public class WebhookTrackingStatusData
	{
		public required string TrackingCode { get; set; }
		public required string Status { get; set; }
		public required string StatusDescription { get; set; }
		public required string StatusDate { get; set; }
		public required string ShipmentId { get; set; }
		public required string EventId { get; set; }
		public string? StatusComment { get; set; }
	}
}
