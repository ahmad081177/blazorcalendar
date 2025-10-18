using CalendarLib.Models;
using CalendarLib.Services;
namespace CalendarTest
{
    public class MockCalendarService : ICalendarService
    {
        private static List<CalendarEvent> _events = new()
        {
            new CalendarEvent
            {
                Id = 1,
                Title = "Team Meeting",
                Description = "Weekly standup",
                StartTime = DateTime.Now.AddHours(2),
                EndTime = DateTime.Now.AddHours(3),
                IsOutOfOffice = false
            },
            new CalendarEvent
            {
                Id = 2,
                Title = "Lunch Break",
                Description = "Lunch with team",
                StartTime = DateTime.Now.AddDays(1).AddHours(12),
                EndTime = DateTime.Now.AddDays(1).AddHours(13),
                IsOutOfOffice = true
            }
        };

        private static int _nextId = 3;

        public Task<List<CalendarEvent>> GetEventsAsync(DateTime startDate, DateTime endDate)
        {
            var events = _events
                .Where(e => e.StartTime < endDate && e.EndTime > startDate)
                .ToList();
            return Task.FromResult(events);
        }

        public Task<CalendarEvent> AddEventAsync(CalendarEvent calendarEvent)
        {
            calendarEvent.Id = _nextId++;
            _events.Add(calendarEvent);
            return Task.FromResult(calendarEvent);
        }

        public Task<CalendarEvent> UpdateEventAsync(CalendarEvent calendarEvent)
        {
            var existing = _events.FirstOrDefault(e => e.Id == calendarEvent.Id);
            if (existing != null)
            {
                existing.Title = calendarEvent.Title;
                existing.Description = calendarEvent.Description;
                existing.StartTime = calendarEvent.StartTime;
                existing.EndTime = calendarEvent.EndTime;
                existing.IsOutOfOffice = calendarEvent.IsOutOfOffice;
            }
            return Task.FromResult(calendarEvent);
        }
        public Task<bool> DeleteEventAsync(int eventId)
        {
            var e = _events.FirstOrDefault(e => e.Id == eventId);
            if (e != null)
            {
                _events.Remove(e);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
        public Task<CalendarEvent?> GetEventByIdAsync(int eventId)
        {
            var e = _events.FirstOrDefault(e => e.Id == eventId);
            return Task.FromResult(e);
        }

    }
}