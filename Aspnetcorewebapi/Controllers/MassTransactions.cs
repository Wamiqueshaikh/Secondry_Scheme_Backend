using System.Data.OleDb;
using System.Data;
using System.Diagnostics;
using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.InkML;
using OfficeOpenXml;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MassTransactions : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;



        public MassTransactions(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }

        [HttpPost("MassTransactions")]
        [RequestSizeLimit(10485760)]
        public async Task<ActionResult> Index(IFormFile postedFile, string UserName, string Indicator)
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
                string ab = string.Empty;
                int RequestedId = 1;
                //var result1 = context.MassTransactions.OrderByDescending(er => er.Sno).FirstOrDefault();
                int totalCount = context.MassTransactions.Select(s => s.Requestid).Distinct().Count();

                if (totalCount != null)
                {
                    RequestedId = Convert.ToInt32(totalCount);
                    RequestedId = RequestedId + 1;
                }
                ab = GenerateMassId(RequestedId);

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
                            // Create SQL insert command for each row in the DataTable
                            string sqlQuery = "INSERT INTO MassTransactions (id, gstin, Activity, Createdby, Createdon, status1, status2, indicator, Requestid) " +
                                              "VALUES (@id, @gstin, @Activity, @CreatedBy, @CreatedOn, @status1, @status2, @indicator, @Requestid)";

                            using (SqlCommand cmdSql = new SqlCommand(sqlQuery, connSql))
                            {
                                // Add parameters to the SQL query
                                cmdSql.Parameters.AddWithValue("@id", row["id"]);

                                if (row.Table.Columns.Contains("gstin") && row["gstin"] != DBNull.Value)
                                {
                                    cmdSql.Parameters.AddWithValue("@gstin", row["gstin"]);
                                }
                                else
                                {
                                    cmdSql.Parameters.AddWithValue("@gstin", DBNull.Value);
                                }

                                cmdSql.Parameters.AddWithValue("@Activity", row["Activity"]);
                                cmdSql.Parameters.AddWithValue("@CreatedBy", UserName);
                                cmdSql.Parameters.AddWithValue("@CreatedOn", Convert.ToDateTime(TodayDate));
                                cmdSql.Parameters.AddWithValue("@status1", DBNull.Value); // You may change this to check for a value if needed
                                cmdSql.Parameters.AddWithValue("@status2", DBNull.Value); // Same as above for status2
                                cmdSql.Parameters.AddWithValue("@indicator", Indicator); // Assuming Indicator is defined elsewhere
                                cmdSql.Parameters.AddWithValue("@Requestid", ab); // Assuming ab is defined elsewhere

                                await cmdSql.ExecuteNonQueryAsync();
                            }
                        }
                    }

                    msg = "Data successfully inserted RequestedId.'" + ab + "'";
                    await AnotherFuctionCallProcedure();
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

        private async Task AnotherFuctionCallProcedure()
        {
            // Perform additional operations here
            await Task.Delay(1000); // Simulate async work
            string sqlConnectionString = Configuration.GetConnectionString("dbcs");
            using (var conn = new SqlConnection(sqlConnectionString))
            {
                try
                {
                    //await conn.OpenAsync();
                    await conn.OpenAsync().ConfigureAwait(false);
                    // Validate the connection
                    if (conn.State != ConnectionState.Open)
                    {
                        //return StatusCode(500, "Failed to open the connection.");
                    }
                    using (var cmd = new SqlCommand("mass_create_scheme", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 300;
                        var result = await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        if (result > 0)
                        {
                            Console.WriteLine("Data Updated successfully.");
                        }
                        else
                        {
                            Console.WriteLine("No rows affected.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    // Handle SQL exceptions
                    Console.WriteLine("SQL Error: " + ex.Message);
                    //return StatusCode(500, $"SQL Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    // Handle general exceptions
                    Console.WriteLine("Error: " + ex.Message);
                    //return StatusCode(500, $"Error: {ex.Message}");
                }
            }
        }


        [HttpGet]
        public string GenerateMassId(int RequestedId)
        {
            string MassCreation = "Req" + RequestedId.ToString().PadLeft(9, '0');
            return MassCreation;
        }

        //public string GenerateMassId(int RequestedId)
        //{
        //    string MassCreation = string.Empty;

        //    if (RequestedId == 1)
        //    {

        //        MassCreation = "Requested" + "00000" + 1;
        //    }
        //    else
        //    {
        //        if (RequestedId < 10)
        //        {
        //            MassCreation = "RequestedId" + "00000" + (RequestedId).ToString();
        //        }
        //        if (RequestedId >= 10 && RequestedId < 100)
        //        {
        //            MassCreation = "RequestedId" + "00000" + (RequestedId).ToString();
        //        }
        //        if (RequestedId >= 100)
        //        {
        //            MassCreation = "RequestedId" + "00000" + (RequestedId).ToString();
        //        }
        //    }
        //    return MassCreation;
        //}

        //get data for For RequestedId

        [HttpGet("GetData")]

        public async Task<ActionResult> GetAllPayoutData(string Indicator, [FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 300)
        {
            try
            {
                if (chunkNumber <= 0 || chunkSize <= 0)
                {
                    return BadRequest("Chunk number and chunk size must be greater than zero.");
                }

                int skip = (chunkNumber - 1) * chunkSize;
                // Query to get MassTransactions grouped by RequestId
                var massRequestedData = await (from mt in context.MassTransactions
                                               where mt.Indicator == Indicator
                                               group mt by mt.Requestid into grouped
                                               select new
                                               {
                                                   Requestid = grouped.Key,
                                                   Createdby = grouped.Max(mt => mt.Createdby),
                                                   Createdon = grouped.Max(mt => mt.Createdon),
                                                   Indicator = grouped.Max(mt => mt.Indicator),
                                                   TotalCount = grouped.Count(),
                                                   SuccessCount = grouped.Count(mt => mt.Status3 == "S"),
                                                   ErrorCount = grouped.Count(mt => mt.Status3 == "E")
                                               }).OrderByDescending
                                               (result => result.Requestid)
                                               .Skip(skip)
                                               .Take(chunkSize)
                                               .ToListAsync();
                 massRequestedData = massRequestedData
                .OrderByDescending(item => Convert.ToInt32(System.Text.RegularExpressions.Regex.Match(item.Requestid, @"\d+").Value))
               .ToList();
                var count = await (from mt in context.MassTransactions
                                   where mt.Indicator == Indicator
                                   group mt by mt.Requestid into grouped
                                   select new
                                   {
                                       Requestid = grouped.Key,
                                       Createdby = grouped.Max(mt => mt.Createdby),
                                       Createdon = grouped.Max(mt => mt.Createdon),
                                       Indicator = grouped.Max(mt => mt.Indicator),
                                       TotalCount = grouped.Count(),
                                       SuccessCount = grouped.Count(mt => mt.Status3 == "S"),
                                       ErrorCount = grouped.Count(mt => mt.Status3 == "E")
                                   }).CountAsync();

                // Check if no data is found
                if (!massRequestedData.Any())
                {
                    return NotFound("MassTransactions Data not found.");
                }
                var updatedData = new List<object>();

                for (int i = 0; i < massRequestedData.Count; i++)
                {
                    string UserIds = massRequestedData[i].Createdby;
                    var UserNames = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserIds));

                    if (UserNames != null)
                    {
                        // Create a new anonymous object with the updated Createdby
                        var updatedItem = new
                        {
                            massRequestedData[i].Requestid,
                            Createdby = UserNames.Username,  // Update with the actual Username
                            massRequestedData[i].Createdon,
                            massRequestedData[i].Indicator,
                            massRequestedData[i].TotalCount,
                            massRequestedData[i].SuccessCount,
                            massRequestedData[i].ErrorCount
                        };

                        updatedData.Add(updatedItem);  // Add updated item to new list
                    }
                }
                var AllData = new { updatedData, count };
                return Ok(AllData);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }



        [HttpGet("XL-Download")]
        public async Task<ActionResult> GetDataAndXlDownload(string RequestedId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            //var massTransactions = await context.MassTransactions.ToListAsync();

            var massTransactions = await context.MassTransactions
                          .Where(mt => mt.Requestid == RequestedId)
                          .ToListAsync();

            for (int i = 0; i < massTransactions.Count; i++)
            {
                string UserId = massTransactions[i].Createdby;
                var UserName = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                if (UserName != null)
                {
                    massTransactions[i].Createdby = UserName.Username; // Replace with the actual Username field from Users table
                                                                       // Replace with the actual Username field from Users table
                }
            }
            // Check if the list is empty
            if (massTransactions == null || massTransactions.Count == 0)
            {
                // Return a NotFound status if the data doesn't exist
                return NotFound("Data not found.");
            }

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet to the package
                var worksheet = package.Workbook.Worksheets.Add("MassTransactions");

                // Add headers to the worksheet (assuming ParentChildMappingList has these properties)
                worksheet.Cells[1, 1].Value = "id";
                worksheet.Cells[1, 2].Value = "gstin";
                worksheet.Cells[1, 3].Value = "Activity";  // Fixed column index
                worksheet.Cells[1, 4].Value = "Createdby";   // Fixed column index
                worksheet.Cells[1, 5].Value = "Createdon";
                worksheet.Cells[1, 6].Value = "status1";
                worksheet.Cells[1, 7].Value = "status2";
                worksheet.Cells[1, 8].Value = "status3";
                //worksheet.Cells[1, 8].Value = "indicator";
                worksheet.Cells[1, 9].Value = "Requestid";
                // Add more columns as needed

                // Loop through the data and populate the worksheet
                for (int i = 0; i < massTransactions.Count; i++)
                {
                    if (massTransactions[i].Status3 == null)
                    {
                        return BadRequest("Please wait, data is processing...");
                    }

                    worksheet.Cells[i + 2, 1].Value = massTransactions[i].Id;
                    worksheet.Cells[i + 2, 2].Value = massTransactions[i].Gstin;
                    worksheet.Cells[i + 2, 3].Value = massTransactions[i].Activity;
                    worksheet.Cells[i + 2, 4].Value = massTransactions[i].Createdby;
                    worksheet.Cells[i + 2, 5].Value = massTransactions[i].Createdon.HasValue
                   ? massTransactions[i].Createdon.Value.ToString("dd/MM/yyyy")
                   : (object)null;
                    worksheet.Cells[i + 2, 6].Value = massTransactions[i].Status1;
                    worksheet.Cells[i + 2, 7].Value = massTransactions[i].Status2;
                    worksheet.Cells[i + 2, 8].Value = massTransactions[i].Status3;
                    worksheet.Cells[i + 2, 9].Value = massTransactions[i].Requestid;
                }

                // Set the content type for Excel file download dfghjklkjhgf
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MassTransactions.xlsx");
            }
        }

    }
}
