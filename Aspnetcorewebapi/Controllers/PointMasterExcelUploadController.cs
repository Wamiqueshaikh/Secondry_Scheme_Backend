using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PointMasterExcelUploadController : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public PointMasterExcelUploadController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpGet]
        public string Index()
        {
            return "ok";
        }
            [HttpPost]
        public string Index(IFormFile postedFile)
        {
            DataTable dt = new DataTable();
           // string userbName = HttpContext.Session.GetString("Username");
            string msg = "";
            try
            {
                if (postedFile == null)
                {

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
                    //string ext = Path.GetExtension(pathFile);
                    //if (ext != ".xlsx")
                    //{
                    //    ViewBag.SuccessMessage = "Select xlsx file only.";
                    //}
                    //else
                    //{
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

                            //Read the connection string for the Excel file.
                            string conString = Configuration.GetConnectionString("Exceldbcs");

                            conString = string.Format(conString, filePath);
                            OleDbConnection connExcel = new OleDbConnection(conString);
                            connExcel.Open();
                            OleDbCommand cmdExcel = new OleDbCommand();
                            OleDbDataAdapter odaExcel = new OleDbDataAdapter();
                            cmdExcel.Connection = connExcel;
                            //Get the name of First Sheet.
                            DataTable dtExcelSchema;
                            dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                            string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                            connExcel.Close();
                            //Read Data from First Sheet.
                            cmdExcel.CommandText = "SELECT * From [" + sheetName + "]";
                            odaExcel.SelectCommand = cmdExcel;
                            odaExcel.Fill(dt);

                        }
                        SQLHelper sh = new SQLHelper(Configuration);
                        sh.ExcelUpload(dt, "@typePoints", "dbo.typ_Points");
                   // }
                    msg = "Data uploaded successfully.";

                }

            }
            catch (Exception ex)
            {
                msg = "Error occured";
            }

            return msg;
        }
    }
}
