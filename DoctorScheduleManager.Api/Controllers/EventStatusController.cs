using DoctorScheduleManager.Entities.Entities;
using DoctorScheduleManager.Service.BusinessContracts;
using Microsoft.AspNetCore.Mvc;

namespace DoctorScheduleManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventStatusController : ControllerBase
    {
        private readonly IEventStatusService _eventStatusService;

        public EventStatusController(IEventStatusService eventStatusService)
        {
            _eventStatusService = eventStatusService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEventStatuses()
        {
            var statuses = await _eventStatusService.GetAllEventStatuses();

            return Ok(statuses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventStatusById(int id)
        {
            var status = await _eventStatusService.GetEventStatusById(id);

            if (status == null)
                return NotFound();

            return Ok(status);
        }

        [HttpPost]
        public async Task<IActionResult> AddEventStatus(EventStatus eventStatus)
        {
            try
            {
                var status = await _eventStatusService.AddEventStatus(eventStatus);

                return Ok(status);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEventStatus(int id, EventStatus eventStatus)
        {
            try
            {
                if (id != eventStatus.Id)
                    return BadRequest();

                await _eventStatusService.UpdateEventStatus(eventStatus);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEventStatus(int id)
        {
            try
            {
                var result = await _eventStatusService.DeleteEventStatus(id);

                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet("getEvenStausByName")]
        public async Task<ActionResult<IEnumerable<EventStatus>>> GetEvenStausByName(string name)
        {
            var statuses = await _eventStatusService.FindEventStatusesByName(name);

            return Ok(statuses);
        }
    }
}