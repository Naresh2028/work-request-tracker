using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Work_Request_Tracker.Application.Dtos.Client;
using Work_Request_Tracker.Application.Interfaces;

namespace Work_Request_Tracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _service;
        public ClientController(IClientService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ClientRequestDto request)
        {
            var created = await _service.CreateAsync(request);

            return Ok(created);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var clients = await _service.GetAllAsync();

            return Ok(clients);
        }
    }
}
