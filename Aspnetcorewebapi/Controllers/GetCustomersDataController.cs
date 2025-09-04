using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetCustomersDataController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public GetCustomersDataController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpGet]
        [RequestSizeLimit(40000000)]
        // public async Task<List<CustomerDetails>> GetCustomerDetails()
        public async Task<List<CustomerDetails>> GetCustomerDetails()
        {
            // string data = "";
            SQLHelper sh = new SQLHelper(Configuration);
            List<CustomerDetails> objList = new List<CustomerDetails>();
            CustomerDetails objData = new CustomerDetails();

            try
            {
                objList = await sh.FillCustomerList();
              //  data = JsonConvert.SerializeObject(objList).ToString();
               
            }
            catch (Exception ex)
            {
                objData.ErrorCode  = "400";
                objData.ErrorMessage = "Error Occured.";
                objList.Add(objData);
                sh.ErrorLog("", ex.Message.ToString(), ex.StackTrace.ToString());
                
            }
            return objList;
        }
    }
}

