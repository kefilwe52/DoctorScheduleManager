using DoctorScheduleManager.Entities.Entities;

namespace DoctorScheduleManager.Service.BusinessContracts
{
    public interface IAttendeeService
    {
        Task<Attendee> AddAttendee(Attendee attendee);

        Task<IEnumerable<Attendee>> GetAllAttendees();

        Task<Attendee> GetAttendeeByIdc(int id);

        Task<IEnumerable<Attendee>> FindAttendeesByEmail(string email);

        Task UpdateAttendee(Attendee attendee);

        Task<bool> DeleteAttendee(int id);
    }
}