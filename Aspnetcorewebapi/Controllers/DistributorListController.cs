using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistributorListController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        private readonly Ado_dbContext context;
        public DistributorListController(Ado_dbContext context,Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
            this.context = context;
        }
        [HttpGet]
        //public async Task<ActionResult<DistributorListResponse>> GetDistributorList(int chunkNumber = 1, int chunkSize = 300)

        //public async Task<ActionResult<List<DistributorList>>> GetDistributorList([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 300)
        //{



        //    SQLHelper sh = new SQLHelper(Configuration);
        //    List<DistributorList> objList = new List<DistributorList>();
        //    DistributorList objData = new DistributorList();
        //    try
        //    {
        //        objList = await sh.GetDistributor(chunkNumber, chunkSize);
        //        //var (distributors, _) = await sh.GetDistributor(chunkNumber, chunkSize);
        //        //objList = distributors;
        //        //var (objList, totalCount) = await new SQLHelper(Configuration).GetDistributor(chunkNumber, chunkSize);
        //        //return Ok(new DistributorListResponse { Distributors = objList, TotalCount = objList.Count });
        //    }

        //    catch (Exception ex)
        //    {
        //    //    objData.ErrorCode = "400";
        //    //    objData.ErrorMessage = "Error Occured.";
        //        objList.Add(objData);
        //        return BadRequest(objList);
        //        //return BadRequest("Error Occurred.");
        //    }
        //    var totalCount = context.DistributorLists.Count();
        //    var objLists = new {totalCount, objList };
        //    return Ok(objLists);
        //}

        public async Task<ActionResult> GetDistributorList([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 300, [FromQuery] string? Customer = null)
        {
            try
            {
                if (chunkNumber <= 0 || chunkSize <= 0)
                {
                    return BadRequest("Chunk number and chunk size must be greater than zero.");
                }

                int skip = (chunkNumber - 1) * chunkSize;
                List<DistributorList> AllDistributerlistData;

                if (!string.IsNullOrEmpty(Customer))
                {
                    AllDistributerlistData = await context.DistributorLists
                        .Where(d => d.Customer.Contains(Customer)) // LIKE '%Customer%'
                        .ToListAsync();
                }
                else
                {
                    AllDistributerlistData = await context.DistributorLists
                        .Skip(skip)
                        .Take(chunkSize)
                        .ToListAsync();
                }

                int totalCount = await context.DistributorLists.CountAsync();

                var result = new { AllDistributerlistData, totalCount };
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

    }
}
