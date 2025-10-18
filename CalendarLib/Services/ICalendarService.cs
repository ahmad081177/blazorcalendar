using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CalendarLib.Models;

namespace CalendarLib.Services
{
    /// <summary>
    /// Interface that consumers must implement to provide calendar data from their database
    /// </summary>
    public interface ICalendarService
    {
        /// <summary>
        /// Get events within a date range
        /// </summary>
        Task<List<CalendarEvent>> GetEventsAsync(DateTime startDate, DateTime endDate);
        
        /// <summary>
        /// Add a new event
        /// </summary>
        Task<CalendarEvent> AddEventAsync(CalendarEvent calendarEvent);
        
        /// <summary>
        /// Update an existing event
        /// </summary>
        Task<CalendarEvent> UpdateEventAsync(CalendarEvent calendarEvent);
        
        /// <summary>
        /// Delete an event by ID
        /// </summary>
        Task<bool> DeleteEventAsync(int eventId);
        
        /// <summary>
        /// Get a single event by ID
        /// </summary>
        Task<CalendarEvent?> GetEventByIdAsync(int eventId);
    }
}
