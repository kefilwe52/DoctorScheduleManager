using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Repository;
using DoctorScheduleManager.Service.BusinessContracts;
using DoctorScheduleManager.Service.BusinessServices;
using Moq;
using System.Linq.Expressions;

namespace DoctorScheduleManager.Tests
{
    public class AttendeeServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly IAttendeeService _attendeeService;

        public AttendeeServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _attendeeService = new AttendeeService(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task AddAttendee_With_NewEmail_ShouldBe_Added_In_DB()
        {
            // Arrange
            var newAttendee = new Attendee { Id = 1, Name = "Kefilwe", Email = "Kefilwe@gmail.com" };
            var emptyList = new List<Attendee>().AsEnumerable();

            _unitOfWorkMock.Setup(u => u.Attendees
                           .FindByAsync(It.IsAny<Expression<Func<Attendee, bool>>>()))
                           .ReturnsAsync(emptyList);

            _unitOfWorkMock.Setup(u => u.Attendees.AddAsync(newAttendee))
                .ReturnsAsync(newAttendee);

            // Act
            var result = await _attendeeService.AddAttendee(newAttendee);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Kefilwe", result.Name);
            Assert.Equal("Kefilwe@gmail.com", result.Email);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task AddAttendee_WithExisting_Email_Should_Throw_Invalid_Operation_Exception()
        {
            // Arrange
            var newAttendee = new Attendee { Id = 1, Name = "Kefilwe", Email = "Kefilwe@gmail.com" };
            var existingAttendees = new List<Attendee> { new() { Id = 2, Name = "Existing Kefilwe", Email = "Kefilwe@gmail.com" } }.AsEnumerable();

            _unitOfWorkMock.Setup(u => u.Attendees.FindByAsync(It.IsAny<Expression<Func<Attendee, bool>>>()))
                .ReturnsAsync(existingAttendees);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _attendeeService.AddAttendee(newAttendee));
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task DeleteAttendee_Should_Return_True_When_Deleted()
        {
            // Arrange
            var attendeeId = 1;
            var existingAttendee = new Attendee { Id = attendeeId, Name = "Kefilwe", Email = "Kefilwe@gmail.com" };

            _unitOfWorkMock.Setup(u => u.Attendees.FindOneAsync(It.IsAny<Expression<Func<Attendee, bool>>>()))
                .ReturnsAsync(existingAttendee);

            // Act
            var result = await _attendeeService.DeleteAttendee(attendeeId);

            // Assert
            Assert.True(result);
            _unitOfWorkMock.Verify(u => u.Attendees.Delete(existingAttendee), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task DeleteAttendee_With_Invalid_Attendee_Id_Should_Return_False()
        {
            // Arrange
            var attendeeId = 10;
            Attendee nullAttendee = null;

            _unitOfWorkMock.Setup(u => u.Attendees.FindOneAsync(It.IsAny<Expression<Func<Attendee, bool>>>()))
                           .ReturnsAsync(nullAttendee);

            // Act
            var result = await _attendeeService.DeleteAttendee(attendeeId);

            // Assert
            Assert.False(result);
            _unitOfWorkMock.Verify(u => u.Attendees.Delete(It.IsAny<Attendee>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task GetAttendeeById_With_Correct_Id_ShouldReturnAttendee()
        {
            // Arrange
            var attendeeId = 1;
            var expectedAttendee = new Attendee { Id = attendeeId, Name = "Kefilwe", Email = "Kefilwe@gmail.com" };

            _unitOfWorkMock.Setup(u => u.Attendees.FindOneAsync(It.IsAny<Expression<Func<Attendee, bool>>>()))
                           .ReturnsAsync(expectedAttendee);

            // Act
            var result = await _attendeeService.GetAttendeeByIdc(attendeeId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(attendeeId, result.Id);
            Assert.Equal("Kefilwe", result.Name);
        }

        [Fact]
        public async Task GetAttendeeById_With_Invalid_Id_Should_Return_Null()
        {
            // Arrange
            var attendeeId = 999;
            Attendee nullAttendee = null;

            _unitOfWorkMock.Setup(u => u.Attendees.FindOneAsync(It.IsAny<Expression<Func<Attendee, bool>>>()))
                           .ReturnsAsync(nullAttendee);

            // Act
            var result = await _attendeeService.GetAttendeeByIdc(attendeeId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAttendee_With_Valid_Id_Should_Update_Attendee()
        {
            // Arrange
            var attendeeToUpdate = new Attendee { Id = 1, Name = "Kay", Email = "Kay@example.com" };
            var existingAttendee = new Attendee { Id = 1, Name = "Kefilwe", Email = "Kefilwe@gmail.com" };

            _unitOfWorkMock.Setup(u => u.Attendees.FindOneAsync(It.IsAny<Expression<Func<Attendee, bool>>>()))
                           .ReturnsAsync(existingAttendee);

            // Act
            await _attendeeService.UpdateAttendee(attendeeToUpdate);

            // Assert
            _unitOfWorkMock.Verify(u => u.Attendees.Update(attendeeToUpdate), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task UpdateAttendee_With_Invalid_Id_Should_Not_Update()
        {
            // Arrange
            var attendeeToUpdate = new Attendee { Id = 10, Name = "southafrica", Email = "africa@mail.com" };
            Attendee nullAttendee = null;

            _unitOfWorkMock.Setup(u => u.Attendees.FindOneAsync(It.IsAny<Expression<Func<Attendee, bool>>>()))
                           .ReturnsAsync(nullAttendee);

            // Act
            await _attendeeService.UpdateAttendee(attendeeToUpdate);

            // Assert
            _unitOfWorkMock.Verify(u => u.Attendees.Update(It.IsAny<Attendee>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task GetAllAttendees_Should_Return_All_Existing_Attendees()
        {
            // Arrange
            var expectedAttendees = new List<Attendee>
            {
                new() { Id = 1, Name = "Kefilwe", Email = "Kefilwe@gmail.com" },
                new() { Id = 2, Name = "Lerato", Email = "Lerato@gmail.com" }
            }.AsEnumerable();

            _unitOfWorkMock.Setup(u => u.Attendees.GetAllAsync())
                .ReturnsAsync(expectedAttendees);

            // Act
            var result = await _attendeeService.GetAllAttendees();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }
    }
}