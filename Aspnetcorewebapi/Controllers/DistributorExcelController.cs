using Aspnetcorewebapi.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace Aspnetcorewebapi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    //[Route("[controller]")]
    public class DistributorExcelController : Controller
    {
        private readonly Ado_dbContext _context;
     //   private readonly IHostEnvironment _hostEnvironment;

        public DistributorExcelController(Ado_dbContext context )
        {
            _context = context;
           
        }
        [HttpGet("download")]
        public async Task<IActionResult> DownloadDistributors()
        {


            var fileName = "DistributorExcel.xlsx";  // Name of the Excel file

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

            if (_context.DistributorExcels == null)
            {
                return NotFound("Distributor data is not available.");
            }


            var distributors = await _context.DistributorLists.ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Distributors");
                

                // Assuming first row is for headers
                worksheet.Cell(1, 1).Value = "Customer";
                worksheet.Cell(1, 2).Value = "CustomerName";
                worksheet.Cell(1, 3).Value = "SalesOffice";
                worksheet.Cell(1, 4).Value = "Status";
                
            
                int currentRow = 2;
                foreach (var dist in distributors)
                {
                    worksheet.Cell(currentRow, 1).Value = dist.Customer;
                    worksheet.Cell(currentRow, 2).Value = dist.Name1;
                    //worksheet.Cell(currentRow, 4).Value = dist.Status;
                    worksheet.Cell(currentRow, 3).Value = dist.SalesOffice;
                    worksheet.Cell(currentRow, 4).Value = dist.Status.HasValue ? (dist.Status.Value ? "1" : "0") : "NULL";
                    currentRow++;


                   
                }
               
                workbook.SaveAs(filePath);
                var content = System.IO.File.ReadAllBytes(filePath);
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }


    }
}
