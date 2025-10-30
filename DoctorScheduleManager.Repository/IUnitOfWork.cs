using DoctorScheduleManager.Repository.IRepositories;

namespace DoctorScheduleManager.Repository
{
    public interface IUnitOfWork : IDisposable
    {
        IAttendeeRepository Attendees { get; }
        IEventStatusRepository EventStatuses { get; }
        ICalendarEventRepository CalendarEvents { get; }
        IEventAttendanceRepository EventAttendances { get; }

        int Commit();
    }
}