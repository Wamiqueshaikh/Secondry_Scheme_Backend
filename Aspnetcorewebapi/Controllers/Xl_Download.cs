using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;

namespace Aspnetcorewebapi.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/ParentChildMappings_Xl_Download")]
    [ApiController]
    public class Xl_Download : ControllerBase
    {
        private readonly Ado_dbContext context;



        public Xl_Download(Ado_dbContext context)
        {
            this.context = context;
        }

        //[HttpGet]
        //public async Task<ActionResult> ParentChildAllData()
        //{
        //    var data = (from a in context.TParentChildMappings select a).ToList();
        //    return Ok(data);
        //}

        [HttpGet]
        public async Task<ActionResult> ParentChildAllData()
        {
            try
            {
                // Fetch data from the database asynchronously
                var data = await context.TParentChildMappings.ToListAsync();
                // Return data with a 200 OK response
                return Ok(data);
            }
            catch (Exception ex)
            {
                // Return a 500 Internal Server Error response with the exception message
                return StatusCode(500, new { message = "An error occurred while retrieving data", details = ex.Message });
            }
        }

        //[HttpGet("SalesData_Xl_Download")]
        //public async Task<ActionResult> shemeSalesDataXl_Download(string SchemeId)
        //{
        //    try
        //    {
        //        string parentFolder = @"D:\Wamique";
        //        string subFolder = "YourDirectory";
        //        string fullPath = Path.Combine(parentFolder, subFolder);

        //        // Check if the directory exists
        //        if (Directory.Exists(fullPath))
        //        {
        //            try
        //            {
        //                List<string> fileNames = new List<string>();
        //                // Get all files in the directory (not including subdirectories)
        //                string[] files = Directory.GetFiles(fullPath);
        //                foreach (var file in files)
        //                {
        //                    // Skip temporary files that start with ~$
        //                    if (Path.GetFileName(file).StartsWith("~$"))
        //                    {
        //                        continue; // Skip this file
        //                    }

        //                    string[] parts = Path.GetFileName(file).Split('_');
        //                    if (parts.Length > 1)
        //                    {
        //                        string fileName = parts[1];
        //                        string[] parts2 = fileName.Split('.');
        //                        if (SchemeId == parts2[0])
        //                        {
        //                            fileNames.Add(file); // Add the full file path
        //                        }
        //                    }
        //                }

        //                if (fileNames.Count == 0)
        //                {
        //                    return Ok(new { message = "No files found" });
        //                }

        //                // Return the list of file names
        //                return Ok(fileNames);
        //            }
        //            catch (Exception ex)
        //            {
        //                // Return a 500 Internal Server Error response with the exception message
        //                return StatusCode(500, new { message = "An error occurred while retrieving data", details = ex.Message });
        //            }
        //        }
        //        else
        //        {
        //            // If directory does not exist, return a message indicating that
        //            return NotFound(new { message = "Directory not found" });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Return a 500 Internal Server Error response with the exception message
        //        return StatusCode(500, new { message = "An unexpected error occurred", details = ex.Message });
        //    }
        //}

    }
}
    