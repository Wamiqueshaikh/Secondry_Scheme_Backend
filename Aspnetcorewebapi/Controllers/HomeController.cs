using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly Ado_dbContext context;

        public HomeController(Ado_dbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<TPointMaster>>> GetTpointmaster()
        {
            var data = await context.TPointMasters.ToListAsync();
           
            return Ok(data);
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<TPointMaster>> GetTpointmasterById(long Id)
        {
            var pointMasters = await context.TPointMasters.FindAsync(Id);
            if(pointMasters == null)
            {
                return NotFound();
            }
            return pointMasters;
        }

        [HttpPost]
        public async Task<ActionResult<TPointMaster>> CreateTPointMaster(TPointMaster pointMaster)
        {
            await context.TPointMasters.AddAsync(pointMaster);
            await context.SaveChangesAsync();
            return Ok(pointMaster);
        }

        //[HttpPut("{Id}")]
        //public async Task<ActionResult<TPointMaster>> UpdateTPointMaster(long Id, TPointMaster pointMaster)
        //{
        //    if (Id != pointMaster.Id)
        //    {
        //        return BadRequest();
        //    }
        //    context.Entry(pointMaster).State = EntityState.Modified;
        //    await context.SaveChangesAsync();
        //    return Ok(pointMaster);
        //}

        // PUT: api/TPointMaster/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(long id, [FromBody] TPointMaster updatedPointMaster)
        {
            // Check if the model state is valid
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return a 400 Bad Request with model validation errors
            }

            // Ensure the ID in the route matches the ID of the entity being updated
            if (id != updatedPointMaster.Id)
            {
                return BadRequest("Point Master ID mismatch.");
            }

            // Find the existing TPointMaster entity by ID
            var existingPointMaster = await context.TPointMasters.FindAsync(id);

            if (existingPointMaster == null)
            {
                return NotFound("Point Master not found."); // Return 404 Not Found if the entity does not exist
            }

            // Update the properties with the values from the updatedPointMaster
            existingPointMaster.StartDate = updatedPointMaster.StartDate;
            existingPointMaster.EndDate = updatedPointMaster.EndDate;
            existingPointMaster.ZoneId = updatedPointMaster.ZoneId;
            existingPointMaster.BranchId = updatedPointMaster.BranchId;
            existingPointMaster.BatypeId = updatedPointMaster.BatypeId;
            existingPointMaster.DistributorId = updatedPointMaster.DistributorId;
            existingPointMaster.DealerId = updatedPointMaster.DealerId;
            existingPointMaster.CategoryId = updatedPointMaster.CategoryId;
            existingPointMaster.SubCategoryId = updatedPointMaster.SubCategoryId;
            existingPointMaster.FinishId = updatedPointMaster.FinishId;
            existingPointMaster.MaterialId = updatedPointMaster.MaterialId;
            existingPointMaster.Rejected = updatedPointMaster.Rejected;
            existingPointMaster.CreatedBy = updatedPointMaster.CreatedBy;
            existingPointMaster.CreatedOn = updatedPointMaster.CreatedOn;
            existingPointMaster.ChangedBy = updatedPointMaster.ChangedBy;
            existingPointMaster.ChangedOn = updatedPointMaster.ChangedOn;
            existingPointMaster.RejectedOn = updatedPointMaster.RejectedOn;
            existingPointMaster.RejectedBy = updatedPointMaster.RejectedBy;
            existingPointMaster.Status = updatedPointMaster.Status;
            existingPointMaster.Points = updatedPointMaster.Points;
            existingPointMaster.Sequence = updatedPointMaster.Sequence;

            try
            {
                // Save changes to the database asynchronously
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!context.TPointMasters.Any(e => e.Id == id))
                {
                    return NotFound("Point Master not found."); // Check again if the entity was deleted by another user
                }
                else
                {
                    // Log the exception details (if logging is implemented) or rethrow for global handling
                    throw;
                }
            }

            return NoContent(); // Success, but no content to return
        }

    }
}
