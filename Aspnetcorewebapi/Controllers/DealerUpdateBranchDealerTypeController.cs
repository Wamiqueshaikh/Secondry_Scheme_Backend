using Aspnetcorewebapi.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DealerUpdateBranchDealerTypeController : Controller
    {
        private readonly Ado_dbContext _context;


        public DealerUpdateBranchDealerTypeController(Ado_dbContext context)
        {
            _context = context;
        }

        [HttpPost("updateDealerByExcel")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Upload a file.");

            using (var stream = file.OpenReadStream())
            using (var workbook = new XLWorkbook(stream))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Skip header

                foreach (var row in rows)
                {
                    string bagstin = row.Cell(1).GetValue<string>();
                    string branchCode = row.Cell(2).GetValue<string>(); 
                    string dealerType = row.Cell(3).GetValue<string>();
                    string BA_Type = row.Cell(4).GetValue<string>();
                    var dealer = await _context.DealerLists.FirstOrDefaultAsync(d => d.BaGstin == bagstin);
                    if (dealer != null)
                    {
                        // Update Dealer_Type to "Non Key" if blank or null
                        if (string.IsNullOrWhiteSpace(dealerType))
                        {
                            dealer.DealerType = "Non Key";  // Set Dealer_Type to "Non Key" if it's blank or null
                        }
                        else
                        {
                            dealer.DealerType = dealerType;  // Otherwise, use the value from the Excel file
                        }
                        if (string.IsNullOrWhiteSpace(BA_Type))
                        {
                            dealer.BaType = "Retail";
                        }
                        else
                        {
                            dealer.BaType = BA_Type;  // Otherwise, use the value from the Excel file
                        }

                        // Update Branch_Code only if it's not blank or null
                        if (!string.IsNullOrWhiteSpace(branchCode))
                        {
                            dealer.BranchCode = branchCode;
                        }

                        _context.Update(dealer);
                    }
                }

                await _context.SaveChangesAsync();
            }

            return Ok("Data updated successfully.");
        }
    }
}
