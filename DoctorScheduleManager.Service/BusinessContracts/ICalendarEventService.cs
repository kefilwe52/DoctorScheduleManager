using DoctorScheduleManager.Entities.Entities;

namespace DoctorScheduleManager.Service.BusinessContracts
{
    public interface ICalendarEventService
    {
        Task<CalendarEvent> AddCalendarEvent(CalendarEvent calendarEvent);

        Task<bool> DeleteCalendarEvent(int id);

        Task<IEnumerable<CalendarEvent>> FindCalendarEventByTitle(string title);

        Task<IEnumerable<CalendarEvent>> GetCalendarEvents();

        Task<CalendarEvent> GetCalendarEventById(int id);

        Task UpdateCalenderEvent(CalendarEvent calendarEvent);

        Task<IEnumerable<CalendarEvent>> GetEventsByDateRange(DateTime startDate, DateTime endDate);
    }
}