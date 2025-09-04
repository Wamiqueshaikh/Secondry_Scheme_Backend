using System.Drawing;
using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Cn_Reports : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;

        public Cn_Reports(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }

        [HttpGet("Cn-Header-Reports")]
        public async Task<ActionResult<List<CnHeaderReport>>> GetCnReportData([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 200)
        {


            if (chunkNumber <= 0 || chunkSize <= 0)
            {
                return BadRequest("Chunk number and chunk size must be greater than zero.");
            }

            int skip = (chunkNumber - 1) * chunkSize;

            var CnReportData = await context.CnHeaderReports
                                .Skip(skip)  // Skip the records already retrieved (pagination)
                                 .Take(chunkSize)
                                 .ToListAsync();

            var totalCount = await context.CnHeaderReports.CountAsync();

            if (CnReportData == null || CnReportData.Count == 0)
            {
                return NotFound("CN Report Data Not Found");
            }


            if (!CnReportData.Any())
            {
                return NotFound($"No CnReport Data found for chunk number {chunkNumber}.");
            }
            var TotalCount = new { CnReportData, totalCount };
            return Ok(TotalCount);
        }

        [HttpGet("CN-Header-XL-Download")]
        public async Task<ActionResult> CNReportsXlDownLoad()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            var CnReportDataXl = await context.CnHeaderReports.ToListAsync();

            // Check if the list is empty
            if (CnReportDataXl == null || CnReportDataXl.Count == 0)
            {
                // Return a NotFound status if the data doesn't exist
                return NotFound("Data not found.");
            }

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet to the package
                var worksheet = package.Workbook.Worksheets.Add("Cn-Header-Reports");

                // Add headers to the worksheet (assuming ParentChildMappingList has these properties)
                worksheet.Cells[1, 1].Value = "CNrequestid";
                worksheet.Cells[1, 2].Value = "CNCreatedOn";
                worksheet.Cells[1, 3].Value = "CNCreatedby";  // Fixed column index
                worksheet.Cells[1, 4].Value = "DistributorCode";   // Fixed column index
                worksheet.Cells[1, 5].Value = "DistributorSalesoffice";
                worksheet.Cells[1, 6].Value = "BranchName";
                worksheet.Cells[1, 7].Value = "Region";
                worksheet.Cells[1, 8].Value = "DealerCode";
                worksheet.Cells[1, 9].Value = "DealerName";
                worksheet.Cells[1, 10].Value = "CreditMemo";
                worksheet.Cells[1, 11].Value = "Invoice";
                worksheet.Cells[1, 12].Value = "Payoutcreatedon";
                worksheet.Cells[1, 13].Value = "Payoutcreatedby";
                worksheet.Cells[1, 14].Value = "Schemeid";
                worksheet.Cells[1, 15].Value = "SchemeName";
                worksheet.Cells[1, 16].Value = "Payoutid";
                worksheet.Cells[1, 17].Value = "Error_type";
                worksheet.Cells[1, 18].Value = "ErrorMessage";
                worksheet.Cells[1, 19].Value = "CNAmount";


                // Add more columns as needed

                // Loop through the data and populate the worksheet
                for (int i = 0; i < CnReportDataXl.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = CnReportDataXl[i].CnRequestId;
                    worksheet.Cells[i + 2, 2].Value = CnReportDataXl[i].CnCreatedOn;
                    worksheet.Cells[i + 2, 3].Value = CnReportDataXl[i].CnCreatedBy;
                    worksheet.Cells[i + 2, 4].Value = CnReportDataXl[i].DistributorCode;
                    worksheet.Cells[i + 2, 5].Value = CnReportDataXl[i].DistributorSalesOffice;
                    worksheet.Cells[i + 2, 6].Value = CnReportDataXl[i].BranchName;
                    worksheet.Cells[i + 2, 7].Value = CnReportDataXl[i].Region;
                    worksheet.Cells[i + 2, 8].Value = CnReportDataXl[i].DealerCode;
                    worksheet.Cells[i + 2, 9].Value = CnReportDataXl[i].DealerName;
                    worksheet.Cells[i + 2, 10].Value = CnReportDataXl[i].CreditMemo;
                    worksheet.Cells[i + 2, 11].Value = CnReportDataXl[i].Invoice;
                    worksheet.Cells[i + 2, 12].Value = CnReportDataXl[i].PayoutCreatedOn;
                    worksheet.Cells[i + 2, 13].Value = CnReportDataXl[i].PayoutCreatedBy;
                    worksheet.Cells[i + 2, 14].Value = CnReportDataXl[i].SchemeId;
                    worksheet.Cells[i + 2, 15].Value = CnReportDataXl[i].SchemeName;
                    worksheet.Cells[i + 2, 16].Value = CnReportDataXl[i].PayoutId;
                    worksheet.Cells[i + 2, 17].Value = CnReportDataXl[i].ErrorType;
                    worksheet.Cells[i + 2, 18].Value = CnReportDataXl[i].ErrorMessage;
                    worksheet.Cells[i + 2, 19].Value = CnReportDataXl[i].CnAmount;
                }

                // Set the content type for Excel file download
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Cn-Header-Reports.xlsx");
            }
        }

        [HttpGet("Cn-Item-Reports")]
        public async Task<ActionResult<List<CnHeaderReport>>> GetCnItemReport([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 200)
        {


            if (chunkNumber <= 0 || chunkSize <= 0)
            {
                return BadRequest("Chunk number and chunk size must be greater than zero.");
            }

            int skip = (chunkNumber - 1) * chunkSize;

            var CnItemReportData = await context.CnItemReports
                                   .Skip(skip)  // Skip the records already retrieved (pagination)
                                 .Take(chunkSize)
                                 .ToListAsync();

            var totalCount = await context.CnItemReports.CountAsync();

            if (CnItemReportData == null || CnItemReportData.Count == 0)
            {
                return NotFound("CN Item Report Data Not Found");
            }

            if (!CnItemReportData.Any())
            {
                return NotFound($"No CnItemReport Data found for chunk number {chunkNumber}.");
            }

            var TotalCount = new { CnItemReportData, totalCount };
            return Ok(TotalCount);
        }
        [HttpGet("Cn-Request-Id-Download-Xl")]
        public async Task<ActionResult> ItemDataDownloadwithPrams(string CnrequestId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            var CnDownloaddata = await context.CnItemReports
            .Where(report => report.CnRequestId == CnrequestId)  // yourPayoutId is the value you want to filter by
             .ToListAsync();

            // Check if the list is empty
            if (CnDownloaddata == null || CnDownloaddata.Count == 0)
            {
                // Return a NotFound status if the data doesn't exist
                return NotFound("Data not found.");
            }

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet to the package
                var worksheet = package.Workbook.Worksheets.Add("Payout-Xl");

                // Add headers to the worksheet (assuming ParentChildMappingList has these properties)
                worksheet.Cells[1, 1].Value = "CNrequestid";
                worksheet.Cells[1, 2].Value = "CNCreatedOn";
                worksheet.Cells[1, 3].Value = "CNCreatedby";  // Fixed column index
                worksheet.Cells[1, 4].Value = "DistributorCode";   // Fixed column index
                worksheet.Cells[1, 5].Value = "DistributorName";
                worksheet.Cells[1, 6].Value = "DistributorSalesoffice";
                worksheet.Cells[1, 7].Value = "BranchName";
                worksheet.Cells[1, 8].Value = "Region";
                worksheet.Cells[1, 9].Value = "DealerCode";
                worksheet.Cells[1, 10].Value = "DealerName";
                worksheet.Cells[1, 11].Value = "CreditMemo";
                worksheet.Cells[1, 12].Value = "Invoice";
                worksheet.Cells[1, 13].Value = "Payoutcreatedon";
                worksheet.Cells[1, 14].Value = "Payoutcreatedby";
                worksheet.Cells[1, 15].Value = "Schemeid";
                worksheet.Cells[1, 16].Value = "SchemeName";
                worksheet.Cells[1, 17].Value = "Itemno";
                worksheet.Cells[1, 18].Value = "Itemgroup";
                worksheet.Cells[1, 19].Value = "MaterialCode";
                worksheet.Cells[1, 20].Value = "Plant";
                worksheet.Cells[1, 21].Value = "Qty";
                worksheet.Cells[1, 22].Value = "CNAmount";
                worksheet.Cells[1, 23].Value = "Payoutid";
                worksheet.Cells[1, 24].Value = "Error_type";
                worksheet.Cells[1, 25].Value = "ErrorMessage";
               

                for (int i = 0; i < CnDownloaddata.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = CnDownloaddata[i].CnRequestId;
                    worksheet.Cells[i + 2, 2].Value = CnDownloaddata[i].CnCreatedOn;
                    worksheet.Cells[i + 2, 3].Value = CnDownloaddata[i].CnCreatedBy;
                    worksheet.Cells[i + 2, 4].Value = CnDownloaddata[i].DistributorCode;
                    worksheet.Cells[i + 2, 5].Value = CnDownloaddata[i].DistributorName;
                    worksheet.Cells[i + 2, 6].Value = CnDownloaddata[i].DistributorSalesOffice;
                    worksheet.Cells[i + 2, 7].Value = CnDownloaddata[i].BranchName;
                    worksheet.Cells[i + 2, 8].Value = CnDownloaddata[i].Region;
                    worksheet.Cells[i + 2, 9].Value = CnDownloaddata[i].DealerCode;
                    worksheet.Cells[i + 2, 10].Value = CnDownloaddata[i].DealerName;
                    worksheet.Cells[i + 2, 11].Value = CnDownloaddata[i].CreditMemo;
                    worksheet.Cells[i + 2, 12].Value = CnDownloaddata[i].Invoice;
                    worksheet.Cells[i + 2, 13].Value = CnDownloaddata[i].PayoutCreatedOn;
                    worksheet.Cells[i + 2, 14].Value = CnDownloaddata[i].PayoutCreatedBy;
                    worksheet.Cells[i + 2, 15].Value = CnDownloaddata[i].SchemeId;
                    worksheet.Cells[i + 2, 16].Value = CnDownloaddata[i].SchemeName;
                    worksheet.Cells[i + 2, 17].Value = CnDownloaddata[i].ItemNo;
                    worksheet.Cells[i + 2, 18].Value = CnDownloaddata[i].ItemGroup;
                    worksheet.Cells[i + 2, 19].Value = CnDownloaddata[i].MaterialCode;
                    worksheet.Cells[i + 2, 20].Value = CnDownloaddata[i].Plant;
                    worksheet.Cells[i + 2, 21].Value = CnDownloaddata[i].Qty;
                    worksheet.Cells[i + 2, 22].Value = CnDownloaddata[i].CnAmount;
                    worksheet.Cells[i + 2, 23].Value = CnDownloaddata[i].PayoutId;
                    worksheet.Cells[i + 2, 24].Value = CnDownloaddata[i].ErrorType;
                    worksheet.Cells[i + 2, 25].Value = CnDownloaddata[i].ErrorMessage;
                }

                // Set the content type for Excel file download
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Requested-Cn-Data.xlsx");
            }
        }
        // code by rohit
        [HttpGet("CN-Item-XL-Download")]
        public async Task<ActionResult> CNItemReportsXlDownLoad()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            var CnItemReportDataXl = await context.CnItemReports.ToListAsync();

            // Check if the list is empty
            if (CnItemReportDataXl == null || CnItemReportDataXl.Count == 0)
            {
                // Return a NotFound status if the data doesn't exist
                return NotFound("Data not found.");
            }

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet to the package
                var worksheet = package.Workbook.Worksheets.Add("Cn-Item-Reports");

                // Add headers to the worksheet (assuming ParentChildMappingList has these properties)
                worksheet.Cells[1, 1].Value = "CNrequestid";
                worksheet.Cells[1, 2].Value = "CNCreatedOn";
                worksheet.Cells[1, 3].Value = "CNCreatedby";  // Fixed column index
                worksheet.Cells[1, 4].Value = "DistributorCode";   // Fixed column index
                worksheet.Cells[1, 5].Value = "DistributorSalesoffice";
                worksheet.Cells[1, 6].Value = "BranchName";
                worksheet.Cells[1, 7].Value = "Region";
                worksheet.Cells[1, 8].Value = "DealerCode";
                worksheet.Cells[1, 9].Value = "DealerName";
                worksheet.Cells[1, 10].Value = "CreditMemo";
                worksheet.Cells[1, 11].Value = "Invoice";
                worksheet.Cells[1, 12].Value = "Payoutcreatedon";
                worksheet.Cells[1, 13].Value = "Payoutcreatedby";
                worksheet.Cells[1, 14].Value = "Schemeid";
                worksheet.Cells[1, 15].Value = "SchemeName";
                worksheet.Cells[1, 16].Value = "Itemno";
                worksheet.Cells[1, 17].Value = "Item_group";
                worksheet.Cells[1, 18].Value = "MaterialCode";
                worksheet.Cells[1, 19].Value = "Plant";
                worksheet.Cells[1, 20].Value = "Qty";
                worksheet.Cells[1, 21].Value = "CNAmount";
                worksheet.Cells[1, 22].Value = "Payoutid";
                worksheet.Cells[1, 23].Value = "Error_type";
                worksheet.Cells[1, 24].Value = "ErrorMessage";
                


                // Add more columns as needed
                // Loop through the data and populate the worksheet
                for (int i = 0; i < CnItemReportDataXl.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = CnItemReportDataXl[i].CnRequestId;
                    worksheet.Cells[i + 2, 2].Value = CnItemReportDataXl[i].CnCreatedOn;
                    worksheet.Cells[i + 2, 3].Value = CnItemReportDataXl[i].CnCreatedBy;
                    worksheet.Cells[i + 2, 4].Value = CnItemReportDataXl[i].DistributorCode;
                    worksheet.Cells[i + 2, 5].Value = CnItemReportDataXl[i].DistributorSalesOffice;
                    worksheet.Cells[i + 2, 6].Value = CnItemReportDataXl[i].BranchName;
                    worksheet.Cells[i + 2, 7].Value = CnItemReportDataXl[i].Region;
                    worksheet.Cells[i + 2, 8].Value = CnItemReportDataXl[i].DealerCode;
                    worksheet.Cells[i + 2, 9].Value = CnItemReportDataXl[i].DealerName;
                    worksheet.Cells[i + 2, 10].Value = CnItemReportDataXl[i].CreditMemo;
                    worksheet.Cells[i + 2, 11].Value = CnItemReportDataXl[i].Invoice;
                    worksheet.Cells[i + 2, 12].Value = CnItemReportDataXl[i].PayoutCreatedOn;
                    worksheet.Cells[i + 2, 13].Value = CnItemReportDataXl[i].PayoutCreatedBy;
                    worksheet.Cells[i + 2, 14].Value = CnItemReportDataXl[i].SchemeId;
                    worksheet.Cells[i + 2, 15].Value = CnItemReportDataXl[i].SchemeName;
                    worksheet.Cells[i + 2, 16].Value = CnItemReportDataXl[i].ItemNo;
                    worksheet.Cells[i + 2, 17].Value = CnItemReportDataXl[i].ItemGroup;
                    worksheet.Cells[i + 2, 18].Value = CnItemReportDataXl[i].MaterialCode;
                    worksheet.Cells[i + 2, 19].Value = CnItemReportDataXl[i].Plant;
                    worksheet.Cells[i + 2, 20].Value = CnItemReportDataXl[i].Qty;
                    worksheet.Cells[i + 2, 21].Value = CnItemReportDataXl[i].CnAmount;
                    worksheet.Cells[i + 2, 22].Value = CnItemReportDataXl[i].PayoutId;
                    worksheet.Cells[i + 2, 23].Value = CnItemReportDataXl[i].ErrorType;
                    worksheet.Cells[i + 2, 24].Value = CnItemReportDataXl[i].ErrorMessage;
                    
                }

                // Set the content type for Excel file download
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Cn-Item-Reports.xlsx");
            }
        }
    }
}
