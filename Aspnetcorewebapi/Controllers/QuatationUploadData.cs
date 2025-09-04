using System.Data;
using System.Diagnostics;
using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuatationUploadData : ControllerBase
    {
        SQLHelper QuatationDb = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;

     public QuatationUploadData(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;
        }

        [HttpPost]
        public async Task<ActionResult> Index(IFormFile postedFile)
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

                    string _templatePath = Path.Combine(_hostingEnvironment.ContentRootPath + "Template\\");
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
                            if (!Directory.Exists(_hostingEnvironment.ContentRootPath + "Template"))
                            {
                                Directory.CreateDirectory(_templatePath);
                            }
                            string fileName = Path.GetFileName(Path.GetFileName(pathFile));
                            string filePath = pathFile;
                            using (FileStream stream = new FileStream(filePath, FileMode.Create))
                            {
                                postedFile.CopyTo(stream);
                            }


                        }
                        // string userName = "sunil";
                        QuatationDb = new SQLHelper(Configuration);

                        msg = await QuatationDb.QuatationData(pathFile);
                    }
                }

            }
            catch (Exception ex)
            {
                return BadRequest("Error occured");

            }
            return Ok(msg);
        }


    }
}


