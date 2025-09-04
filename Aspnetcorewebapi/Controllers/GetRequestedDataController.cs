using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetRequestedDataController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public GetRequestedDataController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpGet]
        public async Task<ActionResult<List<RequestedData>>> GetRequestedDataToAPI()
        {
            SQLHelper sh = new SQLHelper(Configuration);
            List<RequestedData> objList = new List<RequestedData>();
            RequestedData objData = new RequestedData();

            try
            {
                objList = await sh.GetRequestedDataToAPI();
            }

            catch (Exception ex)
            {
                objData.ErrorCode = "400";
                objData.ErrorMessage = "Error Occured.";
                objList.Add(objData);
                SQLHelper shlp = new SQLHelper(Configuration);
                shlp.ErrorLog("", ex.Message, ex.StackTrace.ToString());
                return BadRequest(objList);
            }
            return objList;
        }
    }
}