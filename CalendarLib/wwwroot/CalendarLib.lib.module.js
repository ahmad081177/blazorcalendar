// CalendarLib.lib.module.js - Automatically loaded by Blazor
export function afterWebStarted(blazor) {
    console.log('CalendarLib module loaded');
    
    // Check if FullCalendar is already loaded
    if (!window.FullCalendar) {
        console.log('Loading FullCalendar from CDN...');
        loadFullCalendar();
    } else {
        console.log('FullCalendar already loaded');
    }
}

function loadFullCalendar() {
    // Load FullCalendar CSS
    const link = document.createElement('link');
    link.rel = 'stylesheet';
    link.href = 'https://cdn.jsdelivr.net/npm/fullcalendar@6.1.15/index.global.min.css';
    document.head.appendChild(link);
    
    // Load FullCalendar JS
    const script = document.createElement('script');
    script.src = 'https://cdn.jsdelivr.net/npm/fullcalendar@6.1.15/index.global.min.js';
    script.onload = function() {
        console.log('FullCalendar loaded successfully');
    };
    script.onerror = function() {
        console.error('Failed to load FullCalendar from CDN');
    };
    document.head.appendChild(script);
}

// Store multiple calendar instances
window._calendars = window._calendars || {};

window.initCalendarWidget = function (calendarId, dotnetHelper) {
    console.log("initCalendarWidget called for:", calendarId);
    
    if (!window.FullCalendar) {
        console.error("FullCalendar JS not loaded!");
        return;
    }

    const calendarEl = document.getElementById(calendarId);
    if (!calendarEl) {
        console.error("Calendar element not found:", calendarId);
        return;
    }

    try {
        const calendar = new FullCalendar.Calendar(calendarEl, {
            initialView: 'timeGridWeek',
            selectable: true,
            editable: true,
            height: 'auto',
            headerToolbar: {
                left: 'prev,next today',
                center: 'title',
                right: 'dayGridMonth,timeGridWeek,timeGridDay'
            },
            select: async function (info) {
                console.log("Calendar select event:", info);
                try {
                    await dotnetHelper.invokeMethodAsync("OnSelect", info.startStr, info.endStr);
                } catch (err) {
                    console.error("Error in select callback:", err);
                }
            },
            eventClick: async function (info) {
                console.log("Calendar event click:", info.event.id);
                try {
                    await dotnetHelper.invokeMethodAsync("OnEventClick", parseInt(info.event.id));
                } catch (err) {
                    console.error("Error in eventClick callback:", err);
                }
            },
            events: async function (fetchInfo, successCallback, failureCallback) {
                console.log("Loading events for range:", fetchInfo.startStr, "to", fetchInfo.endStr);
                try {
                    const json = await dotnetHelper.invokeMethodAsync("GetEvents", fetchInfo.startStr, fetchInfo.endStr);
                    console.log("Events JSON received:", json);
                    const events = JSON.parse(json);
                    console.log("Parsed events:", events);
                    successCallback(events);
                } catch (err) {
                    console.error("Failed to load events", err);
                    failureCallback(err);
                }
            }
        });

        console.log("Calendar object created, rendering...");
        calendar.render();
        window._calendars[calendarId] = calendar;
        console.log("Calendar rendered successfully:", calendarId);
        
    } catch (error) {
        console.error("Error creating or rendering calendar:", error);
    }
};

window.refreshCalendarWidget = function (calendarId) {
    console.log("refreshCalendarWidget called for:", calendarId);
    const calendar = window._calendars[calendarId];
    if (calendar) {
        calendar.refetchEvents();
    } else {
        console.warn("Cannot refresh calendar - calendar not found:", calendarId);
    }
};

window.calendarNavigateWidget = function (calendarId, dir) {
    console.log("calendarNavigateWidget called:", calendarId, dir);
    const calendar = window._calendars[calendarId];
    if (!calendar) {
        console.warn("Cannot navigate calendar - calendar not found:", calendarId);
        return;
    }
    
    if (dir === "next") calendar.next();
    else if (dir === "prev") calendar.prev();
    else if (dir === "today") calendar.today();
};
