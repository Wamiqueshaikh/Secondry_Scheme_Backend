using Microsoft.AspNetCore.Mvc;
using Aspnetcorewebapi.Models;

namespace Aspnetcorewebapi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ParentChildController : Controller
    {
        private readonly DealerDbContext _context;

        public ParentChildController(DealerDbContext context)
        {
            _context = context;
        }

        
        [HttpPost]
        public async Task<IActionResult> AddParentChild([FromBody] ParentChilds parentChild)
        {
            // Validate the input model
            if (parentChild == null)
            {
                return BadRequest(new { Message = "ParentChild data is required" });
            }

            try
            {
                // Add the entity to the database
                _context.ParentChilds.Add(parentChild);

                // Save changes
                await _context.SaveChangesAsync();

                // Return success response
                return CreatedAtAction(nameof(AddParentChild), new { id = parentChild.GSTNo }, parentChild);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { Message = "An error occurred while adding data.", Error = ex.Message });
            }
        }
    }
}

