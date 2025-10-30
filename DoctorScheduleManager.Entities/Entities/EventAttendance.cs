namespace DoctorScheduleManager.Entities.Entities
{
    public class EventAttendance : Entity<int>
    {
        public bool IsAttending { get; set; }
        public int CalendarEventId { get; set; }
        public CalendarEvent Event { get; set; }
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }
}