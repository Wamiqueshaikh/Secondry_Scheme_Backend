using Aspnetcorewebapi.Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aspnetcorewebapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryMappingController : Controller
    {

        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        //private readonly Ado_dbContext context;
        public IConfiguration? Configuration;
        private readonly Ado_dbContext _context;
        public CategoryMappingController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            _context = context;
            Configuration = configuration;

        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            //var categories = await _context.CategoryMappings.ToListAsync();
            var categories = from cm in _context.CategoryMappings
                         orderby cm.Category ascending, cm.SubCategory ascending
                         select cm;

            var categoryMappings = await categories.ToListAsync();
            return Ok(categoryMappings);
        }

        [HttpPut("SatausUpdate")]
        public async Task<IActionResult> UpdateStatus(CategoryMapping categoryMapping)
        {
            if (categoryMapping == null) // Assuming Id is the primary key
            {
                return BadRequest("Invalid Data.");
            }

            // Fetch the existing record from the database
            //var existingCategoryMapping = await _context.CategoryMappings.FindAsync(categoryMapping.SubCategory);
            var existingCategoryMapping = await _context.CategoryMappings.Where(c => c.SubCategory == categoryMapping.SubCategory).FirstOrDefaultAsync();
            if (existingCategoryMapping == null)
            {
                return NotFound("CategoryMapping not found.");
            }

            // Toggle the status
            if (existingCategoryMapping.CategoryStatus == null)
            {
                existingCategoryMapping.CategoryStatus = "1";
            }
            else if (existingCategoryMapping.CategoryStatus == "1")
            {
                existingCategoryMapping.CategoryStatus = "0";
            }
            else if (existingCategoryMapping.CategoryStatus == "0")
            {
                existingCategoryMapping.CategoryStatus = "1";
            }

            // Update the record in the database
            _context.CategoryMappings.Update(existingCategoryMapping);
            await _context.SaveChangesAsync();

            return Ok("Status Updated");
        }


        public partial class CategoryMapping
        {
            public string Category { get; set; } = null!;
            public string SubCategory { get; set; } = null!;
        }
    }
}

