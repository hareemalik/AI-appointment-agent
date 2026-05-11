namespace AppointmentAgentAPI.Models
{
    public class BusinessFAQ
    {
        public int BusinessFAQId { get; set; }
        public int BusinessId { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}