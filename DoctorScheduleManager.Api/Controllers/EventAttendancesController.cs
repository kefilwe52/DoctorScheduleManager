using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Service.BusinessContracts;
using Microsoft.AspNetCore.Mvc;

namespace DoctorScheduleManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventAttendancesController : ControllerBase
    {
        private readonly IEventAttendanceService _attendanceService;

        public EventAttendancesController(IEventAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAttendances()
        {
            var attendances = await _attendanceService.GetAllAttendances();

            return Ok(attendances);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAttendanceById(int id)
        {
            var attendance = await _attendanceService.GetAttendanceById(id);

            if (attendance == null)
                return NotFound();

            return Ok(attendance);
        }

        [HttpPost]
        public async Task<IActionResult> AddAttendance(EventAttendance eventAttendance)
        {
            try
            {
                var newEvent = await _attendanceService.AddAttendance(eventAttendance);

                return Ok(newEvent);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAttendance(int id, EventAttendance eventAttendance)
        {
            try
            {
                if (id != eventAttendance.Id)
                    return BadRequest();

                await _attendanceService.UpdateAttendance(eventAttendance);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendance(int id)
        {
            try
            {
                var result = await _attendanceService.DeleteAttendance(id);

                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet("getByAttendeeId")]
        public async Task<ActionResult<IEnumerable<EventAttendance>>> GetAttendancesByAttendeeId(int attendeeId)
        {
            var attendances = await _attendanceService.GetAttendanceById(attendeeId);

            return Ok(attendances);
        }
    }
}