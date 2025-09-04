using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityMaster : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;

        public ActivityMaster(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }
        [HttpGet("GetActivityMaster")]
        public async Task<ActionResult> GetAllDataActivity()
        {
            try
            {
                
                // Fetch the list of PayoutHeaders asynchronously
                var AllActivityData = await context.Activitymasters.ToListAsync();
                // Check if the list is empty
                if (AllActivityData == null || AllActivityData.Count == 0)
                {
                    
                    return NotFound("Activity Data not found.");
                }
                return Ok(AllActivityData);
            }
            catch (Exception ex)
            {
                // Return a bad request in case of any exception
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("ActivityExcel")]
        // code by rohit
        public async Task<ActionResult> ActivityExcelData()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            var ActivityExcel = await context.Activitymasters.ToListAsync();

            // Check if the list is empty
            if (ActivityExcel == null || ActivityExcel.Count == 0)
            {
                // Return a NotFound status if the data doesn't exist
                return NotFound("Data not found.");
            }

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet to the package
                var worksheet = package.Workbook.Worksheets.Add("Activitymaster");

                // Add headers to the worksheet (assuming ParentChildMappingList has these properties)
                worksheet.Cells[1, 1].Value = "activityid";
                worksheet.Cells[1, 2].Value = "activitydescription";

                for (int i = 0; i < ActivityExcel.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = ActivityExcel[i].Activityid;
                    worksheet.Cells[i + 2, 2].Value = ActivityExcel[i].Activitydescription;
            
                }

                // Set the content type for Excel file download
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Activitymaster.xlsx");
            }
        }
    }
}
