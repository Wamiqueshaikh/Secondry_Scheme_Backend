using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivateDeActivateDistributorController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public ActivateDeActivateDistributorController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpPost]
        public async Task<ActionResult<string>> ActivateDeActivateDistributor(string DistributorName)
        {
            string msg = string.Empty;
            SQLHelper sh = new SQLHelper(Configuration);


            try
            {
                
                    SqlParameter parm = new SqlParameter();
                    parm.ParameterName = "@Name";
                    parm.SqlDbType = SqlDbType.VarChar;
                    parm.Size = 100;
                    parm.Value = DistributorName;
                    SqlCommand cmd = new SqlCommand();
                    cmd.Parameters.Add(parm);
                    cmd.CommandText = "uspActivateDeActivateDistributor";
                    cmd.CommandType = CommandType.StoredProcedure;
                    int i = await sh.ExecuteDistributorNonQuery(cmd);
                     if(i==0)
                         msg = "No record found.";
                     else
                        msg ="Distributor status has been updated successfully.";
            }

            catch (Exception ex)
            {
                clsBadRequest11 obj = new clsBadRequest11();
                obj.ErrorCode = "400";
                obj.ErrorMessage = "Error Occured.";
                SQLHelper shlp = new SQLHelper(Configuration);
                shlp.ErrorLog("", ex.Message, ex.StackTrace.ToString());
                return BadRequest(obj);
            }
            return msg;
        }

    }
    public class clsBadRequest11
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
