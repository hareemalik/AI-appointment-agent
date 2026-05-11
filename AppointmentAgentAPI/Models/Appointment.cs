namespace AppointmentAgentAPI.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int BusinessId { get; set; }
        public int CustomerId { get; set; }
        public int ServiceId { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public string Status { get; set; } = "Booked";
        public string Notes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool AddToGoogleCalendar { get; set; } = false;
    }
}