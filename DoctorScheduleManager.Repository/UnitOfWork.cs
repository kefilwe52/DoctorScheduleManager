using DoctorScheduleManager.Entities.Context;
using DoctorScheduleManager.Repository.IRepositories;
using DoctorScheduleManager.Repository.Repositories;

namespace DoctorScheduleManager.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private DataContext _dbContext;

        public UnitOfWork(DataContext context)
        {
            _dbContext = context;
        }

        public IAttendeeRepository Attendees => new AttendeeRepository(_dbContext);

        public IEventStatusRepository EventStatuses => new EventStatusRepository(_dbContext);

        public ICalendarEventRepository CalendarEvents => new CalendarEventRepository(_dbContext);

        public IEventAttendanceRepository EventAttendances => new EventAttendanceRepository(_dbContext);

        public int Commit()
        {
            return _dbContext.SaveChanges();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_dbContext != null)
                {
                    _dbContext.Dispose();
                    _dbContext = null;
                }
            }
        }
    }
}