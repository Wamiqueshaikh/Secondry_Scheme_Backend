using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UpdateApproverLeveLInSchemeController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        private readonly Ado_dbContext context;
        public UpdateApproverLeveLInSchemeController(Ado_dbContext context, Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
            this.context = context;
        }
        [HttpPost]
        public async Task<ActionResult<string>>UpdateApproverLeveLInScheme(UpdateApprovalLevel obj)
        {

            string msg = string.Empty;
            SQLHelper sh = new SQLHelper(Configuration);
            try
            {
                SqlCommand cmd;
                SqlParameter[] parms = new SqlParameter[5];
                parms[0] = new SqlParameter("@MatrixId", SqlDbType.VarChar);
                parms[0].Value = obj.MatrixId;
                parms[1] = new SqlParameter("@Status", SqlDbType.VarChar);
                parms[1].Value = obj.ApprovalStatus;
                parms[2] = new SqlParameter("@UserId", SqlDbType.VarChar);
                parms[2].Value = obj.UserId;
                parms[3] = new SqlParameter("@SchemeId", SqlDbType.VarChar);
                parms[3].Value = obj.SchemeId;
                parms[4] = new SqlParameter("@Level", SqlDbType.VarChar);
                parms[4].Value = obj.Level;

                cmd = new SqlCommand();
                foreach (SqlParameter p in parms)
                {
                    cmd.Parameters.Add(p);
                }
                cmd.CommandText = "usp_UpdateSchemeApproverLevel";
                cmd.CommandType = CommandType.StoredProcedure;

                int iResult = await sh.UpdateApproverLevel(cmd);
                if(iResult==1)
                {
                    msg = "Scheme level has been updated successfully."; 
                }
                else if (iResult == 11)
                {
                    msg = "This user does not have the authority to approve the scheme.";
                }
                else if (iResult == 2)
                {
                    msg = "Scheme has been rejected successfully.";
                }
                else
                {
                    msg = "This user does not have the authority to reject the scheme";
                }
            }

            catch (Exception ex)
            {
                List<clsBadRequestApproval> objList = new List<clsBadRequestApproval>();
                clsBadRequestApproval objData = new clsBadRequestApproval();
                objData.ErrorCode = "400";
                objData.ErrorMessage = "Error Occured.";
                objList.Add(objData);
                return BadRequest(objList);
            }
            return msg;
        }
    }
    public class clsBadRequestApproval
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}