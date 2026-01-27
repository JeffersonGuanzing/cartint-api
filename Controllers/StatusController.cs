using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using cartint_api.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Immutable;
using System.Net;

namespace cartint_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusController : ControllerBase
    {
        private readonly CarTintContext _context;

        public StatusController(CarTintContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<status>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(Exception), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetBlobSasUri()
        {
            try
            {
                List<status> statusList = new List<status> { };

                statusList = await _context.status.ToListAsync();
                
                return Ok(statusList);

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
