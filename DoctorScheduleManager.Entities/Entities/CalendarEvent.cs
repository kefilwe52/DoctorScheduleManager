using System.ComponentModel.DataAnnotations;

namespace DoctorScheduleManager.Entities.Entities
{
    public class CalendarEvent : Entity<int>
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(200)]
        public string Description { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int EventStatusId { get; set; }
        public EventStatus EventStatus { get; set; }
        public List<EventAttendance> EventAttendances { get; set; }
    }
}