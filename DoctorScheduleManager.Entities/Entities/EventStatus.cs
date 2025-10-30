using System.ComponentModel.DataAnnotations;

namespace DoctorScheduleManager.Entities.Entities
{
    public class EventStatus : Entity<int>
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(100)]
        public string Description { get; set; }

        public ICollection<CalendarEvent> CalendarEvents { get; set; }
    }
}