using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchMastersController : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;
        public BranchMastersController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }

        [HttpGet("BranchMasterGetData")]
        public async Task<ActionResult<List<Branchmaster>>> BranchMasterData()
        {
            try
            {
                var BranchMasterData = await context.Branchmasters.ToListAsync();
                // Check if the list is empty
                if (BranchMasterData == null || BranchMasterData.Count == 0)
                {
                    return NotFound("Branch Master Data not found.");
                }

                // Return an Ok response with the data
                return Ok(BranchMasterData);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return StatusCode(500, $"Branch Master Data Not Found: {ex.Message}");
            }
        }

        [HttpGet("Branch-Master-XL-Download")]
        public async Task<ActionResult> BranchMasterXlDownload()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            var BranchXl = await context.Branchmasters.ToListAsync();

            // Check if the list is empty
            if (BranchXl == null || BranchXl.Count == 0)
            {
                // Return a NotFound status if the data doesn't exist
                return NotFound("Data not found.");
            }

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("BranchMaster-Excel");

                worksheet.Cells[1, 1].Value = "Id";
                worksheet.Cells[1, 2].Value = "BranchCode";
                worksheet.Cells[1, 3].Value = "BranchName";  // Fixed column index
                worksheet.Cells[1, 4].Value = "RegionId";   // Fixed column index
                worksheet.Cells[1, 5].Value = "RegionCode";
                worksheet.Cells[1, 6].Value = "RegionName";
                worksheet.Cells[1, 7].Value = "SalesOffice";
                worksheet.Cells[1, 8].Value = "Plant";
                // Add more columns as needed
                // Loop through the data and populate the worksheet
                for (int i = 0; i < BranchXl.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = BranchXl[i].Id;
                    worksheet.Cells[i + 2, 2].Value = BranchXl[i].BranchCode;
                    worksheet.Cells[i + 2, 3].Value = BranchXl[i].BranchName;
                    worksheet.Cells[i + 2, 4].Value = BranchXl[i].RegionId;
                    worksheet.Cells[i + 2, 5].Value = BranchXl[i].RegionCode;
                    worksheet.Cells[i + 2, 6].Value = BranchXl[i].BranchName;
                    worksheet.Cells[i + 2, 7].Value = BranchXl[i].SalesOffice;
                    worksheet.Cells[i + 2, 8].Value = BranchXl[i].Plant;
                }

                // Set the content type for Excel file download
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BranchMaster.xlsx");
            }
        }
    }
}
   
