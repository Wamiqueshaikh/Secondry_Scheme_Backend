using System.Data.OleDb;
using System.Data;
using System.Diagnostics;
using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadSchemeApprovalData : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;

        public UploadSchemeApprovalData(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }

        [HttpPost("XlUploadAndInsertData")]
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
                            string sqlQuery = "INSERT INTO SecoundryAssets (SchemeId, MatrixId, ApprovalStatus, UserId,CurrentLevel,CreatedOn) " +
                                              "VALUES (@SchemeId, @MatrixId, @ApprovalStatus, @UserId,@CurrentLevel, @CreatedOn)";

                            using (SqlCommand cmdSql = new SqlCommand(sqlQuery, connSql))
                            {
                                // Add parameters to the SQL query
                                cmdSql.Parameters.AddWithValue("@SchemeId", row["SchemeId"]);
                                cmdSql.Parameters.AddWithValue("@MatrixId", row["MatrixId"]);
                                cmdSql.Parameters.AddWithValue("@ApprovalStatus", row["ApprovalStatus"]);
                                //cmdSql.Parameters.AddWithValue("@UserId", row["CreatedBy"]);
                                cmdSql.Parameters.AddWithValue("@UserId", UserName);
                                cmdSql.Parameters.AddWithValue("@CurrentLevel", row["ApproverLevel"]);
                                cmdSql.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                                //cmdSql.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                                // Add more parameters based on your columns

                                await cmdSql.ExecuteNonQueryAsync();
                            }
                        }
                    }

                    msg = "Data successfully inserted into the database.";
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
