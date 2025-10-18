using System;

namespace CalendarLib.Models
{
    /// <summary>
    /// Represents a calendar event
    /// </summary>
    public class CalendarEvent
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsOutOfOffice { get; set; }
    }
}
