using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatrixMasterController : ControllerBase
    {
        private readonly Ado_dbContext context;

        public MatrixMasterController(Ado_dbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<MatrixMaster>>> GetMatrixMaster()
        {
            var data = await context.MatrixMasters.ToListAsync();
            return Ok(data);
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<MatrixMaster>> GetMatrixMasterById(int Id)
        {
            var matrixMasters = await context.MatrixMasters.FindAsync(Id);
            if (matrixMasters == null)
            {
                return NotFound();
            }
            return matrixMasters;
        }

        [HttpPost]
        public async Task<ActionResult<MatrixMaster>> CreateMatrixMaster(MatrixMaster matrixMaster)
        {
            await context.MatrixMasters.AddAsync(matrixMaster);
            await context.SaveChangesAsync();
            return Ok(matrixMaster);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MatrixMaster>> UpdateMatrixMaster(int id, MatrixMaster matrixMaster)
        {
            if (id != matrixMaster.Id)
            {
                return BadRequest();
            }
            context.Entry(matrixMaster).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok(matrixMaster);
        }
    }
}
