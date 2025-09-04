using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Get_SAP_API_ResponseController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public Get_SAP_API_ResponseController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpGet]
        public async Task<List<SAPAPIResponseWithDetails>> Get_SAP_API_Response()
        {
            // string data = "";
            SQLHelper sh = new SQLHelper(Configuration);
            List<SAPAPIResponseWithDetails> objList = new List<SAPAPIResponseWithDetails>();
            SAPAPIResponseWithDetails objData = new SAPAPIResponseWithDetails();

            try
            {
                objList = await sh.GetSAPAPIResponseWithDetails();
                //  data = JsonConvert.SerializeObject(objList).ToString();

            }
            catch (Exception ex)
            {
                objData.ErrorCode = "400";
                objData.ErrorMessage = "Error Occured.";
                objList.Add(objData);
                BadRequest(objData);
                sh.ErrorLog("", ex.Message.ToString(), ex.StackTrace.ToString());

            }
            return objList;
        }
    }
}
