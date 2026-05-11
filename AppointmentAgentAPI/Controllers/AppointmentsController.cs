using AppointmentAgentAPI.Data;
using AppointmentAgentAPI.Models;
using AppointmentAgentAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentAgentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly GoogleCalendarService _googleCalendarService;

        public AppointmentsController(
            AppDbContext context,
            GoogleCalendarService googleCalendarService)
        {
            _context = context;
            _googleCalendarService = googleCalendarService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAppointments()
        {
            var appointments = await _context.Appointments.ToListAsync();
            return Ok(appointments);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment(Appointment appointment)
        {
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            string? calendarEventId = null;

            if (appointment.AddToGoogleCalendar)
            {
                calendarEventId = await _googleCalendarService.CreateEventAsync(
                    "Appointment Booking",
                    appointment.AppointmentDateTime,
                    30,
                    appointment.Notes
                );
            }

            return Ok(new
            {
                message = appointment.AddToGoogleCalendar
                    ? "Appointment booked successfully and added to Google Calendar."
                    : "Appointment booked successfully.",
                calendarEventId,
                appointment
            });
        }

        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
                return NotFound(new { message = "Appointment not found" });

            appointment.Status = "Cancelled";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Appointment cancelled successfully"
            });
        }
    }
}