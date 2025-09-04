using System.Security.Cryptography.X509Certificates;
using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchemeGroupFilter : ControllerBase
    {
        private readonly Ado_dbContext context;



        public SchemeGroupFilter(Ado_dbContext context)
        {
            this.context = context;
        }
        public string Type { get; set; }
        [HttpGet]
        //public async Task<ActionResult> SchemeGroupFilters(string Type, string value)
        //{
        //    try
        //    {
        //        // Declare the result variable before the if block
        //        var result = new List<TSalesSchemeWiseConsilidateDatum>();

        //        if (Type != null)
        //        {

        //            // Use await with ToListAsync() to fetch data asynchronously
        //            result = await context.TSalesSchemeWiseConsilidateData
        //                .Where(x => Type == value)
        //                .ToListAsync();
        //        }

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Return a 500 Internal Server Error response with the exception message
        //        return StatusCode(500, new { message = "An error occurred while retrieving data", details = ex.Message });
        //    }
        //}
        public async Task<ActionResult> SchemeGroupFilters(string Type, string value)
        {
            try
            {
                var result = new List<TSalesSchemeWiseConsilidateDatum>();

                if (!string.IsNullOrEmpty(Type) && !string.IsNullOrEmpty(value))
                {
                    var query = context.TSalesSchemeWiseConsilidateData.AsQueryable();

                    switch (Type) // Check the Type parameter for dynamic filtering
                    {
                        case "BranchCode":
                            query = query.Where(x => x.BranchCode == value); // Example field name BranchCode
                            break;
                        case "Category":
                            query = query.Where(x => x.Category == value); // Another field example (Category)
                            break;

                        case "Region":
                            query = query.Where(x => x.Region == value); // Another field example (Region)
                            break;

                        case "SubCategory":
                            query = query.Where(x => x.SubCategory == value); // Another field example (SubCategory)
                            break;
                        default:
                            return BadRequest(new { message = "Invalid Type parameter" });
                    }

                    result = await query.ToListAsync();
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving data", details = ex.Message });
            }
        }

    }
}
