using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Repository;
using DoctorScheduleManager.Service.BusinessContracts;

namespace DoctorScheduleManager.Service.BusinessServices
{
    public class EventStatusService : IEventStatusService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EventStatusService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<EventStatus> AddEventStatus(EventStatus eventStatus)
        {
            var existingStatus = await _unitOfWork.EventStatuses.FindByAsync(x => x.Name == eventStatus.Name);

            if (existingStatus.Any())
                throw new InvalidOperationException("An event status with the same nam already exists.");

            await _unitOfWork.EventStatuses.AddAsync(eventStatus);
            _unitOfWork.Commit();

            return eventStatus;
        }

        public async Task<bool> DeleteEventStatus(int id)
        {
            var eventStatus = await _unitOfWork.EventStatuses.FindOneAsync(x => x.Id == id);

            if (eventStatus == null) return false;

            _unitOfWork.EventStatuses.Delete(eventStatus);
            _unitOfWork.Commit();

            return true;
        }

        public async Task<IEnumerable<EventStatus>> FindEventStatusesByName(string name)
        {
            return await _unitOfWork.EventStatuses.FindByAsync(x => x.Name.Contains(name));
        }

        public async Task<IEnumerable<EventStatus>> GetAllEventStatuses()
        {
            return await _unitOfWork.EventStatuses.GetAllAsync();
        }

        public async Task<EventStatus> GetEventStatusById(int id)
        {
            return await _unitOfWork.EventStatuses.FindOneAsync(x => x.Id == id);
        }

        public async Task UpdateEventStatus(EventStatus eventStatus)
        {
            var existingEventStatus = await _unitOfWork.EventStatuses.FindOneAsync(x => x.Id == eventStatus.Id);

            if (existingEventStatus == null)
                return;

            _unitOfWork.EventStatuses.Update(eventStatus);
            _unitOfWork.Commit();
        }
    }
}