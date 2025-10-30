using DoctorScheduleManager.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace DoctorScheduleManager.Entities.Context
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<CalendarEvent> CalendarEvents { get; set; }
        public DbSet<EventStatus> EventStatuses { get; set; }
        public DbSet<EventAttendance> EventAttendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EventStatus>().HasData(
                        new EventStatus { Id = 1, Name = "Scheduled", Description = "Event schedule" },
                        new EventStatus { Id = 2, Name = "Confirmed", Description = "Event cornfirmation " },
                        new EventStatus { Id = 3, Name = "Cancelled", Description = "Event cancellation" },
                        new EventStatus { Id = 4, Name = "Completed", Description = "Event completion" });
        }
    }
}