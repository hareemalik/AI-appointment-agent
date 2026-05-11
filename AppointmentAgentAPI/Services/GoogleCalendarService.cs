using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;

namespace AppointmentAgentAPI.Services
{
    public class GoogleCalendarService
    {
        private readonly IConfiguration _configuration;

        public GoogleCalendarService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> CreateEventAsync(string title, DateTime startTime, int durationMinutes, string description)
        {
            var calendarId = _configuration["GoogleCalendar:CalendarId"];
            var serviceAccountFile = _configuration["GoogleCalendar:ServiceAccountFile"];

            var credential = GoogleCredential
                .FromFile(serviceAccountFile)
                .CreateScoped(CalendarService.Scope.Calendar);

            var service = new CalendarService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "Appointment Agent"
            });

            var calendarEvent = new Event
            {
                Summary = title,
                Description = description,
                Start = new EventDateTime
                {
                    DateTimeDateTimeOffset = new DateTimeOffset(startTime),
                    TimeZone = "Europe/London"
                },
                End = new EventDateTime
                {
                    DateTimeDateTimeOffset = new DateTimeOffset(startTime.AddMinutes(durationMinutes)),
                    TimeZone = "Europe/London"
                }
            };

            var createdEvent = await service.Events.Insert(calendarEvent, calendarId).ExecuteAsync();

            return createdEvent.Id;
        }
    }
}