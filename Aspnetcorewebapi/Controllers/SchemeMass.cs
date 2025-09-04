using System.Data.OleDb;
using System.Data;
using System.Diagnostics;
using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using DocumentFormat.OpenXml.InkML;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchemeMass : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;

        public SchemeMass(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }

        [HttpPost("SchemeMass")]
        [RequestSizeLimit(10485760)]
        public async Task<ActionResult> Index(IFormFile postedFile, string UserName)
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
                int ScrequestedId = 1;
                //var result1 = context.SchemeMasses.OrderByDescending(er => er.Sno).FirstOrDefault();
                int totalCount = context.SchemeMasses.Select(s => s.RequestedId).Distinct().Count();
                if (totalCount != null)
                {
                    ScrequestedId = Convert.ToInt32(totalCount);
                    ScrequestedId = ScrequestedId + 1;
                }
                ab = GenerateMassId(ScrequestedId);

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
                            string sqlQuery = "INSERT INTO SchemeMass " +
                           "(RequestedID, SchemeName, SchemeSequence, StartDate, EndDate, " +
                           "LastComparisonStartDate, LastComparisonEndDate, Region, Branch, Customer, Category, SubCategory, " +
                           "Finish, MaterialCode, Type, Unit, Slab1Value1, Slab1Value2, Slab1GrowthPercentage, " +
                           "Slab2Value1, Slab2Value2, Slab2GrowthPercentage, Slab3Value1, Slab3Value2, Slab3GrowthPercentage, " +
                           "Slab4Value1, Slab4Value2, Slab4GrowthPercentage, Slab5Value1, Slab5Value2, Slab5GrowthPercentage, " +
                           "Slab6Value1, Slab6Value2, Slab6GrowthPercentage, Slab7Value1, Slab7Value2, Slab7GrowthPercentage, " +
                           "Slab8Value1, Slab8Value2, Slab8GrowthPercentage, Slab9Value1, Slab9Value2, Slab9GrowthPercentage, " +
                           "Slab10Value1, Slab10Value2, Slab10GrowthPercentage, Slab11Value1, Slab11Value2, Slab11GrowthPercentage, " +
                           "Slab12Value1, Slab12Value2, Slab12GrowthPercentage, Slab13Value1, Slab13Value2, Slab13GrowthPercentage, " +
                           "Slab14Value1, Slab14Value2, Slab14GrowthPercentage, Slab15Value1, Slab15Value2, Slab15GrowthPercentage, " +
                            "CreatedBy, " +
                            "BAType, LockedOn, Point, DealerType,Indicator, Uploadedon) " +
                           "VALUES (@RequestedID, @SchemeName, @SchemeSequence, @StartDate, @EndDate, " +
                           "@LastComparisonStartDate, @LastComparisonEndDate, @Region, @Branch, @Customer, @Category, @SubCategory, " +
                           "@Finish, @MaterialCode, @Type, @Unit, @Slab1Value1, @Slab1Value2, @Slab1GrowthPercentage, " +

                           "@Slab2Value1, @Slab2Value2, @Slab2GrowthPercentage, @Slab3Value1, @Slab3Value2, @Slab3GrowthPercentage, " +
                           "@Slab4Value1, @Slab4Value2, @Slab4GrowthPercentage, @Slab5Value1, @Slab5Value2, @Slab5GrowthPercentage, " +
                           "@Slab6Value1, @Slab6Value2, @Slab6GrowthPercentage, @Slab7Value1, @Slab7Value2, @Slab7GrowthPercentage, " +
                           "@Slab8Value1, @Slab8Value2, @Slab8GrowthPercentage, @Slab9Value1, @Slab9Value2, @Slab9GrowthPercentage, " +
                           "@Slab10Value1, @Slab10Value2, @Slab10GrowthPercentage, @Slab11Value1, @Slab11Value2, @Slab11GrowthPercentage, " +
                           "@Slab12Value1, @Slab12Value2, @Slab12GrowthPercentage, @Slab13Value1, @Slab13Value2, @Slab13GrowthPercentage, " +
                           "@Slab14Value1, @Slab14Value2, @Slab14GrowthPercentage, @Slab15Value1, @Slab15Value2, @Slab15GrowthPercentage, " +
                           "@CreatedBy, " +
                           "@BAType, @LockedOn, @Point, @DealerType, @Indicator, @Uploadedon);";

                           
                            using (SqlCommand cmdSql = new SqlCommand(sqlQuery, connSql))
                            {
                                // Add parameters to the SQL query
                                cmdSql.Parameters.AddWithValue("@RequestedID", ab);
                                cmdSql.Parameters.AddWithValue("@SchemeName", row["SchemeName"]);
                                cmdSql.Parameters.AddWithValue("@SchemeSequence", row["SchemeSequence"]);
                                cmdSql.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(row["ValidFromDate"]));
                                cmdSql.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(row["ValidToDate"]));
                                cmdSql.Parameters.AddWithValue("@LastComparisonStartDate", row["LastComparisonStartDate"] == DBNull.Value ? DBNull.Value : Convert.ToDateTime(row["LastComparisonStartDate"]));
                                cmdSql.Parameters.AddWithValue("@LastComparisonEndDate", row["LastComparisonEndDate"] == DBNull.Value ? DBNull.Value : Convert.ToDateTime(row["LastComparisonEndDate"]));
                                cmdSql.Parameters.AddWithValue("@Region", row["Region"]);
                                cmdSql.Parameters.AddWithValue("@Branch", row["Branch"]);
                                cmdSql.Parameters.AddWithValue("@Customer", row["CustomerNumber"]);
                                cmdSql.Parameters.AddWithValue("@Category", row["Category"]);
                                cmdSql.Parameters.AddWithValue("@SubCategory", row["SubCategory"]);
                                cmdSql.Parameters.AddWithValue("@Finish", row["Finish"]);
                                cmdSql.Parameters.AddWithValue("@MaterialCode", row["MaterialNumber"]);
                                cmdSql.Parameters.AddWithValue("@Type", row["Type"]);
                                cmdSql.Parameters.AddWithValue("@Unit", row["Unit"]);

                                // Manually adding slab values
                                cmdSql.Parameters.AddWithValue("@Slab1Value1", row["Slab1"]);
                                cmdSql.Parameters.AddWithValue("@Slab1Value2", row["Slab1Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab1GrowthPercentage", row["Slab1GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab2Value1", row["Slab2"]);
                                cmdSql.Parameters.AddWithValue("@Slab2Value2", row["Slab2Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab2GrowthPercentage", row["Slab2GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab3Value1", row["Slab3"]);
                                cmdSql.Parameters.AddWithValue("@Slab3Value2", row["Slab3Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab3GrowthPercentage", row["Slab3GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab4Value1", row["Slab4"]);
                                cmdSql.Parameters.AddWithValue("@Slab4Value2", row["Slab4Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab4GrowthPercentage", row["Slab4GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab5Value1", row["Slab5"]);
                                cmdSql.Parameters.AddWithValue("@Slab5Value2", row["Slab5Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab5GrowthPercentage", row["Slab5GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab6Value1", row["Slab6"]);
                                cmdSql.Parameters.AddWithValue("@Slab6Value2", row["Slab6Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab6GrowthPercentage", row["Slab6GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab7Value1", row["Slab7"]);
                                cmdSql.Parameters.AddWithValue("@Slab7Value2", row["Slab7Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab7GrowthPercentage", row["Slab7GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab8Value1", row["Slab8"]);
                                cmdSql.Parameters.AddWithValue("@Slab8Value2", row["Slab8Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab8GrowthPercentage", row["Slab8GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab9Value1", row["Slab9"]);
                                cmdSql.Parameters.AddWithValue("@Slab9Value2", row["Slab9Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab9GrowthPercentage", row["Slab9GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab10Value1", row["Slab10"]);
                                cmdSql.Parameters.AddWithValue("@Slab10Value2", row["Slab10Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab10GrowthPercentage", row["Slab10GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab11Value1", row["Slab11"]);
                                cmdSql.Parameters.AddWithValue("@Slab11Value2", row["Slab11Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab11GrowthPercentage", row["Slab11GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab12Value1", row["Slab12"]);
                                cmdSql.Parameters.AddWithValue("@Slab12Value2", row["Slab12Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab12GrowthPercentage", row["Slab12GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab13Value1", row["Slab13"]);
                                cmdSql.Parameters.AddWithValue("@Slab13Value2", row["Slab13Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab13GrowthPercentage", row["Slab13GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab14Value1", row["Slab14"]);
                                cmdSql.Parameters.AddWithValue("@Slab14Value2", row["Slab14Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab14GrowthPercentage", row["Slab14GrowthPercentage"]);

                                cmdSql.Parameters.AddWithValue("@Slab15Value1", row["Slab15"]);
                                cmdSql.Parameters.AddWithValue("@Slab15Value2", row["Slab15Value2"]);
                                cmdSql.Parameters.AddWithValue("@Slab15GrowthPercentage", row["Slab15GrowthPercentage"]);
                                
                                //for (int i = 1; i <= 15; i++)
                                //{
                                //    cmdSql.Parameters.AddWithValue($"@Slab{i}Value1", row[$"Slab{i}"]);
                                //    cmdSql.Parameters.AddWithValue($"@Slab{i}Value2", row["Rs"]);
                                //    cmdSql.Parameters.AddWithValue($"@Slab{i}GrowthPercentage", row[$"Slab{i}GrowthPercentage"]);
                                //}

                                cmdSql.Parameters.AddWithValue("@CreatedBy", UserName);

                                cmdSql.Parameters.AddWithValue("@BAType", row["BAType"]);
                                cmdSql.Parameters.AddWithValue("@LockedOn", row["LockedOn"] == DBNull.Value ? DBNull.Value : Convert.ToDateTime(row["LockedOn"]));
                                cmdSql.Parameters.AddWithValue("@Point", row["Points"] == DBNull.Value ? DBNull.Value : Convert.ToDecimal(row["Points"]));
                                cmdSql.Parameters.AddWithValue("@DealerType", row["DealerType"]);
                                cmdSql.Parameters.AddWithValue("@Indicator", row["Indicator"]);
                                cmdSql.Parameters.AddWithValue("@Uploadedon", Convert.ToDateTime(TodayDate));
                                //cmdSql.Parameters.AddWithValue("@Distributor", row["Distributor"]);
                                await cmdSql.ExecuteNonQueryAsync();
                            }

                        }
                    }

                    msg = "Data successfully inserted ScRequestedId.'" + ab + "'";
                    await AnotherFunctionAfterInsertion();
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

        private async Task AnotherFunctionAfterInsertion()
        {
            // Perform additional operations here
            await Task.Delay(1000);
            // Simulate async work
            string sqlConnectionString = Configuration.GetConnectionString("dbcs");
            using (var conn = new SqlConnection(sqlConnectionString))
            {
                try
                {
                    //await conn.OpenAsync();
                    await conn.OpenAsync().ConfigureAwait(false);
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
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }


        [HttpGet]
        public string GenerateMassId(int ScrequestedId)
        {
            string ScMassCreation = "ScReq" + ScrequestedId.ToString().PadLeft(7, '0');
            return ScMassCreation;
        }

        [HttpGet("GetData")]

        public async Task<ActionResult> GetAllSchemeData([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 300)
        {
            try
            {
                if (chunkNumber <= 0 || chunkSize <= 0)
                {
                    return BadRequest("Chunk number and chunk size must be greater than zero.");
                }

                int skip = (chunkNumber - 1) * chunkSize;
                // Query to get MassTransactions grouped by RequestId
                var ScmassRequestedData = await (from mt in context.SchemeMasses
                                                 group mt by mt.RequestedId into grouped
                                                 select new
                                                 {
                                                     Requestid = grouped.Key,
                                                     Createdby = grouped.Max(mt => mt.CreatedBy),
                                                     UploadedOn = grouped.Max(mt => mt.UploadedOn),
                                                     Indicator = grouped.Max(mt => mt.Indicator),
                                                     TotalCount = grouped.Count(),
                                                     SuccessCount = grouped.Count(mt => mt.Status3 == "S"),
                                                     ErrorCount = grouped.Count(mt => mt.Status3 == "E")
                                                 }).OrderByDescending(result => result.Requestid)
                                  .Skip(skip)
                                  .Take(chunkSize)
                                  .ToListAsync();
                ScmassRequestedData = ScmassRequestedData
               .OrderByDescending(item => Convert.ToInt32(System.Text.RegularExpressions.Regex.Match(item.Requestid, @"\d+").Value))
              .ToList();
                var count = await (from mt in context.SchemeMasses
                                   group mt by mt.RequestedId into grouped
                                   select new
                                   {
                                       Requestid = grouped.Key,
                                       Createdby = grouped.Max(mt => mt.CreatedBy),
                                       UploadedOn = grouped.Max(mt => mt.UploadedOn),
                                       Indicator = grouped.Max(mt => mt.Indicator),
                                       TotalCount = grouped.Count(),
                                       SuccessCount = grouped.Count(mt => mt.Status3 == "S"),
                                       ErrorCount = grouped.Count(mt => mt.Status3 == "E")
                                   }).CountAsync();

                // Check if no data is found
                if (!ScmassRequestedData.Any())
                {
                    return NotFound("MassTransactions Data not found.");
                }
                var updatedData = new List<object>();

                for (int i = 0; i < ScmassRequestedData.Count; i++)
                {
                    string UserIds = ScmassRequestedData[i].Createdby;
                    var UserNames = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserIds));

                    if (UserNames != null)
                    {
                        // Create a new anonymous object with the updated Createdby
                        var updatedItem = new
                        {
                            ScmassRequestedData[i].Requestid,
                            Createdby = UserNames.Username,  // Update with the actual Username
                            ScmassRequestedData[i].UploadedOn,
                            ScmassRequestedData[i].Indicator,
                            ScmassRequestedData[i].TotalCount,
                            ScmassRequestedData[i].SuccessCount,
                            ScmassRequestedData[i].ErrorCount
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

        [HttpGet("DownLoadExcel")]
        public async Task<ActionResult> GetDataAndExcelDownLoad(string RequestedId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            //var massTransactions = await context.MassTransactions.ToListAsync();

            var SchememassTransactions = await context.SchemeMasses
                          .Where(mt => mt.RequestedId == RequestedId)
                          .ToListAsync();

            for (int i = 0; i < SchememassTransactions.Count; i++)
            {
                string UserId = SchememassTransactions[i].CreatedBy;
                var UserName = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                if (UserName != null)
                {
                    SchememassTransactions[i].CreatedBy = UserName.Username; // Replace with the actual Username field from Users table
                                                                             // Replace with the actual Username field from Users table
                }
            }
            // Check if the list is empty
            if (SchememassTransactions == null || SchememassTransactions.Count == 0)
            {
                // Return a NotFound status if the data doesn't exist
                return NotFound("Data not found.");
            }

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet to the package
                var worksheet = package.Workbook.Worksheets.Add("SchemeMassTransactions");

                // Add headers to the worksheet (assuming ParentChildMappingList has these properties)
                worksheet.Cells[1, 1].Value = "RequestedID";
                worksheet.Cells[1, 2].Value = "SchemeName";
                worksheet.Cells[1, 3].Value = "SchemeSequence";
                worksheet.Cells[1, 4].Value = "StartDate";
                worksheet.Cells[1, 5].Value = "EndDate";
                worksheet.Cells[1, 6].Value = "LastComparisonStartDate";
                worksheet.Cells[1, 7].Value = "LastComparisonEndDate";
                worksheet.Cells[1, 8].Value = "Region";
                worksheet.Cells[1, 9].Value = "Branch";
                worksheet.Cells[1, 10].Value = "Customer";
                worksheet.Cells[1, 11].Value = "Category";
                worksheet.Cells[1, 12].Value = "SubCategory";
                worksheet.Cells[1, 13].Value = "Finish";
                worksheet.Cells[1, 14].Value = "MaterialCode";
                worksheet.Cells[1, 15].Value = "Type";
                worksheet.Cells[1, 16].Value = "Unit";
                worksheet.Cells[1, 17].Value = "Slab1Value1";
                worksheet.Cells[1, 18].Value = "Slab1Value2";
                worksheet.Cells[1, 19].Value = "Slab1GrowthPercentage";
                worksheet.Cells[1, 20].Value = "Slab2Value1";
                worksheet.Cells[1, 21].Value = "Slab2Value2";
                worksheet.Cells[1, 22].Value = "Slab2GrowthPercentage";
                worksheet.Cells[1, 23].Value = "Slab3Value1";
                worksheet.Cells[1, 24].Value = "Slab3Value2";
                worksheet.Cells[1, 25].Value = "Slab3GrowthPercentage";
                worksheet.Cells[1, 26].Value = "Slab4Value1";
                worksheet.Cells[1, 27].Value = "Slab4Value2";
                worksheet.Cells[1, 28].Value = "Slab4GrowthPercentage";
                worksheet.Cells[1, 29].Value = "Slab5Value1";
                worksheet.Cells[1, 30].Value = "Slab5Value2";
                worksheet.Cells[1, 31].Value = "Slab5GrowthPercentage";
                worksheet.Cells[1, 32].Value = "Slab6Value1";
                worksheet.Cells[1, 33].Value = "Slab6Value2";
                worksheet.Cells[1, 34].Value = "Slab6GrowthPercentage";
                worksheet.Cells[1, 35].Value = "Slab7Value1";
                worksheet.Cells[1, 36].Value = "Slab7Value2";
                worksheet.Cells[1, 37].Value = "Slab7GrowthPercentage";
                worksheet.Cells[1, 38].Value = "Slab8Value1";
                worksheet.Cells[1, 39].Value = "Slab8Value2";
                worksheet.Cells[1, 40].Value = "Slab8GrowthPercentage";
                worksheet.Cells[1, 41].Value = "Slab9Value1";
                worksheet.Cells[1, 42].Value = "Slab9Value2";
                worksheet.Cells[1, 43].Value = "Slab9GrowthPercentage";
                worksheet.Cells[1, 44].Value = "Slab10Value1";
                worksheet.Cells[1, 45].Value = "Slab10Value2";
                worksheet.Cells[1, 46].Value = "Slab10GrowthPercentage";
                worksheet.Cells[1, 47].Value = "Slab11Value1";
                worksheet.Cells[1, 48].Value = "Slab11Value2";
                worksheet.Cells[1, 49].Value = "Slab11GrowthPercentage";
                worksheet.Cells[1, 50].Value = "Slab12Value1";
                worksheet.Cells[1, 51].Value = "Slab12Value2";
                worksheet.Cells[1, 52].Value = "Slab12GrowthPercentage";
                worksheet.Cells[1, 53].Value = "Slab13Value1";
                worksheet.Cells[1, 54].Value = "Slab13Value2";
                worksheet.Cells[1, 55].Value = "Slab13GrowthPercentage";
                worksheet.Cells[1, 56].Value = "Slab14Value1";
                worksheet.Cells[1, 57].Value = "Slab14Value2";
                worksheet.Cells[1, 58].Value = "Slab14GrowthPercentage";
                worksheet.Cells[1, 59].Value = "Slab15Value1";
                worksheet.Cells[1, 60].Value = "Slab15Value2";
                worksheet.Cells[1, 61].Value = "Slab15GrowthPercentage";
                worksheet.Cells[1, 62].Value = "CreatedBy";
                worksheet.Cells[1, 63].Value = "BAType";
                worksheet.Cells[1, 64].Value = "LockedOn";
                worksheet.Cells[1, 65].Value = "Point";
                worksheet.Cells[1, 66].Value = "DealerType";
                worksheet.Cells[1, 67].Value = "Indicator";
                worksheet.Cells[1, 68].Value = "Status1";
                worksheet.Cells[1, 69].Value = "Status2";
                worksheet.Cells[1, 70].Value = "Status3";
                worksheet.Cells[1, 71].Value = "Status4";
                //worksheet.Cells[1, 72].Value = "Distributor";

                // Add more columns as needed

                // Loop through the data and populate the worksheet
                for (int i = 0; i < SchememassTransactions.Count; i++)
                {
                    if (SchememassTransactions[i].Status3 == null)
                    {
                        return BadRequest("Please wait, data is processing...");
                    }
                    worksheet.Cells[i + 2, 1].Value = SchememassTransactions[i].RequestedId;
                    worksheet.Cells[i + 2, 2].Value = SchememassTransactions[i].SchemeName;
                    worksheet.Cells[i + 2, 3].Value = SchememassTransactions[i].SchemeSequence;
                    worksheet.Cells[i + 2, 4].Value = SchememassTransactions[i].StartDate.HasValue
                   ? SchememassTransactions[i].StartDate.Value.ToString("dd/MM/yyyy")
                   : (object)null;
                    worksheet.Cells[i + 2, 5].Value = SchememassTransactions[i].EndDate.HasValue ? SchememassTransactions[i].EndDate.Value.ToString("dd/MM/yyyy")
                   : (object)null;
                    worksheet.Cells[i + 2, 6].Value = SchememassTransactions[i].LastComparisonStartDate.HasValue
                   ? SchememassTransactions[i].LastComparisonStartDate.Value.ToString("dd/MM/yyyy")
                   : (object)null; ;
                    worksheet.Cells[i + 2, 7].Value = SchememassTransactions[i].LastComparisonEndDate.HasValue
                   ? SchememassTransactions[i].LastComparisonEndDate.Value.ToString("dd/MM/yyyy")
                   : (object)null; ;
                    worksheet.Cells[i + 2, 8].Value = SchememassTransactions[i].Region;
                    worksheet.Cells[i + 2, 9].Value = SchememassTransactions[i].Branch;
                    worksheet.Cells[i + 2, 10].Value = SchememassTransactions[i].Customer;
                    worksheet.Cells[i + 2, 11].Value = SchememassTransactions[i].Category;
                    worksheet.Cells[i + 2, 12].Value = SchememassTransactions[i].SubCategory;
                    worksheet.Cells[i + 2, 13].Value = SchememassTransactions[i].Finish;
                    worksheet.Cells[i + 2, 14].Value = SchememassTransactions[i].MaterialCode;
                    worksheet.Cells[i + 2, 15].Value = SchememassTransactions[i].Type;
                    worksheet.Cells[i + 2, 16].Value = SchememassTransactions[i].Unit;
                    worksheet.Cells[i + 2, 17].Value = SchememassTransactions[i].Slab1Value1;
                    worksheet.Cells[i + 2, 18].Value = SchememassTransactions[i].Slab1Value2;
                    worksheet.Cells[i + 2, 19].Value = SchememassTransactions[i].Slab1GrowthPercentage;
                    worksheet.Cells[i + 2, 20].Value = SchememassTransactions[i].Slab2Value1;
                    worksheet.Cells[i + 2, 21].Value = SchememassTransactions[i].Slab2Value2;
                    worksheet.Cells[i + 2, 22].Value = SchememassTransactions[i].Slab2GrowthPercentage;
                    worksheet.Cells[i + 2, 23].Value = SchememassTransactions[i].Slab3Value1;
                    worksheet.Cells[i + 2, 24].Value = SchememassTransactions[i].Slab3Value2;
                    worksheet.Cells[i + 2, 25].Value = SchememassTransactions[i].Slab3GrowthPercentage;
                    worksheet.Cells[i + 2, 26].Value = SchememassTransactions[i].Slab4Value1;
                    worksheet.Cells[i + 2, 27].Value = SchememassTransactions[i].Slab4Value2;
                    worksheet.Cells[i + 2, 28].Value = SchememassTransactions[i].Slab4GrowthPercentage;
                    worksheet.Cells[i + 2, 29].Value = SchememassTransactions[i].Slab5Value1;
                    worksheet.Cells[i + 2, 30].Value = SchememassTransactions[i].Slab5Value2;
                    worksheet.Cells[i + 2, 31].Value = SchememassTransactions[i].Slab5GrowthPercentage;
                    worksheet.Cells[i + 2, 32].Value = SchememassTransactions[i].Slab6Value1;
                    worksheet.Cells[i + 2, 33].Value = SchememassTransactions[i].Slab6Value2;
                    worksheet.Cells[i + 2, 34].Value = SchememassTransactions[i].Slab6GrowthPercentage;
                    worksheet.Cells[i + 2, 35].Value = SchememassTransactions[i].Slab7Value1;
                    worksheet.Cells[i + 2, 36].Value = SchememassTransactions[i].Slab7Value2;
                    worksheet.Cells[i + 2, 37].Value = SchememassTransactions[i].Slab7GrowthPercentage;
                    worksheet.Cells[i + 2, 38].Value = SchememassTransactions[i].Slab8Value1;
                    worksheet.Cells[i + 2, 39].Value = SchememassTransactions[i].Slab8Value2;
                    worksheet.Cells[i + 2, 40].Value = SchememassTransactions[i].Slab8GrowthPercentage;
                    worksheet.Cells[i + 2, 41].Value = SchememassTransactions[i].Slab9Value1;
                    worksheet.Cells[i + 2, 42].Value = SchememassTransactions[i].Slab9Value2;
                    worksheet.Cells[i + 2, 43].Value = SchememassTransactions[i].Slab9GrowthPercentage;
                    worksheet.Cells[i + 2, 44].Value = SchememassTransactions[i].Slab10Value1;
                    worksheet.Cells[i + 2, 45].Value = SchememassTransactions[i].Slab10Value2;
                    worksheet.Cells[i + 2, 46].Value = SchememassTransactions[i].Slab10GrowthPercentage;
                    worksheet.Cells[i + 2, 47].Value = SchememassTransactions[i].Slab11Value1;
                    worksheet.Cells[i + 2, 48].Value = SchememassTransactions[i].Slab11Value2;
                    worksheet.Cells[i + 2, 49].Value = SchememassTransactions[i].Slab11GrowthPercentage;
                    worksheet.Cells[i + 2, 50].Value = SchememassTransactions[i].Slab12Value1;
                    worksheet.Cells[i + 2, 51].Value = SchememassTransactions[i].Slab12Value2;
                    worksheet.Cells[i + 2, 52].Value = SchememassTransactions[i].Slab12GrowthPercentage;
                    worksheet.Cells[i + 2, 53].Value = SchememassTransactions[i].Slab13Value1;
                    worksheet.Cells[i + 2, 54].Value = SchememassTransactions[i].Slab13Value2;
                    worksheet.Cells[i + 2, 55].Value = SchememassTransactions[i].Slab13GrowthPercentage;
                    worksheet.Cells[i + 2, 56].Value = SchememassTransactions[i].Slab14Value1;
                    worksheet.Cells[i + 2, 57].Value = SchememassTransactions[i].Slab14Value2;
                    worksheet.Cells[i + 2, 58].Value = SchememassTransactions[i].Slab14GrowthPercentage;
                    worksheet.Cells[i + 2, 59].Value = SchememassTransactions[i].Slab15Value1;
                    worksheet.Cells[i + 2, 60].Value = SchememassTransactions[i].Slab15Value2;
                    worksheet.Cells[i + 2, 61].Value = SchememassTransactions[i].Slab15GrowthPercentage;
                    worksheet.Cells[i + 2, 62].Value = SchememassTransactions[i].CreatedBy;
                    worksheet.Cells[i + 2, 63].Value = SchememassTransactions[i].Batype;
                    worksheet.Cells[i + 2, 64].Value = SchememassTransactions[i].LockedOn.HasValue
                   ? SchememassTransactions[i].LockedOn.Value.ToString("dd/MM/yyyy")
                   : (object)null; ;
                    worksheet.Cells[i + 2, 65].Value = SchememassTransactions[i].Point;
                    worksheet.Cells[i + 2, 66].Value = SchememassTransactions[i].DealerType;
                    worksheet.Cells[i + 2, 67].Value = SchememassTransactions[i].Indicator;
                    worksheet.Cells[i + 2, 68].Value = SchememassTransactions[i].Status1;
                    worksheet.Cells[i + 2, 69].Value = SchememassTransactions[i].Status2;
                    worksheet.Cells[i + 2, 70].Value = SchememassTransactions[i].Status3;
                    worksheet.Cells[i + 2, 71].Value = SchememassTransactions[i].Status4;
                    //worksheet.Cells[i + 2, 72].Value = SchememassTransactions[i].Distributor;
                }


                // Set the content type for Excel file download
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MassTransactions.xlsx");
            }
        }


        [HttpGet("HighestSchemeSequence")]
        public async Task<ActionResult> GetHighestSchemeSequence()
        {
            try
            {
                // Fetch the list of HighestSchemeSequence asynchronously
                var highestSchemeSequence = context.SchemeMasters.Max(s => s.SchemeSequence);
                // Check if the list is empty
                if (highestSchemeSequence == null)
                {
                    return NotFound("SchemeSequence Data not found.");
                }
                return Ok(highestSchemeSequence);
            }
            catch (Exception ex)
            {
                // Return a bad request in case of any exception
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }
    }

}
