using DoctorScheduleManager.Entities.Context;
using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Repository.IRepositories;

namespace DoctorScheduleManager.Repository.Repositories
{
    public class CalendarEventRepository : GenericRepository<CalendarEvent>, ICalendarEventRepository
    {
        public CalendarEventRepository(DataContext context) : base(context)
        {
        }
    }
}