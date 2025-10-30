using DoctorScheduleManager.Entities.Context;
using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Repository.IRepositories;

namespace DoctorScheduleManager.Repository.Repositories
{
    public class AttendeeRepository : GenericRepository<Attendee>, IAttendeeRepository
    {
        public AttendeeRepository(DataContext context) : base(context)
        {
        }
    }
}