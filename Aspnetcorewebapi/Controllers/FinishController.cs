
using Aspnetcorewebapi.Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinishController : ControllerBase
    {
        public static IConfiguration Configuration;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        
        public FinishController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;
        }
        [HttpGet]
        public async Task<ActionResult<List<Finishmaster>>> GetFinish()
        {
            SQLHelper sh = new SQLHelper(Configuration);
            List<Finishmaster> objFinistList = new List<Finishmaster>();
            try
            {

                objFinistList = await sh.FillFinishList();
            }
            catch (Exception ex)
            {

            }
            return objFinistList;

        }

        [HttpGet("GetFinishMaster")]
        public async Task<ActionResult> GetFinishMasterData([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 200)
        {
            try
            {
                if (chunkNumber <= 0 || chunkSize <= 0)
                {
                    return BadRequest("Chunk number and chunk size must be greater than zero.");
                }

                int skip = (chunkNumber - 1) * chunkSize;
                var AllGetFinishMasterData = await context.Finishmasters
                                      .Skip(skip) 
                                      .Take(chunkSize)
                                       .ToListAsync();
                var totalCount = await context.Finishmasters.CountAsync();
                var FinishMasterData = new { AllGetFinishMasterData, totalCount };
                // Return an Ok response with the list of data
                return Ok(FinishMasterData);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }
    }
}

