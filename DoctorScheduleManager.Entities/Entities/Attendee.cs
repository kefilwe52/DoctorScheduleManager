using System.ComponentModel.DataAnnotations;

namespace DoctorScheduleManager.Entities.Entities
{
    public class Attendee : Entity<int>
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        public string Email { get; set; }

        public List<EventAttendance> EventAttendances { get; set; }
    }
}