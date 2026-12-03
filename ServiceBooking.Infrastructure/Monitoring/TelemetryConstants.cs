using System.Diagnostics;

namespace ServiceBooking.Infrastructure.Monitoring;

public static class TelemetryConstants
{
    public const string ActivitySourceName = "ServiceBooking.Core";
    public static readonly ActivitySource ActivitySource = new(ActivitySourceName);


    // Custom OpenTelemetry Tag Keys
    public static class Tags
    {
        public const string BookingId = "booking.id";
        public const string BusinessId = "booking.business_id";
        public const string ServiceId = "booking.service_id";
        public const string BookingDateTime = "booking.datetime";
        public const string CustomerEmail = "booking.customer_email";
        public const string EventType = "event.type";
        public const string QueueName = "messaging.destination";
    }
}