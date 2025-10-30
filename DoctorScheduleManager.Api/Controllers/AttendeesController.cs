using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Service.BusinessContracts;
using Microsoft.AspNetCore.Mvc;

namespace DoctorScheduleManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendeesController : ControllerBase
    {
        private readonly IAttendeeService _attendeeService;

        public AttendeesController(IAttendeeService attendeeService)
        {
            _attendeeService = attendeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAttendees()
        {
            var attendees = await _attendeeService.GetAllAttendees();

            return Ok(attendees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAttendeeById(int id)
        {
            var attendee = await _attendeeService.GetAttendeeByIdc(id);

            if (attendee == null)
                return NotFound();

            return Ok(attendee);
        }

        [HttpPost]
        public async Task<IActionResult> AddAttendee(Attendee attendee)
        {
            try
            {
                var newAttendee = await _attendeeService.AddAttendee(attendee);

                return Ok(newAttendee);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAttendee(int id, Attendee attendee)
        {
            try
            {
                if (id != attendee.Id)
                    return BadRequest();

                await _attendeeService.UpdateAttendee(attendee);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendee(int id)
        {
            try
            {
                var result = await _attendeeService.DeleteAttendee(id);

                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet("getByEmail")]
        public async Task<ActionResult<IEnumerable<Attendee>>> GetAttendeesByEmail(string email)
        {
            var attendees = await _attendeeService.FindAttendeesByEmail(email);

            return Ok(attendees);
        }
    }
}