using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        public static IConfiguration Configuration;
        public BranchController(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        [HttpGet]
        public async Task<ActionResult<List<Branchmaster>>> GetBranch()
        {
            SQLHelper sh = new SQLHelper(Configuration);
            try
            {
                List<Branchmaster> objBranchList = new List<Branchmaster>();

            }
            catch (Exception ex)
            {

            }
            return await sh.FillBranchList();

        }
    }
}
