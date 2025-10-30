using DoctorScheduleManager.Entities.Context;
using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Repository.IRepositories;

namespace DoctorScheduleManager.Repository.Repositories
{
    public class EventStatusRepository : GenericRepository<EventStatus>, IEventStatusRepository
    {
        public EventStatusRepository(DataContext context) : base(context)
        {
        }
    }
}