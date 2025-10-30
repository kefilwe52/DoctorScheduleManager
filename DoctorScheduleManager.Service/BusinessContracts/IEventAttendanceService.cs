using DoctorScheduleManager.Entities.Entities;

namespace DoctorScheduleManager.Service.BusinessContracts
{
    public interface IEventAttendanceService
    {
        Task<EventAttendance> AddAttendance(EventAttendance eventAttendance);

        Task<bool> DeleteAttendance(int id);

        Task<IEnumerable<EventAttendance>> GetAllAttendances();

        Task<EventAttendance> GetAttendanceById(int id);

        Task UpdateAttendance(EventAttendance eventAttendance);
    }
}