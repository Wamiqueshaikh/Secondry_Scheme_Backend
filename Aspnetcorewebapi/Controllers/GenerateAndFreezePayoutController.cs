using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenerateAndFreezePayoutController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public GenerateAndFreezePayoutController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }

        [HttpPost]
        public async Task<ActionResult<string>> GenerateFreezePayout(string PayOutCalculationId)
        {
            string msg = string.Empty;
            SQLHelper sh = new SQLHelper(Configuration);


            try
            {
                string[] strPayOut = PayOutCalculationId.Split(',');
                string sPayoutId = string.Empty;
                for (int i = 0; i < strPayOut.Length; i++)
                {
                    SqlParameter parm = new SqlParameter();
                    parm.ParameterName = "@PayOutCalculationId";
                    parm.SqlDbType = SqlDbType.VarChar;
                    parm.Size = 100;
                    parm.Value =strPayOut[i].Trim().Replace("'","") ;
                    SqlCommand cmd = new SqlCommand();
                    cmd.Parameters.Add(parm);
                    cmd.CommandText = "usp_GenerateFreezePayout";
                    cmd.CommandType = CommandType.StoredProcedure;
                    msg = await sh.ExecuteFreezNonQuery(cmd);
                    sPayoutId = sPayoutId + strPayOut[i].Trim().Replace("'", "")+",";
                }
                msg= sPayoutId + " Payout has been freez successfully.";
            }

            catch (Exception ex)
            {
                clsBadRequest obj = new clsBadRequest();
                obj.ErrorCode = "400";
                obj.ErrorMessage = "Error Occured.";
                SQLHelper shlp = new SQLHelper(Configuration);
                shlp.ErrorLog("", ex.Message, ex.StackTrace.ToString());
                return BadRequest(obj);
            }
            return msg;
        }

    }
    public class clsBadRequest
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
