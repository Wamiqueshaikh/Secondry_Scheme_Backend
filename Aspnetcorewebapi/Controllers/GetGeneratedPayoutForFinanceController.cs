using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetGeneratedPayoutForFinanceController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public GetGeneratedPayoutForFinanceController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpGet]
        public async Task<List<SalesPayout>> GetGeneratedPayoutForFinance()
        {
            // string data = "";
            SQLHelper sh = new SQLHelper(Configuration);
            List<SalesPayout> objList = new List<SalesPayout>();
            SalesPayout objData = new SalesPayout();

            try
            {
                objList = await sh.GetGeneratedPayoutForFinance();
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
