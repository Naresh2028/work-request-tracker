using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Work_Request_Tracker.Application.Dtos.Note;
using Work_Request_Tracker.Application.Dtos.WorkRequest;
using Work_Request_Tracker.Application.Interfaces;
using Work_Request_Tracker.Domain.Enums;

namespace Work_Request_Tracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkRequestController : ControllerBase
    {
        private readonly IWorkRequestService _service;
        public WorkRequestController(IWorkRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] WorkRequestQueryDto query)
        {
            var requests = await _service.GetAllAsync(query);

            return Ok(requests);
        }

        [HttpGet("{workRequestId:int}")]
        public async Task<IActionResult> GetByIdAsync(int workRequestId)
        {
            var request = await _service.GetByIdAsync(workRequestId);

            if (request == null) return NotFound();

            return Ok(request);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(WorkRequestRequestDto request)
        {
            var created = await _service.CreateAsync(request);

            return Ok(created);
        }

        [HttpPatch("{workRequestId:int}/Status")]
        public async Task<IActionResult> UpdateStatusAsync(int workRequestId, Status request)
        {
            var updated = await _service.UpdateStatusAsync(workRequestId, request);

            if (updated == false) return NotFound();

            return NoContent();
        }

        [HttpPost("{workRequestId:int}/Notes")]
        public async Task<IActionResult> AddNoteAsync(int workRequestId, NoteRequestDto request)
        {
            var added = await _service.AddNoteAsync(workRequestId, request);

            if (added == false) return NotFound();

            return NoContent();
        }
    }
}
