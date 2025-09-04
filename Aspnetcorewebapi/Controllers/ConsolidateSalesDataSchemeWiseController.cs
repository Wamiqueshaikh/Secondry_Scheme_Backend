using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsolidateSalesDataSchemeWiseController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public ConsolidateSalesDataSchemeWiseController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpGet]
        public async Task<ActionResult<List<ConsolidateSalesDataSchemeWise>>> GetConsolidateSalesDataSchemeWise(int pageNumber)
        {
            SQLHelper sh = new SQLHelper(Configuration);// object
            List<ConsolidateSalesDataSchemeWise> objList = new List<ConsolidateSalesDataSchemeWise>();
            ConsolidateSalesDataSchemeWise objData = new ConsolidateSalesDataSchemeWise();

            try
            {
                objList = await sh.GetConsolidateSalesDataSchemeWise(pageNumber);
            }

            catch (Exception ex)
            {
                objData.ErrorCode = "400";
                objData.ErrorMessage = "Error Occured.";
                objList.Add(objData);
                return BadRequest(objList);
            }
            return objList;
        }
    }
}

