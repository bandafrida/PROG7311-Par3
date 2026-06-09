using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechMove.GLMS.API.Data;
using TechMove.GLMS.API.Models;

namespace TechMove.GLMS.API.Controllers
{
    [ApiController]
    [Route("api/servicerequests")]
    public class ServiceRequestsApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ServiceRequestsApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetServiceRequests()
        {
            return Ok(await _context.ServiceRequests.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetServiceRequest(int id)
        {
            var request = await _context.ServiceRequests.FindAsync(id);

            if (request == null)
                return NotFound();

            return Ok(request);
        }

        [HttpPost]
        public async Task<IActionResult> CreateServiceRequest(ServiceRequest request)
        {
            var contract = await _context.Contracts.FindAsync(request.ContractId);

            if (contract == null || contract.Status == "Expired" || contract.Status == "On Hold")
            {
                return BadRequest("Cannot create a service request for an expired or on-hold contract.");
            }

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(request);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateServiceRequest(int id, ServiceRequest request)
        {
            if (id != request.ServiceRequestId)
                return BadRequest();

            var contract = await _context.Contracts.FindAsync(request.ContractId);

            if (contract == null || contract.Status == "Expired" || contract.Status == "On Hold")
            {
                return BadRequest("Cannot update a service request for an expired or on-hold contract.");
            }

            _context.ServiceRequests.Update(request);
            await _context.SaveChangesAsync();

            return Ok(request);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteServiceRequest(int id)
        {
            var request = await _context.ServiceRequests.FindAsync(id);

            if (request == null)
                return NotFound();

            _context.ServiceRequests.Remove(request);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}