using Aspnetcorewebapi.Models;
using System.Data.OleDb;
using System.Data;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using DocumentFormat.OpenXml.EMMA;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PointBooster : ControllerBase
    {
        //SqlParameter param1 = null;
        //PointBooster PB = null;
        SQLHelper PB = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        //public static IConfiguration Configuration;
        public IConfiguration? Configuration;
        //public SqlConnection? conn;


        public PointBooster(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;
            //string conString = Configuration.GetConnectionString("dbcs");
            //conn = new SqlConnection(conString);
            //Configuration = configuration;
        }

        [HttpPost("XlUploadPoint")]
        public async Task<ActionResult> Index(IFormFile postedFile, string username)
        {
            string msg = string.Empty;
            string msg1 = string.Empty;
            DataTable dt = new DataTable();
            try
            {
                if (postedFile == null)
                {
                    msg = "Select file only.";
                }
                else

                {
                    foreach (Process clsProcess in Process.GetProcesses())
                    {
                        if (clsProcess.ProcessName.Equals("EXCEL"))
                        {
                            clsProcess.Kill();
                            break;
                        }
                    }

                    string FileName = ((Microsoft.AspNetCore.Http.FormFile)postedFile).FileName;

                    string _templatePath = Path.Combine(_hostingEnvironment.ContentRootPath + "Template\\");//, "Template", "PointTemplate.xlsx");
                    string pathFile = Path.Combine(_templatePath + FileName);
                    string ext = Path.GetExtension(pathFile);
                    if (ext != ".xlsx")
                    {
                        msg = "Select xlsx file only.";
                    }
                    else
                    {
                        if (_templatePath != null)
                        {
                            //Create a Folder.
                            //tring path = Path.Combine(this.Environment.WebRootPath, "Uploads");
                            if (!Directory.Exists(_hostingEnvironment.ContentRootPath + "Template"))
                            {
                                Directory.CreateDirectory(_templatePath);
                            }

                            //Save the uploaded Excel file.
                            string fileName = Path.GetFileName(Path.GetFileName(pathFile));
                            string filePath = pathFile;// Path.Combine(_templatePath, fileName);
                            using (FileStream stream = new FileStream(filePath, FileMode.Create))
                            {
                                postedFile.CopyTo(stream);
                            }
                        }
                        string conString = Configuration.GetConnectionString("Exceldbcs");
                        conString = string.Format(conString, pathFile);

                        // Establish connection to Excel file
                        OleDbConnection connExcel = new OleDbConnection(conString);
                        connExcel.Open();

                        OleDbCommand cmdExcel = new OleDbCommand();
                        OleDbDataAdapter odaExcel = new OleDbDataAdapter();

                        cmdExcel.Connection = connExcel;

                        // Get the name of the first sheet
                        DataTable dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                        connExcel.Close();
                        // Read data from the first sheet
                        cmdExcel.CommandText = "SELECT * FROM [" + sheetName + "]";
                        odaExcel.SelectCommand = cmdExcel;

                        // Fill data into DataTable
                        odaExcel.Fill(dt);
                        var list = new List<Dictionary<string, object>>();
                        foreach (DataRow row in dt.Rows)
                        {
                            var dict = new Dictionary<string, object>();

                            foreach (DataColumn column in dt.Columns)
                            {
                                dict[column.ColumnName] = row[column];
                            }

                            list.Add(dict);
                        }
                        foreach (var data in list)
                        {
                            if (data.ContainsKey("SchemeSequence"))
                            {

                                var Sequence = data["SchemeSequence"];
                                var StartDate = data["StartDate"];

                                if (Sequence != null)
                                {
                                    //var result = await (from a in context.SchemeMasters
                                    //                    where a.SchemeSequence == Convert.ToInt32(Sequence)
                                    //                    select a).ToListAsync();
                                    var result = await (from a in context.SchemeMasters
                                                        where a.SchemeSequence == Convert.ToInt32(Sequence) && a.AdhocStatus == null
                                                        select a).ToListAsync();
                                    if (result.Count == 0)
                                    {
                                        //msg = "Upload Scheme master without upload scheme master Point Booster Not Update ";
                                        return Ok("Upload Scheme master without upload scheme master Point Booster Not Update");
                                    }
                                    if (StartDate != null)
                                    {
                                        DateTime startDateTime;
                                        if (DateTime.TryParse(StartDate.ToString(), out startDateTime))
                                        {
                                            var formattedStartDate = startDateTime.ToString("yyyy/MM/dd");
                                            var oneDayBefore = startDateTime.AddDays(-1);

                                            foreach (var record in result)
                                            {
                                                record.EndDate = oneDayBefore;
                                                context.SchemeMasters.Update(record);

                                            }
                                            await context.SaveChangesAsync();
                                        }
                                    }

                                }
                            }

                        }
                        PB = new SQLHelper(Configuration, context);
                        msg = await PB.DataFillDataTable(username, pathFile);
                    }
                }
            }

            catch (Exception ex)
            {
                return BadRequest("Error occured");

            }
            return Ok(msg);
        }

        //[HttpGet("XlUploadPoin")]


    }

}
