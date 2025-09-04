using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesData_Xl_Download : ControllerBase
    {
        [HttpGet]
        public IActionResult DownloadExcelFile(string SchemeId)
        {
            try
            {
                string parentFolder = @"D:\sales_data";
                string subFolder = "rohit";
                string fullPath = Path.Combine(parentFolder, subFolder);

                // Check if directory exists
                if (!Directory.Exists(fullPath))
                {
                    return NotFound(new { message = "Directory not found" });
                }

                // Search for the file based on SchemeId
                string[] files = Directory.GetFiles(fullPath);
                string matchedFile = files.FirstOrDefault(file =>
                {
                    string[] parts = Path.GetFileName(file).Split('_');
                    if (parts.Length > 1)
                    {
                        string fileName = parts[1];
                        string[] parts2 = fileName.Split('.');
                        return SchemeId == parts2[0];
                    }
                    return false;
                });

                if (matchedFile == null)
                {
                    return NotFound(new { message = "File not found" });
                }

                // Read the file as bytes
                var fileBytes = System.IO.File.ReadAllBytes(matchedFile);
                var fileName = Path.GetFileName(matchedFile);

                // Return the file as a binary response
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }
    }
}
