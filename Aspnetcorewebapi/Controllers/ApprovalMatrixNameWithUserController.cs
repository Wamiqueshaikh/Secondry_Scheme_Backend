using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalMatrixNameWithUserController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        private readonly Ado_dbContext context;
        public ApprovalMatrixNameWithUserController(Ado_dbContext context, Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
            this.context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<ApprovalMatrixNameWithUserList>>> GetApprovalMatrixNameWithUserList()
        {


            SQLHelper sh = new SQLHelper(Configuration);
            List<ApprovalMatrixNameWithUserList> objList = new List<ApprovalMatrixNameWithUserList>();
            ApprovalMatrixNameWithUserList objData = new ApprovalMatrixNameWithUserList();
            try
            {
                objList = await sh.GetApprovalMatrixNameWithUser();
            }

            catch (Exception ex)
            {
                //objData.ErrorCode = "400";
                //objData.ErrorMessage = "Error Occured.";
                objList.Add(objData);
                return BadRequest(objList);
            }
            return objList;
        }
    }
}