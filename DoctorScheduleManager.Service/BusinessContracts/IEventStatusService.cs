using DoctorScheduleManager.Entities.Entities;

namespace DoctorScheduleManager.Service.BusinessContracts
{
    public interface IEventStatusService
    {
        Task<EventStatus> AddEventStatus(EventStatus eventStatus);

        Task<bool> DeleteEventStatus(int id);

        Task<IEnumerable<EventStatus>> FindEventStatusesByName(string name);

        Task UpdateEventStatus(EventStatus eventStatus);

        Task<IEnumerable<EventStatus>> GetAllEventStatuses();

        Task<EventStatus> GetEventStatusById(int id);
    }
}