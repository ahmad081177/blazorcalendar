# CalendarLib - Blazor Calendar Widget

A reusable Blazor calendar widget library with FullCalendar integration. This library provides a clean, simple API for adding calendar functionality to your Blazor applications without worrying about JavaScript interop details.

## Features

✅ **Zero Configuration** - No manual script references needed  
✅ **Database Agnostic** - Consumer implements their own data access  
✅ **Automatic Script Loading** - FullCalendar loads automatically from CDN  
✅ **Multiple Instances** - Support for multiple calendars on one page  
✅ **Full CRUD Operations** - Create, Read, Update, Delete events  
✅ **Responsive UI** - Bootstrap-based modal dialogs  
✅ **TypeScript Ready** - Clean JavaScript module exports  

## Installation

### 1. Add Project Reference

In your consumer Blazor project:

```bash
dotnet add reference path/to/CalendarLib/CalendarLib.csproj
```

Or add to your `.csproj`:

```xml
<ItemGroup>
  <ProjectReference Include="path\to\CalendarLib\CalendarLib.csproj" />
</ItemGroup>
```

### 2. Implement ICalendarService

Create your service that implements `ICalendarService` with your database logic:

```csharp
using CalendarLib.Models;
using CalendarLib.Services;

namespace YourApp.Services
{
    public class MyCalendarService : ICalendarService
    {
        private readonly IDbContext _dbContext; // Your database context
        
        public MyCalendarService(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<CalendarEvent>> GetEventsAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbContext.Events
                .Where(e => e.StartTime < endDate && e.EndTime > startDate)
                .ToListAsync();
        }

        public async Task<CalendarEvent> AddEventAsync(CalendarEvent calendarEvent)
        {
            _dbContext.Events.Add(calendarEvent);
            await _dbContext.SaveChangesAsync();
            return calendarEvent;
        }

        public async Task<CalendarEvent> UpdateEventAsync(CalendarEvent calendarEvent)
        {
            _dbContext.Events.Update(calendarEvent);
            await _dbContext.SaveChangesAsync();
            return calendarEvent;
        }

        public async Task<bool> DeleteEventAsync(int eventId)
        {
            var event = await _dbContext.Events.FindAsync(eventId);
            if (event != null)
            {
                _dbContext.Events.Remove(event);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<CalendarEvent?> GetEventByIdAsync(int eventId)
        {
            return await _dbContext.Events.FindAsync(eventId);
        }
    }
}
```

### 3. Register Services in Program.cs

```csharp
using CalendarLib.Extensions;
using YourApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register Calendar Widget with your implementation
builder.Services.AddCalendarWidget<MyCalendarService>();

// ... other services

var app = builder.Build();
```

### 4. Use the Calendar Widget

Simply add the component to any Razor page:

```razor
@page "/calendar"
@using CalendarLib.Components

<PageTitle>Calendar</PageTitle>

<h3>My Calendar</h3>

<CalendarWidget />
```

That's it! No script references, no JavaScript, no configuration needed. 🎉

## Usage with Mock Data (for testing)

If you want to test without a database, create a mock service:

```csharp
using CalendarLib.Models;
using CalendarLib.Services;

namespace YourApp.Services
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
            var event = _events.FirstOrDefault(e => e.Id == eventId);
            if (event != null)
            {
                _events.Remove(event);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<CalendarEvent?> GetEventByIdAsync(int eventId)
        {
            var event = _events.FirstOrDefault(e => e.Id == eventId);
            return Task.FromResult(event);
        }
    }
}
```

Then register the mock service:

```csharp
using CalendarLib.Extensions;
builder.Services.AddCalendarWidget<MockCalendarService>();
```

## API Reference

### ICalendarService Interface

The consumer must implement this interface:

| Method | Description | Returns |
|--------|-------------|---------|
| `GetEventsAsync(DateTime start, DateTime end)` | Get events in date range | `Task<List<CalendarEvent>>` |
| `AddEventAsync(CalendarEvent event)` | Create new event | `Task<CalendarEvent>` |
| `UpdateEventAsync(CalendarEvent event)` | Update existing event | `Task<CalendarEvent>` |
| `DeleteEventAsync(int eventId)` | Delete event by ID | `Task<bool>` |
| `GetEventByIdAsync(int eventId)` | Get single event | `Task<CalendarEvent?>` |

### CalendarEvent Model

```csharp
public class CalendarEvent
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsOutOfOffice { get; set; }
}
```

## Advanced Features

### Multiple Calendars

You can have multiple calendar instances on the same page:

```razor
<div class="row">
    <div class="col-md-6">
        <h4>Team Calendar</h4>
        <CalendarWidget />
    </div>
    <div class="col-md-6">
        <h4>Personal Calendar</h4>
        <CalendarWidget />
    </div>
</div>
```

Each calendar instance is independent and maintains its own state.

### Custom Styling

The calendar uses Bootstrap 5 classes. You can override styles in your app's CSS:

```css
.calendar-widget {
    /* Custom styles */
}

.calendar-widget .fc-event {
    /* Custom event styles */
}
```

## How It Works

1. **Automatic Script Loading**: The `CalendarLib.lib.module.js` file is automatically loaded by Blazor's JavaScript module system
2. **FullCalendar CDN**: The library automatically loads FullCalendar from CDN on first use
3. **Dependency Injection**: Your `ICalendarService` implementation is injected into the widget
4. **JSInterop**: All JavaScript interaction is handled internally - consumers don't need to know about it

## Troubleshooting

### Calendar doesn't appear

1. Check browser console for errors
2. Verify `ICalendarService` is registered in `Program.cs`
3. Ensure your service implementation doesn't throw exceptions

### Events don't load

1. Check that `GetEventsAsync` returns data
2. Verify date range parameters are correct
3. Check browser console for JavaScript errors

## Dependencies

- .NET 8.0
- Microsoft.AspNetCore.Components.Web 8.0+
- FullCalendar 6.1.15 (loaded automatically from CDN)
- Bootstrap 5 (for modal styling)

## License

MIT License - Free to use in your projects

## Support

For issues or questions, please check the documentation or create an issue in the repository.
