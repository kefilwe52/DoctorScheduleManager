using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Service.BusinessContracts;
using Microsoft.AspNetCore.Mvc;

namespace DoctorScheduleManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalendarEventController : ControllerBase
    {
        private readonly ICalendarEventService _eventService;

        public CalendarEventController(ICalendarEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEvents()
        {
            var calenderEvents = await _eventService.GetCalendarEvents();

            return Ok(calenderEvents);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(int id)
        {
            var calendarEvent = await _eventService.GetCalendarEventById(id);

            if (calendarEvent == null)
                return NotFound();

            return Ok(calendarEvent);
        }

        [HttpPost]
        public async Task<IActionResult> AddEvent(CalendarEvent calendarEvent)
        {
            try
            {
                var data = await _eventService.AddCalendarEvent(calendarEvent);

                return Ok(data);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, CalendarEvent calendarEvent)
        {
            try
            {
                if (id != calendarEvent.Id)
                    return BadRequest();

                await _eventService.UpdateCalenderEvent(calendarEvent);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCalenderEvent(int id)
        {
            try
            {
                var result = await _eventService.DeleteCalendarEvent(id);

                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet("getByTitle")]
        public async Task<ActionResult<IEnumerable<CalendarEvent>>> GetCalenderEventsByTitle(string title)
        {
            var events = await _eventService.FindCalendarEventByTitle(title);

            return Ok(events);
        }

        [HttpGet("getByDateRange")]
        public async Task<ActionResult<IEnumerable<CalendarEvent>>> GetCalenderEventsByDateRange(DateTime start, DateTime end)
        {
            var events = await _eventService.GetEventsByDateRange(start, end);

            return Ok(events);
        }
    }
}