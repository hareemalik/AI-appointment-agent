namespace AppointmentAgentAPI.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public int BusinessId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}