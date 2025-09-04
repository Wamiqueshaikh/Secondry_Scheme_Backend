using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetPayoutDetalsCustomerWiseController : ControllerBase
    {

        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public GetPayoutDetalsCustomerWiseController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpPost]
        public async Task<List<SalesPayout>> GetPayoutDetalsCustomerWise(cfilter objFilter)
        {
            SQLHelper sh = new SQLHelper(Configuration);
            SqlCommand cmd = new SqlCommand();
            List<SalesPayout> objList = new List<SalesPayout>();
            SalesPayout objData = new SalesPayout();
            try
            {
                SqlParameter[] parms = new SqlParameter[9];
                parms[0] = new SqlParameter("@BA_Code", SqlDbType.VarChar);
                parms[0].Value = objFilter.BA_Code;
                parms[1] = new SqlParameter("@Region", SqlDbType.VarChar);
                parms[1].Value = objFilter.Region;
                parms[2] = new SqlParameter("@Branch", SqlDbType.VarChar);
                parms[2].Value = objFilter.Branch;
                parms[3] = new SqlParameter("@Category", SqlDbType.VarChar);
                parms[3].Value = objFilter.Category;
                parms[4] = new SqlParameter("@SubCategory", SqlDbType.VarChar);
                parms[4].Value = objFilter.SubCategory;
                parms[5] = new SqlParameter("@Finish", SqlDbType.VarChar);
                parms[5].Value = objFilter.Finish;
                parms[6] = new SqlParameter("@Material", SqlDbType.VarChar);
                parms[6].Value = objFilter.Material;
                parms[7] = new SqlParameter("@BA_GSTIN", SqlDbType.VarChar);
                parms[7].Value = objFilter.BA_GSTIN;
                parms[8] = new SqlParameter("@SchemeId", SqlDbType.VarChar);
                parms[8].Value = objFilter.SchemeId;
                foreach (SqlParameter p in parms)
                {
                    cmd.Parameters.Add(p);
                }



                
                cmd.CommandText = "GetCalculatedPayoutData_ByFilter";
                cmd.CommandType = CommandType.StoredProcedure;
                objList= await sh.GetCalculatedPayoutForFinanceCustomerWise(cmd);
               // msg = "Payout has been freez successfully.";
            }

            catch (Exception ex)
            {
               // clsBadRequest1 obj = new clsBadRequest1();
                objData.ErrorCode = "400";
                objData.ErrorMessage = "Error Occured.";
                SQLHelper shlp = new SQLHelper(Configuration);
                shlp.ErrorLog("", ex.Message, ex.StackTrace.ToString());
                objList.Add(objData); 
                BadRequest(objList);
            }
            return objList;
        }

    }
    public class clsBadRequest1
    {
        public string BErrorCode { get; set; }
        public string BErrorMessage { get; set; }
    }
    public class cfilter
    {

        public string BA_Code { get; set; }
        public string Region { get; set; }
        public string Branch { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Finish { get; set; }
        public string Material { get; set; }
        public string BA_GSTIN { get; set; }
        public string SchemeId { get; set; }
    }
}
