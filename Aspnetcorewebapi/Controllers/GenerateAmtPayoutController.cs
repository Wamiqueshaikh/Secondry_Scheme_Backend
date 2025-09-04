using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenerateAmtPayoutController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public GenerateAmtPayoutController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpGet]
        public async Task<ActionResult<List<SalesPayout>>> GetGenerateAmounttPayout(string SchSummaryId,int pageNumber)
        {
            SQLHelper sh = new SQLHelper(Configuration);

            var data = await sh.GetSalesAmountPayout(SchSummaryId, pageNumber);
            return Ok(data);
            //List<SalesPayout> objList = new List<SalesPayout>();
            //SalesPayout objData = new SalesPayout();

            //try
            //{
            //    objList = await sh.GetSalesAmountPayout(SchSummaryId);
            //}

            //catch (Exception ex)
            //{
            //    objData.ErrorCode = "400";
            //    objData.ErrorMessage = "Error Occured.";
            //    objList.Add(objData);
            //    SQLHelper shlp = new SQLHelper(Configuration);
            //    shlp.ErrorLog("", ex.Message, ex.StackTrace.ToString());
            //    return BadRequest(objList);
            //}
            //return objList;
        }
    }
}