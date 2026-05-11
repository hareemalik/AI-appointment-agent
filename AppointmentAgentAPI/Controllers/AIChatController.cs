using AppointmentAgentAPI.Data;
using AppointmentAgentAPI.Models;
using AppointmentAgentAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AppointmentAgentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIChatController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        private readonly GoogleCalendarService _googleCalendarService;

        public AIChatController(
            IConfiguration configuration,
            AppDbContext context,
            GoogleCalendarService googleCalendarService)
        {
            _configuration = configuration;
            _context = context;
            _googleCalendarService = googleCalendarService;
        }

        [HttpPost]
        public async Task<IActionResult> Chat([FromBody] AIChatRequest request)
        {
            var apiKey = _configuration["OpenAI:ApiKey"];

            if (string.IsNullOrEmpty(apiKey))
            {
                return BadRequest(new { error = "OpenAI API key is missing." });
            }

            using var httpClient = new HttpClient();

            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            var prompt = $@"
You are an AI appointment booking assistant.

Extract appointment booking information from the customer message.

Return ONLY valid JSON. No markdown. No explanation.

Required JSON format:
{{
  ""intent"": ""book"" or ""cancel"" or ""general"",
  ""isComplete"": true or false,
  ""fullName"": ""customer full name or empty"",
  ""phone"": ""phone number or empty"",
  ""email"": ""email or empty"",
  ""service"": ""service name or empty"",
  ""appointmentDateTime"": ""YYYY-MM-DDTHH:mm:ss or empty"",
  ""addToGoogleCalendar"": true or false,
  ""reply"": ""short helpful reply to user""
}}

Rules:
- If fullName, phone, service, and appointmentDateTime are present, set isComplete true.
- If any required detail is missing, set isComplete false.
- If customer says yes to Google Calendar, set addToGoogleCalendar true.
- If customer says no to Google Calendar, set addToGoogleCalendar false.
- If Google Calendar is not mentioned, set addToGoogleCalendar false.
- If the date/day seems inconsistent, ask the user to confirm.
- Today is 2026-05-11.
- Business is a clinic appointment booking system.

Customer message:
{request.Message}
";

            var body = new
            {
                model = "gpt-5-mini",
                input = prompt
            };

            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(
                "https://api.openai.com/v1/responses",
                content
            );

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return BadRequest(new { error = responseText });
            }

            using var doc = JsonDocument.Parse(responseText);

            string aiText = "";

            if (doc.RootElement.TryGetProperty("output_text", out var outputText))
            {
                aiText = outputText.GetString() ?? "";
            }
            else if (doc.RootElement.TryGetProperty("output", out var outputArray))
            {
                foreach (var item in outputArray.EnumerateArray())
                {
                    if (item.TryGetProperty("content", out var contentArray))
                    {
                        foreach (var c in contentArray.EnumerateArray())
                        {
                            if (c.TryGetProperty("text", out var text))
                            {
                                aiText = text.GetString() ?? "";
                                break;
                            }
                        }
                    }
                }
            }

            AIExtractedBooking? extracted;

            try
            {
                extracted = JsonSerializer.Deserialize<AIExtractedBooking>(
                    aiText,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );
            }
            catch
            {
                return Ok(new
                {
                    reply = "Sorry, I could not understand the booking details."
                });
            }

            if (extracted == null)
            {
                return Ok(new
                {
                    reply = "Sorry, I could not understand the booking details."
                });
            }

            if (!extracted.IsComplete)
            {
                return Ok(new
                {
                    reply = extracted.Reply
                });
            }

            int businessId = 1;

            var customer = new Customer
            {
                BusinessId = businessId,
                FullName = extracted.FullName,
                Phone = extracted.Phone,
                Email = extracted.Email
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.ServiceName == extracted.Service);

            if (service == null)
            {
                service = new Service
                {
                    BusinessId = businessId,
                    ServiceName = extracted.Service,
                    DurationMinutes = 30,
                    Price = 0
                };

                _context.Services.Add(service);
                await _context.SaveChangesAsync();
            }

            var appointment = new Appointment
            {
                BusinessId = businessId,
                CustomerId = customer.CustomerId,
                ServiceId = service.ServiceId,
                AppointmentDateTime = DateTime.Parse(extracted.AppointmentDateTime),
                Status = "Booked",
                Notes = "Booked by AI chatbot",
                AddToGoogleCalendar = extracted.AddToGoogleCalendar
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            string? calendarEventId = null;

            if (extracted.AddToGoogleCalendar)
            {
                calendarEventId = await _googleCalendarService.CreateEventAsync(
                    extracted.Service,
                    appointment.AppointmentDateTime,
                    service.DurationMinutes,
                    $"Customer: {customer.FullName}\nPhone: {customer.Phone}\nEmail: {customer.Email}"
                );
            }

            var replyMessage = extracted.AddToGoogleCalendar
                ? $"Appointment booked successfully for {customer.FullName} on {appointment.AppointmentDateTime}. It has also been added to Google Calendar."
                : $"Appointment booked successfully for {customer.FullName} on {appointment.AppointmentDateTime}.";

            return Ok(new
            {
                reply = replyMessage,
                calendarEventId,
                appointment
            });
        }
    }

    public class AIChatRequest
    {
        public string Message { get; set; } = string.Empty;
    }

    public class AIExtractedBooking
    {
        public string Intent { get; set; } = string.Empty;
        public bool IsComplete { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Service { get; set; } = string.Empty;
        public string AppointmentDateTime { get; set; } = string.Empty;
        public bool AddToGoogleCalendar { get; set; }
        public string Reply { get; set; } = string.Empty;
    }
}