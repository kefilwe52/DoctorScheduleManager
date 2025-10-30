using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Repository;
using DoctorScheduleManager.Service.BusinessContracts;

namespace DoctorScheduleManager.Service.BusinessServices
{
    public class CalendarEventService : ICalendarEventService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CalendarEventService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CalendarEvent> AddCalendarEvent(CalendarEvent calendarEvent)
        {
            var exisitingEvent = await _unitOfWork.CalendarEvents.FindByAsync(e =>
            e.StartTime < calendarEvent.EndTime && e.EndTime > calendarEvent.StartTime
            && e.Id != e.Id);

            if (exisitingEvent.Any())
                throw new InvalidOperationException("The event clashes with an existing event.");

            await _unitOfWork.CalendarEvents.AddAsync(calendarEvent);

            _unitOfWork.Commit();

            return calendarEvent;
        }

        public async Task<bool> DeleteCalendarEvent(int id)
        {
            var calendarEvent = await _unitOfWork.CalendarEvents.FindOneAsync(e => e.Id == id);

            if (calendarEvent == null) return false;

            _unitOfWork.CalendarEvents.Delete(calendarEvent);
            _unitOfWork.Commit();

            return true;
        }

        public async Task<IEnumerable<CalendarEvent>> FindCalendarEventByTitle(string title)
        {
            return await _unitOfWork.CalendarEvents.FindByAsync(e => e.Title.Contains(title));
        }

        public async Task<CalendarEvent> GetCalendarEventById(int id)
        {
            return await _unitOfWork.CalendarEvents.FindOneAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<CalendarEvent>> GetCalendarEvents()
        {
            return await _unitOfWork.CalendarEvents.GetAllAsync();
        }

        public Task<IEnumerable<CalendarEvent>> GetEventsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _unitOfWork.CalendarEvents.FindByAsync(e => e.StartTime >= startDate && e.EndTime <= endDate);
        }

        public async Task UpdateCalenderEvent(CalendarEvent calendarEvent)
        {
            var existingEvent = await _unitOfWork.CalendarEvents.FindOneAsync(e => e.Id == calendarEvent.Id);

            if (existingEvent == null)
                return;

            _unitOfWork.CalendarEvents.Update(calendarEvent);
            _unitOfWork.Commit();
        }
    }
}