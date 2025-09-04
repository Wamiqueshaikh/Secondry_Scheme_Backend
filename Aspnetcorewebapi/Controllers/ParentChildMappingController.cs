using Aspnetcorewebapi.Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParentChildMappingController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        private readonly Ado_dbContext context;
        public ParentChildMappingController(Ado_dbContext context, Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
            this.context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<ParentChildMappingList>>> GetParentChildMappingList(int chunkNumber = 1, int chunkSize = 300)
        {


            SQLHelper sh = new SQLHelper(Configuration);
            List<ParentChildMappingList> objList = new List<ParentChildMappingList>();
            ParentChildMappingList objData = new ParentChildMappingList();
            try
            {
                objList = await sh.GetParentChildMapping(chunkNumber, chunkSize);
            }

            catch (Exception ex)
            {
                //objData.ErrorCode = "400";
                //objData.ErrorMessage = "Error Occured.";
                objList.Add(objData);
                return BadRequest(objList);
            }
            return objList;
        }


        //[HttpGet("XL-Download")]
        //public async Task<ActionResult<List<ParentChildMappingList>>> GetDataAndXlDownload()
        //{
        //    // Fetch the list asynchronously
        //    var CnData = await context.RequestedCns.ToListAsync();

        //    // Check if the list is empty
        //    if (CnData == null || CnData.Count == 0)
        //    {
        //        // Return a NotFound status if the data doesn't exist
        //        return NotFound("RequestedCns Data not found.");
        //    }
        //    // Return an Ok response with the data
        //    return Ok(CnData);
        //}


  [HttpGet("XL-Download")]
    public async Task<ActionResult> GetDataAndXlDownload()
    {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            var ParentChildMappingData = await context.TParentChildMappings.ToListAsync();

        // Check if the list is empty
        if (ParentChildMappingData == null || ParentChildMappingData.Count == 0)
        {
            // Return a NotFound status if the data doesn't exist
            return NotFound("Data not found.");
        }

        // Create a new Excel package
        using (var package = new ExcelPackage())
        {
            // Add a worksheet to the package
            var worksheet = package.Workbook.Worksheets.Add("ParentChildMappings");

                // Add headers to the worksheet (assuming ParentChildMappingList has these properties)
                worksheet.Cells[1, 1].Value = "ParentChildId";
                worksheet.Cells[1, 2].Value = "DealerName";
                worksheet.Cells[1, 3].Value = "GSTNo";  // Fixed column index
                worksheet.Cells[1, 4].Value = "Type";   // Fixed column index
                worksheet.Cells[1, 5].Value = "ParentId";
                // Add more columns as needed

                // Loop through the data and populate the worksheet
                for (int i = 0; i < ParentChildMappingData.Count; i++)
            {
                    worksheet.Cells[i + 2, 1].Value = ParentChildMappingData[i].ParentChildId;
                    worksheet.Cells[i + 2, 2].Value = ParentChildMappingData[i].DealerName;
                    worksheet.Cells[i + 2, 3].Value = ParentChildMappingData[i].GSTNo;
                    worksheet.Cells[i + 2, 4].Value = ParentChildMappingData[i].Type;
                    worksheet.Cells[i + 2, 5].Value = ParentChildMappingData[i].ParentId;
                }

            // Set the content type for Excel file download
            var fileContents = package.GetAsByteArray();

            // Return the file as a downloadable response
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ParentChildMappings.xlsx");
        }
    }

}
}