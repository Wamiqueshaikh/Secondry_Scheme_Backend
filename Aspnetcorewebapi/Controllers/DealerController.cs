
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Aspnetcorewebapi.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data.OleDb;
using System.Data;
using System.Diagnostics;


namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DealerController : Controller
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly DealerDbContext _context;
        public IConfiguration? Configuration;
        public DealerController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, DealerDbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            _context = context;
            Configuration = configuration;
        }

        // GET: api/Dealer
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Dealer>>> GetDealers([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 100)
        {
            
            if (chunkNumber <= 0 || chunkSize <= 0)
            {
                return BadRequest("Chunk number and chunk size must be greater than zero.");
            }

           
            int skip = (chunkNumber - 1) * chunkSize;

            var totalCount = await _context.Dealers
                                .Where(d => d.BA_Type == "Retail")  // Filter by BA_Type
                                .CountAsync();  // Get the total count of matching records

            // Get the paginated dealers list
            var dealers = await _context.Dealers
                                        .Where(d => d.BA_Type == "Retail")  // Filter by BA_Type
                                        .OrderBy(d => d.BA_GSTIN)  // Order by BA_GSTIN (for consistency)
                                        .Skip(skip)  // Skip the records already retrieved (pagination)
                                        .Take(chunkSize)  // Take the required number of records (pagination)
                                        .ToListAsync();  // Execute the query and return the results as a list

            if (!dealers.Any())
            {
                return NotFound($"No dealers found for chunk number {chunkNumber}.");
            }
            var data = new { totalCount, dealers };
            return Ok(data);
        }

        // GET: api/Dealer/{id}
        [HttpGet("{BA_GSTIN}")]
        public async Task<ActionResult<Dealer>> GetDealer(string BA_GSTIN)
        {
            var dealer = await _context.Dealers.FindAsync(BA_GSTIN);

            if (dealer == null)
            {
                return NotFound();
            }

            return dealer;
        }
        [HttpPut("{BA_GSTIN}")]
        public async Task<IActionResult> UpdateDealer(string BA_GSTIN, [FromBody] DealerUpdate updatedDealer)
        {
            var dealer = await _context.Dealers.FirstOrDefaultAsync(d => d.BA_GSTIN == BA_GSTIN);

            // Return 404 if the dealer is not found
            if (dealer == null)
            {
                return NotFound($"Dealer with BA_GSTIN {BA_GSTIN} not found.");
            }

            // Update fields
            dealer.Branch_Code = updatedDealer.Branch_Code;
            dealer.Dealer_Type = updatedDealer.Dealer_Type;

            // Save changes to the database
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, "An error occurred while updating the dealer.");
            }


            return Ok(dealer); // Return 204 No Content on successful update

        }

        [HttpPost("AddNewDealer")]
        public async Task<ActionResult> InserDealer([FromBody] Dealer dealer)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Dealers.Add(dealer);
                    await _context.SaveChangesAsync();
                    //return Ok("Dealer Data Insert Successfully");
                }
            }
            catch (DbUpdateException ex)
            {
                // Log the error (uncomment ex variable name and write a log.)
                ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists, see your system administrator.");
            }
            return Ok("Dealer Data Insert Successfully");
        }

        [HttpGet("Dealer_Xl_Download")]
        public async Task<ActionResult> Dealer_Xl_Download()
        {
            try
            {
                    var fileName = "DealerList.xlsx";  // Name of the Excel file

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


                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("SchemeMaster");
                        var data = _context.Dealers.ToList(); // Ensure this fetches all necessary data

                        // Define the header row with the specified columns
                        string[] headers = new string[] {
            "BA_GSTIN", "BA_Name", "Branch_Code", "BA_Type", "Dealer_Type", "BA_Region"
            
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
                            worksheet.Cell(i + 2, 1).Value = item.BA_GSTIN;
                            worksheet.Cell(i + 2, 2).Value = item.BA_Name;
                            worksheet.Cell(i + 2, 3).Value = item.Branch_Code;
                            worksheet.Cell(i + 2, 4).Value = item.BA_Type;
                            worksheet.Cell(i + 2, 5).Value = item.Dealer_Type;
                            worksheet.Cell(i + 2, 6).Value = item.BA_Region;
                           
                        }

                    workbook.SaveAs(filePath);

                    //using (var stream = new MemoryStream())
                    //{
                    //    workbook.SaveAs(stream);
                    //    var content = stream.ToArray();



                    //    // Return the file as a binary response
                    //    // return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

                    //    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SchemeMaster.xlsx");
                    //}




                    // Save the workbook to the disk


                    // Read the newly created file to return it
                    var content = System.IO.File.ReadAllBytes(filePath);
                        return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

                    }
                
            }
            catch (Exception ex)
            {
                // Return a 500 Internal Server Error response with the exception message
                return StatusCode(500, new { message = "An error occurred while retrieving data", details = ex.Message });
            }
        }


        [HttpPost("InsertDealer")]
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
                            string sqlQuery = "INSERT INTO dealer_list (BA_GSTIN, BA_Name, Branch_Code, BA_Type, Dealer_Type, BA_Region) " +
                                              "VALUES (@BA_GSTIN, @BA_Name, @Branch_Code, @BA_Type, @Dealer_Type, @BA_Region)";

                            using (SqlCommand cmdSql = new SqlCommand(sqlQuery, connSql))
                            {
                                cmdSql.Parameters.AddWithValue("@BA_GSTIN", row["BA_GSTIN"]);
                                cmdSql.Parameters.AddWithValue("@BA_Name", row["BA_Name"]);
                                cmdSql.Parameters.AddWithValue("@Branch_Code", row["Branch_Code"]);
                                cmdSql.Parameters.AddWithValue("@BA_Type", row["BA_Type"]);
                                cmdSql.Parameters.AddWithValue("@Dealer_Type", row["Dealer_Type"]);
                                cmdSql.Parameters.AddWithValue("@BA_Region", row["BA_Region"]);
                                
                                

                                await cmdSql.ExecuteNonQueryAsync();
                            }
                        }
                    }

                    msg = "Data successfully inserted.";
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

    }
}