using Aspnetcorewebapi.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data.OleDb;
using System.Data;
using System.Diagnostics;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuotationSheetController : Controller
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;

        public QuotationSheetController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }
        //[HttpPost]
        //public async Task<IActionResult> UploadFile(IFormFile file)
        //{
        //    if (file == null || file.Length == 0)
        //        return BadRequest("No file uploaded.");

        //    try
        //    {
        //        using (var stream = new MemoryStream())
        //        {
        //            await file.CopyToAsync(stream);

        //            using (var workbook = new XLWorkbook(stream))
        //            {
        //                var worksheet = workbook.Worksheets.FirstOrDefault();
        //                if (worksheet == null)
        //                    return BadRequest("No worksheet found.");

        //                var mappings = new List<QuotationSheet>();

        //                foreach (var row in worksheet.RowsUsed().Skip(1)) // Skipping header row
        //                {
        //                    //_context.ChangeTracker.Clear();

        //                    var quotationSheet = new QuotationSheet
        //                    {
        //                        SecSaleInvId = int.TryParse(row.Cell(1).Value.ToString(), out int secSaleInvID) ? secSaleInvID : (int?)null,
        //                        Region = row.Cell(2).Value.ToString(),
        //                        BranchOfficeName = row.Cell(3).Value.ToString(),
        //                        VoucherNo = row.Cell(4).Value.ToString(),
        //                        VoucherDate = DateTime.TryParse(row.Cell(5).Value.ToString(), out DateTime voucherDate) ? voucherDate : (DateTime?)null,
        //                        DistributorCodeSap = int.TryParse(row.Cell(6).Value.ToString(), out int distributorCode) ? distributorCode : (int?)null,
        //                        DistributorName = row.Cell(7).Value.ToString(),
        //                        DistributorGst = row.Cell(8).Value.ToString(),
        //                        BaCode = row.Cell(9).Value.ToString(),
        //                        BaName = row.Cell(10).Value.ToString(),
        //                        BaGstin = row.Cell(11).Value.ToString(),
        //                        ItemCodeSap = row.Cell(12).Value.ToString(),
        //                        ItemDescription = row.Cell(13).Value.ToString(),
        //                        ItemGroup = row.Cell(14).Value.ToString(),
        //                        BrandMisGroup = row.Cell(15).Value.ToString(),
        //                        BrandGroup = row.Cell(16).Value.ToString(),
        //                        BrandSubGroup = row.Cell(17).Value.ToString(),
        //                        SaleQtyDiscounted = int.TryParse(row.Cell(18).Value.ToString(), out int saleQtyDiscounted) ? saleQtyDiscounted : (byte?)null,
        //                        AmountAfterDiscount = row.Cell(19).Value.ToString()
                                
        //                    };

        //                    _context.QuotationSheets.Add(quotationSheet);
        //                    // _context.TParentChildMappings.Add(parentChild);

        //                    // await _context.SaveChangesAsync();

        //                }
        //                //await _context.SaveChangesAsync();
        //                //_context.TParentChildMappings.AddRange(mappings);
        //                await _context.SaveChangesAsync();
        //            }
        //        }


        //        return Ok("Data Uploaded successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}


        [HttpPost]
        [RequestSizeLimit(10485760)]
        public async Task<ActionResult> Index(IFormFile postedFile)
        {
            string msg = string.Empty;
            DataTable dt = new DataTable();
            try
            {
                if (postedFile == null)
                {
                    msg = "Select file only.";
                    return BadRequest(msg);
                }

                // Check if Excel process is running and kill it
                foreach (Process clsProcess in Process.GetProcesses())
                {
                    if (clsProcess.ProcessName.Equals("EXCEL"))
                    {
                        clsProcess.Kill();
                        break;
                    }
                }

                string FileName = ((Microsoft.AspNetCore.Http.FormFile)postedFile).FileName;
                string _templatePath = Path.Combine(_hostingEnvironment.ContentRootPath + "Template\\");
                string pathFile = Path.Combine(_templatePath + FileName);
                string ext = Path.GetExtension(pathFile);

                if (ext != ".xlsx")
                {
                    msg = "Select xlsx file only.";
                    return BadRequest(msg);
                }
                else
                {
                    if (!Directory.Exists(_templatePath))
                    {
                        Directory.CreateDirectory(_templatePath);
                    }

                    // Save the uploaded Excel file
                    using (FileStream stream = new FileStream(pathFile, FileMode.Create))
                    {
                        await postedFile.CopyToAsync(stream);
                    }

                    // Excel connection string
                    string conString = Configuration.GetConnectionString("Exceldbcs");
                    conString = string.Format(conString, pathFile);

                    using (OleDbConnection connExcel = new OleDbConnection(conString))
                    {
                        connExcel.Open();
                        OleDbCommand cmdExcel = new OleDbCommand();
                        OleDbDataAdapter odaExcel = new OleDbDataAdapter();
                        cmdExcel.Connection = connExcel;

                        // Get the name of the first sheet
                        DataTable dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                        connExcel.Close();

                        // Read data from the first sheet
                        cmdExcel.CommandText = $"SELECT * FROM [{sheetName}]";
                        odaExcel.SelectCommand = cmdExcel;

                        // Fill data into DataTable
                        odaExcel.Fill(dt);
                        dt = dt.AsEnumerable()
                       .Where(row => row.ItemArray.Any(field => !(field is DBNull) && !string.IsNullOrWhiteSpace(field.ToString())))
                       .CopyToDataTable();
                        if (dt.Rows.Count > 5000)
                        {
                            throw new InvalidOperationException("Excel file exceeds the maximum allowed length of 5000 rows.");
                        }
                    }
                }
                DateTime currentDate = DateTime.Now;
                string TodayDate = currentDate.ToString("yyyy/MM/dd");
                // Now insert data into the SQL Server database
                if (dt.Rows.Count > 0)
                {
                    // Database connection string
                    string sqlConnectionString = Configuration.GetConnectionString("dbcs");

                    using (SqlConnection connSql = new SqlConnection(sqlConnectionString))
                    {
                        await connSql.OpenAsync();

                        foreach (DataRow row in dt.Rows)
                        {
                            string sqlQuery = "INSERT INTO Quotation_Sheet " +
                                             "(SecSaleInvID, Region, Branch_Office_Name, Voucher_No, Voucher_Date, " +
                                              "Distributor_Code_SAP, Distributor_Name, Distributor_GST, BA_Code, BA_Name, " +
                                              "BA_GSTIN, Item_Code_SAP, Item_Description, Item_Group, Brand_MIS_Group, Brand_Group, " +
                                              "Brand_Sub_Group, Sale_Qty_Discounted, Amount_After_Discount) " +
                                               "VALUES (@SecSaleInvID, @Region, @Branch_Office_Name, @Voucher_No, @Voucher_Date, " +
                                                  "@Distributor_Code_SAP, @Distributor_Name, @Distributor_GST, @BA_Code, @BA_Name, " +
                                         "@BA_GSTIN, @Item_Code_SAP, @Item_Description, @Item_Group, @Brand_MIS_Group, @Brand_Group, " +
                                           "@Brand_Sub_Group, @SaleQtyDiscounted, @Amount_After_Discount);";

                            // Create your SqlCommand, set parameters from `row` accordingly


                            using (SqlCommand cmdSql = new SqlCommand(sqlQuery, connSql))
                            {
                                // Add parameters to the SQL query
                                cmdSql.Parameters.AddWithValue("@SecSaleInvID", row["SecSaleInvID"]);
                                cmdSql.Parameters.AddWithValue("@Region", row["Region"]);
                                cmdSql.Parameters.AddWithValue("@Branch_Office_Name", row["Branch_Office_Name"]);
                                cmdSql.Parameters.AddWithValue("@Voucher_No", row["Voucher_No"]);
                                cmdSql.Parameters.AddWithValue("@Voucher_Date",row["Voucher_Date"] == DBNull.Value ? DBNull.Value : Convert.ToDateTime(row["Voucher_Date"]));

                                cmdSql.Parameters.AddWithValue("@Distributor_Code_SAP", row["Distributor_Code_SAP"]);
                                cmdSql.Parameters.AddWithValue("@Distributor_Name", row["Distributor_Name"]);
                                cmdSql.Parameters.AddWithValue("@Distributor_GST", row["Distributor_GST"]);

                                cmdSql.Parameters.AddWithValue("@BA_Code", row["BA_Code"]);string baName = row["BA_Name"].ToString();cmdSql.Parameters.AddWithValue("@BA_Name",
                                baName.Length > 40 ? baName.Substring(0, 40) : baName);
                                cmdSql.Parameters.AddWithValue("@BA_GSTIN", row["BA_GSTIN"]);

                                cmdSql.Parameters.AddWithValue("@Item_Code_SAP", row["Item_Code_SAP"]);
                                cmdSql.Parameters.AddWithValue("@Item_Description", row["Item_Description"]);
                                cmdSql.Parameters.AddWithValue("@Item_Group", row["Item_Group"]);

                                cmdSql.Parameters.AddWithValue("@Brand_MIS_Group", row["Brand_MIS_Group"]);
                                cmdSql.Parameters.AddWithValue("@Brand_Group", row["Brand_Group"]);
                                cmdSql.Parameters.AddWithValue("@Brand_Sub_Group", row["Brand_Sub_Group"]);

                                cmdSql.Parameters.AddWithValue("@SaleQtyDiscounted", row["Sale_Qty_Discounted"]);
                                cmdSql.Parameters.AddWithValue("@Amount_After_Discount",row["Amount_After_Discount"] == DBNull.Value ? DBNull.Value : Convert.ToDecimal(row["Amount_After_Discount"]));
                                await cmdSql.ExecuteNonQueryAsync();
                            }

                        }
                    }

                    msg = "Data successfully inserted";
                }
                else
                {
                    msg = "No data found in the uploaded file.";
                    return BadRequest(msg);
                }
            }
            catch (Exception ex)
            {
                msg = $"Error occurred: {ex.Message}";
                return BadRequest(msg);
            }

            return Ok(msg);
        }


        [HttpGet("exportExcel")]
        public IActionResult ExportToExcelShort()
        {


            var fileName = "QuotationSheet.xlsx";  // Name of the Excel file

            var folderPath = @"D:\sales_data";  // Directory to store Excel files

            var filePath = Path.Combine(folderPath, fileName);
            try
            {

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
                    var worksheet = workbook.Worksheets.Add("QuotationSheetData");
                    var data = context.QuotationSheets.ToList(); // Adjust this line to fetch the correct data

                    // Define the header row with the specified columns
                    string[] headers = new string[] {
                "SecSaleInvID", "Region", "Branch_Office_Name", "Voucher_No","Voucher_Date", "Distributor_Code_SAP" ,"Distributor_Name","Distributor_GST ","BA_Code", "BA_Name",
                "BA_GSTIN", "Item_Code_SAP", "Item_Description", "Item_Group", "Brand_MIS_Group", "Brand_Group",
                "Brand_Sub_Group", "Sale_Qty_Discounted", "Amount_After_Discount"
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
                        worksheet.Cell(i + 2, 1).Value = item.SecSaleInvId;
                        worksheet.Cell(i + 2, 2).Value = item.Region;
                        worksheet.Cell(i + 2, 3).Value = item.BranchOfficeName;
                        worksheet.Cell(i + 2, 4).Value = item.VoucherNo;
                        worksheet.Cell(i + 2, 5).Value = item.VoucherDate;
                        worksheet.Cell(i + 2, 6).Value = item.DistributorCodeSap;
                        worksheet.Cell(i + 2, 7).Value = item.DistributorName;
                        worksheet.Cell(i + 2, 8).Value = item.DistributorGst;
                        worksheet.Cell(i + 2, 9).Value = item.BaCode;
                        worksheet.Cell(i + 2, 10).Value = item.BaName;
                        worksheet.Cell(i + 2, 11).Value = item.BaGstin;
                        worksheet.Cell(i + 2, 12).Value = item.ItemCodeSap;
                        worksheet.Cell(i + 2, 13).Value = item.ItemDescription;
                        worksheet.Cell(i + 2, 14).Value = item.ItemGroup;
                        worksheet.Cell(i + 2, 15).Value = item.BrandMisGroup;
                        worksheet.Cell(i + 2, 16).Value = item.BrandGroup;
                        worksheet.Cell(i + 2, 17).Value = item.BrandSubGroup;
                        worksheet.Cell(i + 2, 18).Value = item.SaleQtyDiscounted;
                        worksheet.Cell(i + 2, 19).Value = item.AmountAfterDiscount;





                        workbook.SaveAs(filePath);
                    }


                    var content = System.IO.File.ReadAllBytes(filePath);
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    //using (var stream = new MemoryStream())
                    //{

                    //    var content = stream.ToArray();
                    //    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SchemeData.xlsx");
                    //}
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");

            }


        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuotationSheet>>> GetQuotationSheet([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 100)
        {
            //var dealer  = await _context.Dealers.ToListAsync();
            //if (dealer == null)
            //{
            //    return NotFound();
            //}
            //return dealer;

            if (chunkNumber <= 0 || chunkSize <= 0)
            {
                return BadRequest("Chunk number and chunk size must be greater than zero.");
            }

            // Calculate how many records to skip based on the chunk number
            int skip = (chunkNumber - 1) * chunkSize;

            // Fetch the required chunk of data
            //var dealers = await _context.Dealers
            //                            .Where(d => d.BA_Type == "Retail") // Filter records with BA_Type = 'Retail'
            //                            .OrderBy(d => d.BA_GSTIN) // Ensure consistent ordering
            //                            .Skip(skip) // Skip the previous chunks
            //                            .Take(chunkSize) // Take the required number of records
            //                            .ToListAsync();

            //var totalCount = await _context.quotationSheets
            //                  .Where(d => d.BA_Type == "Retail")  // Filter by BA_Type
            //                .CountAsync();  // Get the total count of matching records

            var totalCount = await context.QuotationSheets.CountAsync();
            // Get the paginated dealers list
            var sheets = await context.QuotationSheets
                                        //.Where(d => d.BA_Type == "Retail")  // Filter by BA_Type
                                        .OrderBy(d => d.BaGstin)  // Order by BA_GSTIN (for consistency)
                                        .Skip(skip)  // Skip the records already retrieved (pagination)
                                        .Take(chunkSize)  // Take the required number of records (pagination)
                                        .ToListAsync();  // Execute the query and return the results as a list

            // You now have both the total count and the paginated dealers list
             
            // Check if no data is available for the requested chunk
            if (!sheets.Any())
            {
                return NotFound($"No dealers found for chunk number {chunkNumber}.");
            }
            var data = new { totalCount, sheets };
            return Ok(data);
        }






    }
}
