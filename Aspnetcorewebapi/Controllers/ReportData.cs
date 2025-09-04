using System.ComponentModel;
using System.Data;
using System.Linq;
using Aspnetcorewebapi.Models;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office.Word;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportData : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;
       

        public ReportData(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;
            

        }


        [HttpPost("ReportExcelData")]
        public async Task<ActionResult> ReportExcelData(SalesReportData SalesReportData)
        {
            try
            {
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                ///ExcelPackage.License = new EPPlusLicenseContext(LicenseContext.NonCommercial);
                //ExcelPackage.License = new EPPlusLicenseContext(EPPlusLicenseType.NonCommercial);
                DateTime fromCreatedOnDate;
                DateTime toCreatedOnDate;

                // Validate FromCreatedOn and ToCreatedOn date formats
                if (!DateTime.TryParse(SalesReportData.FromCreatedOn, out fromCreatedOnDate))
                {
                    return BadRequest("Invalid FromCreatedOn date format.");
                }

                if (!DateTime.TryParse(SalesReportData.ToCreatedOn, out toCreatedOnDate))
                {
                    return BadRequest("Invalid ToCreatedOn date format.");
                }

                // Define your connection string
                string connectionString = Configuration.GetConnectionString("dbcs");

                // Initialize DataTable to store the result
                DataTable dt = new DataTable();

                using (var connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        // Open the connection asynchronously
                        await connection.OpenAsync();

                        // Create the command for calling the stored procedure
                        using (var command = new SqlCommand("GetSchemeDetails-ForReport", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 300;

                            // Add the parameters to the command
                            command.Parameters.AddWithValue("@FromSchemeId", SalesReportData.FromSchemeId);
                            command.Parameters.AddWithValue("@ToSchemeId", SalesReportData.ToSchemeId);
                            command.Parameters.AddWithValue("@FromCreatedOn", fromCreatedOnDate);
                            command.Parameters.AddWithValue("@ToCreatedOn", toCreatedOnDate);

                            // Use SqlDataAdapter to fill the DataTable
                            using (var dataAdapter = new SqlDataAdapter(command))
                            {
                                await Task.Run(() => dataAdapter.Fill(dt));  // Fill the DataTable asynchronously
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        return BadRequest($"An error occurred while executing the stored procedure: {ex.Message}");
                    }
                }

                // Use EPPlus to export DataTable to Excel
                using (var package = new ExcelPackage())
                {
                    if (dt.Rows.Count == 0)
                    {
                        // Return a BadRequest response with an error message
                        return BadRequest("Data not found for this SchemeId.");
                    }


                    // Add a new worksheet
                    var worksheet = package.Workbook.Worksheets.Add("SalesReport");

                    // Load the DataTable into the worksheet
                    //worksheet.Cells["A1"].LoadFromDataTable(dt, true); // "true" indicates that headers should be added
                    worksheet.Cells[1, 1].Value = "SchemeId";
                    worksheet.Cells[1, 2].Value = "Customer";
                    worksheet.Cells[1, 3].Value = "StartDate";
                    worksheet.Cells[1, 4].Value = "EndDate";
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

                    // New column headers
                    worksheet.Cells[1, 32].Value = "payoutid";
                    worksheet.Cells[1, 33].Value = "sno";
                    worksheet.Cells[1, 34].Value = "Credit_Memo";
                    worksheet.Cells[1, 35].Value = "creditnotenum";
                    worksheet.Cells[1, 36].Value = "cncreatedon";
                    worksheet.Cells[1, 37].Value = "BaName";


                    // Loop through the DataTable rows and add data to worksheet row by row
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        var row = dt.Rows[i];

                        // Add data for each column to the Excel row
                        worksheet.Cells[i + 2, 1].Value = row["SchemeId"];
                        worksheet.Cells[i + 2, 2].Value = row["Customer"];
                        worksheet.Cells[i + 2, 3].Value = row["StartDate"] != DBNull.Value
                            ? Convert.ToDateTime(row["StartDate"]).ToString("yyyy-MM-dd HH:mm:ss")
                            : (object)null;
                        worksheet.Cells[i + 2, 4].Value = row["EndDate"] != DBNull.Value
                            ? Convert.ToDateTime(row["EndDate"]).ToString("yyyy-MM-dd HH:mm:ss")
                            : (object)null;
                        worksheet.Cells[i + 2, 5].Value = row["Category"];
                        worksheet.Cells[i + 2, 6].Value = row["Point"];
                        worksheet.Cells[i + 2, 7].Value = row["SecSaleInvID"];
                        worksheet.Cells[i + 2, 8].Value = row["Sales_Branch"];
                        worksheet.Cells[i + 2, 9].Value = row["Voucher_No"];
                        worksheet.Cells[i + 2, 10].Value = row["Voucher_Date"] != DBNull.Value
                            ? Convert.ToDateTime(row["Voucher_Date"]).ToString("yyyy-MM-dd HH:mm:ss")
                            : (object)null;
                        worksheet.Cells[i + 2, 11].Value = row["Distributor_Code"];
                        worksheet.Cells[i + 2, 12].Value = row["Distributor_Code_SAP"];
                        worksheet.Cells[i + 2, 13].Value = row["Distributor_Name"];
                        worksheet.Cells[i + 2, 14].Value = row["Item_Code_SAP"];
                        worksheet.Cells[i + 2, 15].Value = row["Sale_Qty"];
                        worksheet.Cells[i + 2, 16].Value = row["Amount"];
                        worksheet.Cells[i + 2, 17].Value = row["Transaction_Type"];
                        worksheet.Cells[i + 2, 18].Value = row["CreatedOn"] != DBNull.Value
                            ? Convert.ToDateTime(row["CreatedOn"]).ToString("yyyy-MM-dd HH:mm:ss")
                            : (object)null;
                        worksheet.Cells[i + 2, 19].Value = row["points_samebranch"];
                        worksheet.Cells[i + 2, 20].Value = row["points_allbranch"];
                        worksheet.Cells[i + 2, 21].Value = row["Dealer_branch"];
                        worksheet.Cells[i + 2, 22].Value = row["qtn_qty"];
                        worksheet.Cells[i + 2, 23].Value = row["qtn_points"];
                        worksheet.Cells[i + 2, 24].Value = row["Item_group"];
                        worksheet.Cells[i + 2, 25].Value = row["payout_sb"];
                        worksheet.Cells[i + 2, 26].Value = row["payout_ab"];
                        worksheet.Cells[i + 2, 27].Value = row["payoutamt_sb"];
                        worksheet.Cells[i + 2, 28].Value = row["payoutamt_ab"];
                        worksheet.Cells[i + 2, 29].Value = row["slab_sb"];
                        worksheet.Cells[i + 2, 30].Value = row["slab_ab"];
                        worksheet.Cells[i + 2, 31].Value = row["ba_gstin"];

                        // New columns for payoutid, sno, Credit_Memo, creditnotenum, cncreatedon
                        worksheet.Cells[i + 2, 32].Value = row["payoutid"];
                        worksheet.Cells[i + 2, 33].Value = row["sno"];
                        worksheet.Cells[i + 2, 34].Value = row["Credit_Memo"];
                        worksheet.Cells[i + 2, 35].Value = row["creditnotenum"];
                        worksheet.Cells[i + 2, 36].Value = row["cncreatedon"] != DBNull.Value
                        ? Convert.ToDateTime(row["cncreatedon"]).ToString("yyyy-MM-dd HH:mm:ss")
                        : (object)null;
                        worksheet.Cells[i + 2, 37].Value = row["BA_Name"];

                    }

                    // Set the file name
                    var fileName = "SalesReport.xlsx";

                    // Return the Excel file as a downloadable response
                    var fileContent = package.GetAsByteArray();
                    return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

       
    }
}

        public class SalesReportData
        {
            public string FromSchemeId { get; set; }
            public string ToSchemeId { get; set; }
            public string FromCreatedOn { get; set; }
            public string ToCreatedOn { get; set; }
        }
   // }

