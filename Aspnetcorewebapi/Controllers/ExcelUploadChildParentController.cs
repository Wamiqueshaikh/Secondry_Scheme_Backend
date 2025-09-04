
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Aspnetcorewebapi.Models;
using ClosedXML.Excel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExcelUploadChildParentController : Controller
    {
        private readonly Ado_dbContext _context;

        public ExcelUploadChildParentController(Ado_dbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);

                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null)
                        return BadRequest("No worksheet found.");

                    var mappings = new List<TParentChildMapping>();

                    foreach (var row in worksheet.RowsUsed().Skip(1)) // Skipping header row
                    {
                        //_context.ChangeTracker.Clear();

                        var parentChild = new TParentChildMapping
                        {
                            DealerName = row.Cell(2).Value.ToString(),
                            GSTNo = row.Cell(3).Value.ToString(),
                            Type = row.Cell(4).Value.ToString(),
                            ParentId = row.Cell(5).Value.ToString()
                        };

                        mappings.Add(parentChild);
                       // _context.TParentChildMappings.Add(parentChild);

                       // await _context.SaveChangesAsync();

                    }
                    //await _context.SaveChangesAsync();
                    _context.TParentChildMappings.AddRange(mappings);
                    await _context.SaveChangesAsync();
                }
            }

            return Ok("Data imported successfully.");
        }
    }
}
