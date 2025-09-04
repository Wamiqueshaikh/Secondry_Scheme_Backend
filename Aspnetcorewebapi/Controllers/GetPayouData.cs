using Aspnetcorewebapi.Models;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetPayouData : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;
        public GetPayouData(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }
        [HttpGet]
        public async Task<ActionResult> GetPayoutData([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 300)
        {
            try
            {


                if (chunkNumber <= 0 || chunkSize <= 0)
                {
                    return BadRequest("Chunk number and chunk size must be greater than zero.");
                }

                int skip = (chunkNumber - 1) * chunkSize;
                var PayoutDataGet = await context.PayoutHeaders
                             .Where(p => p.Cnstatus != "Yes")
                             .OrderByDescending(g => g.Payoutid)
                             .Skip(skip) 
                             .Take(chunkSize)
                             .ToListAsync();

                var totalCount = await context.PayoutHeaders.Where(p => p.Cnstatus != "Yes").CountAsync();
                for (int i = 0; i < PayoutDataGet.Count; i++)
                {
                    string UserId = PayoutDataGet[i].Createdby;
                    var UserName = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                    if (UserName != null)
                    {
                        PayoutDataGet[i].Createdby = UserName.Username; 
                                                                      
                    }
                }

                // Check if the list is empty
                if (PayoutDataGet == null || PayoutDataGet.Count == 0)
                {
                    // Return a NotFound status if no data exists
                    return NotFound("PayoutHeaders Data not found.");
                }

                if (!PayoutDataGet.Any())
                {
                    return NotFound($"No Payout Data found for chunk number {chunkNumber}.");
                }

                var TotalCount = new { PayoutDataGet, totalCount };
                return Ok(TotalCount);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("GetAllPayoutData")]
        public async Task<ActionResult> GetAllPayoutData([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 200)
        {
            try
            {
                if (chunkNumber <= 0 || chunkSize <= 0)
                {
                    return BadRequest("Chunk number and chunk size must be greater than zero.");
                }

                int skip = (chunkNumber - 1) * chunkSize;
                // Fetch the list of PayoutHeaders asynchronously
                var AllPayoutDataGet = await context.PayoutHeaders
                                      .Skip(skip)  // Skip the records already retrieved (pagination)
                                      .Take(chunkSize)
                                       .ToListAsync();
                var totalCount = await context.PayoutHeaders.CountAsync();

                for (int i = 0; i < AllPayoutDataGet.Count; i++)
                {
                    string UserId = AllPayoutDataGet[i].Createdby;
                    var UserName = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                    if (UserName != null)
                    {
                        AllPayoutDataGet[i].Createdby = UserName.Username; // Replace with the actual Username field from Users table
                                                                        // Replace with the actual Username field from Users table
                    }
                }

                // Check if the list is empty
                if (AllPayoutDataGet == null || AllPayoutDataGet.Count == 0)
                {
                    // Return a NotFound status if no data exists
                    return NotFound("AllPayoutHeaders Data not found.");
                }

                var TotalCount = new { AllPayoutDataGet, totalCount };
                // Return an Ok response with the list of data
                return Ok(TotalCount);
            }
            catch (Exception ex)
            {
                // Return a bad request in case of any exception
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }


        [HttpGet("DownLoadExcel")]
        public async Task<ActionResult> ExcelDownLoadPayoutHeader()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            //var massTransactions = await context.MassTransactions.ToListAsync();

            var PayoutDataExcel = await context.PayoutHeaders.ToListAsync();

            for (int i = 0; i < PayoutDataExcel.Count; i++)
            {
                string UserId = PayoutDataExcel[i].Createdby;
                var UserName = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                if (UserName != null)
                {
                    PayoutDataExcel[i].Createdby = UserName.Username; // Replace with the actual Username field from Users table
                                                                             // Replace with the actual Username field from Users table
                }
            }
            if (PayoutDataExcel == null || PayoutDataExcel.Count == 0)
            {
                
                return NotFound("Data not found.");
            }

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet to the package
                var worksheet = package.Workbook.Worksheets.Add("PayoutHeaders");

                // Add headers to the worksheet (assuming ParentChildMappingList has these properties)
                //worksheet.Cells[1, 1].Value = "sno";  // Serial number column
                worksheet.Cells[1, 1].Value = "SchemeId";
                worksheet.Cells[1, 2].Value = "Customer";
                worksheet.Cells[1, 3].Value = "Net_qty";
                worksheet.Cells[1, 4].Value = "Net_amount";
                worksheet.Cells[1, 5].Value = "points_samebranch";
                worksheet.Cells[1, 6].Value = "points_allbranch";
                worksheet.Cells[1, 7].Value = "qtn_qty";
                worksheet.Cells[1, 8].Value = "qtn_points";
                worksheet.Cells[1, 9].Value = "slabachieved_sb";
                worksheet.Cells[1, 10].Value = "slabachieved_ab";
                worksheet.Cells[1, 11].Value = "payoutachieved_sb";
                worksheet.Cells[1, 12].Value = "payoutachieved_ab";
                worksheet.Cells[1, 13].Value = "payoutamount_sb";
                worksheet.Cells[1, 14].Value = "payoutamount_ab";
                worksheet.Cells[1, 15].Value = "SchemeName";
                worksheet.Cells[1, 16].Value = "SchemeSequence";
                worksheet.Cells[1, 17].Value = "BA_Name";
                worksheet.Cells[1, 18].Value = "Branch_code";
                worksheet.Cells[1, 19].Value = "BA_Type";
                worksheet.Cells[1, 20].Value = "Dealer_Type";
                worksheet.Cells[1, 21].Value = "BA_Region";
                worksheet.Cells[1, 22].Value = "payoutid";
                worksheet.Cells[1, 23].Value = "createdon";
                worksheet.Cells[1, 24].Value = "createdby";
                worksheet.Cells[1, 25].Value = "payout_type";
                worksheet.Cells[1, 26].Value = "Matrix_Id";
                worksheet.Cells[1, 27].Value = "Approver_ID";
                worksheet.Cells[1, 28].Value = "Approval_Status";
                worksheet.Cells[1, 29].Value = "Approver_Level";
                worksheet.Cells[1, 30].Value = "Approver_Date";
                worksheet.Cells[1, 31].Value = "cnstatus";

                for (int i = 0; i < PayoutDataExcel.Count; i++)
                {
                    int row = i + 2; // start writing from row 2
                    worksheet.Cells[row, 1].Value = PayoutDataExcel[i].SchemeId;
                    worksheet.Cells[row, 2].Value = PayoutDataExcel[i].Customer;
                    worksheet.Cells[row, 3].Value = PayoutDataExcel[i].NetQty;
                    worksheet.Cells[row, 4].Value = PayoutDataExcel[i].NetAmount;
                    worksheet.Cells[row, 5].Value = PayoutDataExcel[i].PointsSamebranch;
                    worksheet.Cells[row, 6].Value = PayoutDataExcel[i].PointsAllbranch;
                    worksheet.Cells[row, 7].Value = PayoutDataExcel[i].QtnQty;
                    worksheet.Cells[row, 8].Value = PayoutDataExcel[i].QtnPoints;
                    worksheet.Cells[row, 9].Value = PayoutDataExcel[i].SlabachievedSb;
                    worksheet.Cells[row, 10].Value = PayoutDataExcel[i].SlabachievedAb;
                    worksheet.Cells[row, 11].Value = PayoutDataExcel[i].PayoutachievedSb;
                    worksheet.Cells[row, 12].Value = PayoutDataExcel[i].PayoutachievedAb;
                    worksheet.Cells[row, 13].Value = PayoutDataExcel[i].PayoutamountSb;
                    worksheet.Cells[row, 14].Value = PayoutDataExcel[i].PayoutamountAb;
                    worksheet.Cells[row, 15].Value = PayoutDataExcel[i].SchemeName;
                    worksheet.Cells[row, 16].Value = PayoutDataExcel[i].SchemeSequence;
                    worksheet.Cells[row, 17].Value = PayoutDataExcel[i].BaName;
                    worksheet.Cells[row, 18].Value = PayoutDataExcel[i].BranchCode;
                    worksheet.Cells[row, 19].Value = PayoutDataExcel[i].BaType;
                    worksheet.Cells[row, 20].Value = PayoutDataExcel[i].DealerType;
                    worksheet.Cells[row, 21].Value = PayoutDataExcel[i].BaRegion;
                    worksheet.Cells[row, 22].Value = PayoutDataExcel[i].Payoutid;
                    worksheet.Cells[row, 23].Value = PayoutDataExcel[i].Createdon?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 24].Value = PayoutDataExcel[i].Createdby;
                    worksheet.Cells[row, 25].Value = PayoutDataExcel[i].PayoutType;
                    worksheet.Cells[row, 26].Value = PayoutDataExcel[i].MatrixId;
                    worksheet.Cells[row, 27].Value = PayoutDataExcel[i].ApproverId;
                    worksheet.Cells[row, 28].Value = PayoutDataExcel[i].ApprovalStatus;
                    worksheet.Cells[row, 29].Value = PayoutDataExcel[i].ApproverLevel;
                    worksheet.Cells[row, 30].Value = PayoutDataExcel[i].ApproverDate?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 31].Value = PayoutDataExcel[i].Cnstatus;
                }


                // Set the content type for Excel file download
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PayoutHeaders.xlsx");
            }
        }





        [HttpGet("PayoutItem-Xl-Download")]
        // code by rohit
        public async Task<ActionResult> PayoutItemDataXlDownload(string payoutId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            var PayoutXl = await context.PayoutItems
            .Where(report => report.Payoutid == payoutId)  // yourPayoutId is the value you want to filter by
             .ToListAsync();

            for (int i = 0; i < PayoutXl.Count; i++)
            {
                string bagstin = PayoutXl[i].BaGstin;
                var BaName = await context.DealerLists.SingleOrDefaultAsync(u => u.BaGstin == bagstin);
                if (BaName != null)
                {
                    PayoutXl[i].Customer = BaName.BaName; 
                                                          
                }
            }

            // Check if the list is empty
            if (PayoutXl == null || PayoutXl.Count == 0)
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
                worksheet.Cells[1, 1].Value = "SchemeId";
                worksheet.Cells[1, 2].Value = "Customer";
                worksheet.Cells[1, 3].Value = "StartDate";  // Fixed column index
                worksheet.Cells[1, 4].Value = "EndDate";   // Fixed column index
                worksheet.Cells[1, 5].Value = "Category";
                worksheet.Cells[1, 6].Value = "Point";
                worksheet.Cells[1, 7].Value = "SecSaleInvID";
                worksheet.Cells[1, 8].Value = "Sales_Branch";
                worksheet.Cells[1, 9].Value = "Voucher_No";
                worksheet.Cells[1, 10].Value = "Voucher_Date";
                worksheet.Cells[1, 11].Value = "Distributor_Code";
                worksheet.Cells[1, 12].Value = "Distributor_Code_SAP";
                worksheet.Cells[1, 13].Value = "Distributor_Name";
                worksheet.Cells[1, 14].Value = "Item_Code_SAP";
                worksheet.Cells[1, 15].Value = "Sale_Qty";
                worksheet.Cells[1, 16].Value = "Amount";
                worksheet.Cells[1, 17].Value = "Transaction_Type";
                worksheet.Cells[1, 18].Value = "CreatedOn";
                worksheet.Cells[1, 19].Value = "points_samebranch";
                worksheet.Cells[1, 20].Value = "points_allbranch";
                worksheet.Cells[1, 21].Value = "Dealer_branch";
                worksheet.Cells[1, 22].Value = "qtn_qty";
                worksheet.Cells[1, 23].Value = "qtn_points";
                worksheet.Cells[1, 24].Value = "Item_group";
                worksheet.Cells[1, 25].Value = "payout_sb";
                worksheet.Cells[1, 26].Value = "payout_ab";
                worksheet.Cells[1, 27].Value = "payoutamt_sb";
                worksheet.Cells[1, 28].Value = "payoutamt_ab";
                worksheet.Cells[1, 29].Value = "slab_sb";
                worksheet.Cells[1, 30].Value = "slab_ab";
                worksheet.Cells[1, 31].Value = "ba_gstin";
                worksheet.Cells[1, 32].Value = "payoutid";
                worksheet.Cells[1, 33].Value = "sno";
   
                for (int i = 0; i < PayoutXl.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = PayoutXl[i].SchemeId;
                    worksheet.Cells[i + 2, 2].Value = PayoutXl[i].Customer;
                    worksheet.Cells[i + 2, 3].Value = PayoutXl[i].StartDate.HasValue
                   ? PayoutXl[i].StartDate.Value.ToString("yyyy-MM-dd")
                   : (object)null; ;
                    worksheet.Cells[i + 2, 4].Value = PayoutXl[i].EndDate.HasValue
                   ? PayoutXl[i].EndDate.Value.ToString("yyyy-MM-dd")
                   : (object)null;
                    worksheet.Cells[i + 2, 5].Value = PayoutXl[i].Category;
                    worksheet.Cells[i + 2, 6].Value = PayoutXl[i].Point;
                    worksheet.Cells[i + 2, 7].Value = PayoutXl[i].SecSaleInvId;
                    worksheet.Cells[i + 2, 8].Value = PayoutXl[i].SalesBranch;
                    worksheet.Cells[i + 2, 9].Value = PayoutXl[i].VoucherNo;
                    worksheet.Cells[i + 2, 10].Value = PayoutXl[i].VoucherDate;
                    worksheet.Cells[i + 2, 11].Value = PayoutXl[i].DistributorCode;
                    worksheet.Cells[i + 2, 12].Value = PayoutXl[i].DistributorCodeSap;
                    worksheet.Cells[i + 2, 13].Value = PayoutXl[i].DistributorName;
                    worksheet.Cells[i + 2, 14].Value = PayoutXl[i].ItemCodeSap;
                    worksheet.Cells[i + 2, 15].Value = PayoutXl[i].SaleQty;
                    worksheet.Cells[i + 2, 16].Value = PayoutXl[i].Amount;
                    worksheet.Cells[i + 2, 17].Value = PayoutXl[i].TransactionType;
                    worksheet.Cells[i + 2, 18].Value = PayoutXl[i].CreatedOn;
                    worksheet.Cells[i + 2, 19].Value = PayoutXl[i].PointsSamebranch;
                    worksheet.Cells[i + 2, 20].Value = PayoutXl[i].PointsAllbranch;
                    worksheet.Cells[i + 2, 21].Value = PayoutXl[i].DealerBranch;
                    worksheet.Cells[i + 2, 22].Value = PayoutXl[i].QtnQty;
                    worksheet.Cells[i + 2, 23].Value = PayoutXl[i].QtnPoints;
                    worksheet.Cells[i + 2, 24].Value = PayoutXl[i].ItemGroup;
                    worksheet.Cells[i + 2, 25].Value = PayoutXl[i].PayoutSb;
                    worksheet.Cells[i + 2, 26].Value = PayoutXl[i].PayoutamtAb;
                    worksheet.Cells[i + 2, 27].Value = PayoutXl[i].PayoutamtSb;
                    worksheet.Cells[i + 2, 28].Value = PayoutXl[i].PayoutamtAb;
                    worksheet.Cells[i + 2, 29].Value = PayoutXl[i].SlabAb;
                    worksheet.Cells[i + 2, 30].Value = PayoutXl[i].SlabSb;
                    worksheet.Cells[i + 2, 31].Value = PayoutXl[i].BaGstin;
                    worksheet.Cells[i + 2, 32].Value = PayoutXl[i].Payoutid;
                    worksheet.Cells[i + 2, 33].Value = PayoutXl[i].Sno;
                }

                // Set the content type for Excel file download
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Payout-ItemData.xlsx");
            }
        }

    }
}
