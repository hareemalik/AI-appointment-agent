namespace AppointmentAgentAPI.Models
{
    public class Service
    {
        public int ServiceId { get; set; }
        public int BusinessId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
    }
}