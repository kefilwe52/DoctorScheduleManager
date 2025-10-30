using DoctorScheduleManager.Entities.Context;
using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Repository.IRepositories;

namespace DoctorScheduleManager.Repository.Repositories
{
    public class EventAttendanceRepository : GenericRepository<EventAttendance>, IEventAttendanceRepository
    {
        public EventAttendanceRepository(DataContext context) : base(context)
        {
        }
    }
}