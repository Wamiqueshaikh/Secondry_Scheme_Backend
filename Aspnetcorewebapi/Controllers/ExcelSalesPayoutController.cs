using Aspnetcorewebapi.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExcelSalesPayoutController : Controller
    {
        private readonly Ado_dbContext _context;
        public ExcelSalesPayoutController(Ado_dbContext context)
        {
            _context = context;
        }

        [HttpGet("SalesPayout_Xl_Download/{schSummaryId}")]
        public async Task<ActionResult> SalesPayout_Xl_Download(string schSummaryId)
        {
            try
            {


                var fileName = "SalesPayout.xlsx";  // Name of the Excel file

                var folderPath = @"D:\Secondary_Scheme_Excel_Data";  // Directory to store Excel files

                var filePath = Path.Combine(folderPath, fileName);


                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }


                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("SalesPayout");
                    var data = _context.SalesPayoutForApprovals.Where(x => x.SchSummaryId == schSummaryId)
                   .Select(x => new
                   {
                       x.SchSummaryId,
                       x.SchemeId,
                       x.SchemeName,
                       x.BA_Name,
                       x.BA_GSTIN,
                       x.Distributor_name,
                       x.Distributor_Code_SAP,
                       x.Slab_Achieved,
                       x.Target_Achieved,
                       x.Amount_For_Payout
                   })
                   .ToList();// Ensure this fetches all necessary data

                    // Define the header row with the specified columns
                    string[] headers = new string[] {
            "SchSummaryId", "SchemeId", "SchemeName","BA_Name", "BA_GSTIN", "Distributor_name", "Distributor_Code_SAP" ,"Slab_Achieved" ,"Target_Achieved","Amount_For_Payout"

        };

                    // Set the headers
                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cell(1, i + 1).Value = headers[i];
                    }

                    // Data rows
                    for (int i = 0; i < data.Count; i++)
                    {
                        var item = data[i];
                        worksheet.Cell(i + 2, 1).Value = item.SchSummaryId;
                        worksheet.Cell(i + 2, 2).Value = item.SchemeId;
                        worksheet.Cell(i + 2, 3).Value = item.SchemeName;
                        worksheet.Cell(i + 2, 4).Value = item.BA_Name;
                        worksheet.Cell(i + 2, 5).Value = item.BA_GSTIN;
                        worksheet.Cell(i + 2, 6).Value = item.Distributor_name;
                        worksheet.Cell(i + 2, 7).Value = item.Distributor_Code_SAP;
                        worksheet.Cell(i + 2, 8).Value = item.Slab_Achieved;
                        worksheet.Cell(i + 2, 9).Value = item.Target_Achieved;
                        worksheet.Cell(i + 2, 10).Value = item.Amount_For_Payout;

                    }

                    workbook.SaveAs(filePath);
                    var content = System.IO.File.ReadAllBytes(filePath);
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

                }

            }

            catch (Exception ex)
            {
                // Return a 500 Internal Server Error response with the exception message
                return StatusCode(500, new { message = "An error occurred while retrieving data", details = ex.Message });
            }
        }

    }
}
