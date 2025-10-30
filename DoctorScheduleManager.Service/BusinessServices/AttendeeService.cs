using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Repository;
using DoctorScheduleManager.Service.BusinessContracts;

namespace DoctorScheduleManager.Service.BusinessServices
{
    public class AttendeeService : IAttendeeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AttendeeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Attendee> AddAttendee(Attendee attendee)
        {
            var existingAttend = await _unitOfWork.Attendees.FindByAsync(x => x.Email == attendee.Email);

            if (existingAttend.Any())
                throw new InvalidOperationException("An attendee with the same email already exists.");

            await _unitOfWork.Attendees.AddAsync(attendee);

            _unitOfWork.Commit();

            return attendee;
        }

        public async Task<bool> DeleteAttendee(int id)
        {
            var attendee = await _unitOfWork.Attendees.FindOneAsync(x => x.Id == id);

            if (attendee == null) return false;

            _unitOfWork.Attendees.Delete(attendee);
            _unitOfWork.Commit();

            return true;
        }

        public async Task<IEnumerable<Attendee>> FindAttendeesByEmail(string email)
        {
            return await _unitOfWork.Attendees.FindByAsync(x => x.Email.Contains(email));
        }

        public async Task<IEnumerable<Attendee>> GetAllAttendees()
        {
            return await _unitOfWork.Attendees.GetAllAsync();
        }

        public async Task<Attendee> GetAttendeeByIdc(int id)
        {
            return await _unitOfWork.Attendees.FindOneAsync(x => x.Id == id);
        }

        public async Task UpdateAttendee(Attendee attendee)
        {
            var existingAttend = await _unitOfWork.Attendees.FindOneAsync(x => x.Id == attendee.Id);

            if (existingAttend == null)
                return;

            _unitOfWork.Attendees.Update(attendee);

            _unitOfWork.Commit();
        }
    }
}