using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZoneController : ControllerBase
    {
        public static IConfiguration Configuration;
        public ZoneController(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        [HttpGet]
        public async Task<ActionResult<List<ZoneMaster>>> GetZone()
        {
            SQLHelper sh = new SQLHelper(Configuration);
            try
            {
                List<ZoneMaster> objZoneList = new List<ZoneMaster>();
               
            }
            catch (Exception ex)
            {
               
            }
            return await sh.FillList();

        }
    }
}
