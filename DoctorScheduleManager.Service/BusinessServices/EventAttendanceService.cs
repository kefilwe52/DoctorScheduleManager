using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Repository;
using DoctorScheduleManager.Service.BusinessContracts;

namespace DoctorScheduleManager.Service.BusinessServices
{
    public class EventAttendanceService : IEventAttendanceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EventAttendanceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<EventAttendance> AddAttendance(EventAttendance eventAttendance)
        {
            await _unitOfWork.EventAttendances.AddAsync(eventAttendance);

            _unitOfWork.Commit();

            return eventAttendance;
        }

        public async Task<bool> DeleteAttendance(int id)
        {
            var attendance = await _unitOfWork.EventAttendances.FindOneAsync(x => x.Id == id);

            if (attendance == null) return false;

            _unitOfWork.EventAttendances.Delete(attendance);

            _unitOfWork.Commit();

            return true;
        }

        public Task<IEnumerable<EventAttendance>> GetAllAttendances()
        {
            return _unitOfWork.EventAttendances.GetAllAsync();
        }

        public async Task<EventAttendance> GetAttendanceById(int id)
        {
            return await _unitOfWork.EventAttendances.FindOneAsync(x => x.Id == id);
        }

        public async Task UpdateAttendance(EventAttendance eventAttendance)
        {
            var existingEvent = await _unitOfWork.EventAttendances.FindOneAsync(x => x.Id == eventAttendance.Id);

            if (existingEvent == null)
                return;

            _unitOfWork.EventAttendances.Update(eventAttendance);
            _unitOfWork.Commit();
        }
    }
}