using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using DocumentFormat.OpenXml.InkML;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchemeExlUploadController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public SchemeExlUploadController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }

        [HttpPost]
        [RequestSizeLimit(10485760)]
        public async Task<ActionResult> Index(IFormFile postedFile, string username)
        {
            string msg = string.Empty;
            int checkvalue = 1;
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
                        // string userName = "sunil";
                        sh = new SQLHelper(Configuration);
                        msg = await sh.FillDataTable(username, pathFile);
                    }
                    ////if(checkvalue == 5)

                    //msg = "Data uploaded successfully.";  // Assign value if msg is null or empty
                }

            }
            catch (Exception ex)
            {
                //return Ok("SchemeSequence value is empty.");
                return BadRequest($"Error occurred: {ex.Message}");
                //return BadRequest("Error occured");
                //msg = "Error occured";

            }
            return Ok(msg);
        }


    }
}
