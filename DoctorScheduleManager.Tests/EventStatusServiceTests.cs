using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Repository;
using DoctorScheduleManager.Service.BusinessContracts;
using DoctorScheduleManager.Service.BusinessServices;
using Moq;
using System.Linq.Expressions;

namespace DoctorScheduleManager.Tests
{
    public class EventStatusServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly IEventStatusService _eventStatusService;

        public EventStatusServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _eventStatusService = new EventStatusService(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task AddEventStatus_With_New_Name_Should_Add_Event_Status()
        {
            // Arrange
            var status = new EventStatus { Id = 1, Name = "Rescheduled", Description = "Event rescheduled" };
            var emptyList = new List<EventStatus>().AsEnumerable();

            _unitOfWorkMock.Setup(u => u.EventStatuses
                           .FindByAsync(It.IsAny<Expression<Func<EventStatus, bool>>>()))
                           .ReturnsAsync(emptyList);

            _unitOfWorkMock.Setup(u => u.EventStatuses.AddAsync(status))
                .ReturnsAsync(status);

            // Act
            var result = await _eventStatusService.AddEventStatus(status);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Rescheduled", result.Name);
            Assert.Equal("Event rescheduled", result.Description);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task AddEventStatus_With_Existing_Name_Should_Throw_Exception()
        {
            // Arrange
            var newEventStatus = new EventStatus { Id = 1, Name = "Scheduled", Description = "New Scheduled" };
            var existingStatuses = new List<EventStatus> { new EventStatus { Id = 2, Name = "Scheduled", Description = "Event is scheduled" } }.AsEnumerable();

            _unitOfWorkMock.Setup(u => u.EventStatuses
                           .FindByAsync(It.IsAny<Expression<Func<EventStatus, bool>>>()))
                           .ReturnsAsync(existingStatuses);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _eventStatusService.AddEventStatus(newEventStatus));
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task GetAllEventStatuses_Should_Return_All_Exisiting_Statuses()
        {
            // Arrange
            var statuses = new List<EventStatus>
            {
                new EventStatus { Id = 1, Name = "Scheduled", Description = "Event schedule" },
                new EventStatus { Id = 2, Name = "Confirmed", Description = "Event confirmation" },
                new EventStatus { Id = 3, Name = "Cancelled", Description = "Event cancellation" }
            }.AsEnumerable();

            _unitOfWorkMock.Setup(u => u.EventStatuses.GetAllAsync())
                           .ReturnsAsync(statuses);

            // Act
            var result = await _eventStatusService.GetAllEventStatuses();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            Assert.Contains(result, s => s.Name == "Scheduled");
            Assert.Contains(result, s => s.Name == "Confirmed");
            Assert.Contains(result, s => s.Name == "Cancelled");
        }
    }
}