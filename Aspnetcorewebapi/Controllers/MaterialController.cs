using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialController : ControllerBase
    {
        public static IConfiguration Configuration;
        public MaterialController(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        [HttpGet]
        public async Task<ActionResult<List<MaterialMaster>>> GetMaterial()
        {
            SQLHelper sh = new SQLHelper(Configuration);
            List<MaterialMaster> objMaterialList = new List<MaterialMaster>();
            try
            {
                objMaterialList = await sh.FillMaterialList();

            }
            catch (Exception ex)
            {

            }
            return objMaterialList;

        }
    }
}
