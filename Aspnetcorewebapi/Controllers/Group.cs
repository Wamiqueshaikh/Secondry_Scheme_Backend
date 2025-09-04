using Aspnetcorewebapi.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Group : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;

        public Group(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }

        [HttpGet]
        public async Task<ActionResult<List<Groupedtable>>> GeTGroupTableData([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 100)
        {
            if (chunkNumber <= 0 || chunkSize <= 0)
            {
                return BadRequest("Chunk number and chunk size must be greater than zero.");
            }

            // Calculate how many records to skip based on the chunk number
            int skip = (chunkNumber - 1) * chunkSize;
            // Fetch the list asynchronously and order by 'SchemeId' in descending order
            var group = await context.Groupedtables
                                     .OrderByDescending(g => g.SchemeId)
                                     .Skip(skip)  // Skip the records already retrieved (pagination)
                                      .Take(chunkSize)// Assuming 'SchemeId' is the column you want to order by
                                      .Select(item => new
                                      {
                                          item.SchemeId,
                                          item.Customer,
                                          item.NetQty,
                                          item.NetAmount,
                                          item.PointsSamebranch,
                                          item.PointsAllbranch,
                                          item.QtnQty,
                                          item.BaName,
                                          item.SlabachievedAb,
                                          item.SlabachievedSb,
                                          item.BaRegion,
                                          item.SchemeName,
                                          item.SchemeSequence,
                                          item.PayoutachievedAb,
                                          item.PayoutachievedSb,
                                          item.PayoutamountSb,
                                          item.PayoutamountAb,
                                          item.BranchCode,
                                          item.BaType,
                                          item.DealerType,
                                          //item.QtnPoints,
                                          QtnPoints = (decimal)item.QtnPoints,
                                          Status = context.SchemeMasters
                                              .Where(s => s.SchemeId == item.SchemeId)
                                              .Select(s => s.Status)
                                              .FirstOrDefault()  // Add Status dynamically based on SchemeId
                                      })
                          .ToListAsync();
            foreach (var item in group)
            {
                var schememaster = await context.SchemeMasters
                                .Where(a => a.SchemeId == item.SchemeId) // Your condition
                                .Select(a => a.Status) // Replace SchemeName with the column you want
                                .ToListAsync();
            }
            var groupTotal = await context.Groupedtables.CountAsync();

            // Check if the list is empty
            if (group == null || group.Count == 0)
            {
                // Return a NotFound status if the data doesn't exist
                //return NotFound("Groupedtable Data not found.");
                return Ok(new object[0]);
            }

            var data = new { groupTotal, group };
            // Return an Ok response with the data
            return Ok(data);
        }

        //[HttpPost]

        //[HttpGet("Xl_DownLoad")]
        //public IActionResult DownloadExcelFile(string SchemeId, string Customer)
        //{
        //    try
        //    {
        //        string parentFolder = @"D:\Secondary_Scheme_Excel_Data";
        //        //string subFolder = "YourDirectory";
        //        string fullPath = Path.Combine(parentFolder);

        //        // Check if directory exists
        //        if (!Directory.Exists(fullPath))
        //        {
        //            return NotFound(new { message = "Directory not found" });
        //        }

        //        // Search for the file based on SchemeId and Customer 
        //        string[] files = Directory.GetFiles(fullPath);
        //        string matchedFile = files.FirstOrDefault(file =>
        //        {
        //            string fileName = Path.GetFileName(file);  // Get the file name with extension

        //            // Check if the filename contains "SalesData_"
        //            if (fileName.StartsWith("SalesData_"))
        //            {
        //                // Remove the "SalesData_" prefix and the extension
        //                string nameWithoutPrefix = fileName.Substring("SalesData_".Length);
        //                string nameWithoutExtension = Path.GetFileNameWithoutExtension(nameWithoutPrefix);

        //                // Remove the parentheses around SchemeId and Customer
        //                if (nameWithoutExtension.StartsWith("(") && nameWithoutExtension.EndsWith(")"))
        //                {
        //                    string innerContent = nameWithoutExtension.Substring(1, nameWithoutExtension.Length - 2);
        //                    string[] parts = innerContent.Split(',');

        //                    if (parts.Length == 2)
        //                    {
        //                        string schemeId = parts[0].Trim();    // Get SchemeId
        //                        string customer = parts[1].Trim();    // Get Customer

        //                        // Compare SchemeId with your input
        //                        return SchemeId == schemeId && Customer == customer;
        //                    }
        //                }
        //            }
        //            return false;
        //        });

        //        if (matchedFile == null)
        //        {
        //            return NotFound(new { message = "File not found" });
        //        }

        //        // Read the file as bytes
        //        var fileBytes = System.IO.File.ReadAllBytes(matchedFile);
        //        var fileName = Path.GetFileName(matchedFile);

        //        // Return the file as a binary response
        //        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "An error occurred", details = ex.Message });
        //    }
        //}

        //[HttpPost("Xl_DownLoad")]
        [HttpGet("Xl_DownLoad")]

        public IActionResult DownloadExcelFile(string SchemeId, string Customer)
        {
            try
            {
                string parentFolder = @"D:\Secondary_Scheme_Excel_Data";

                // Check if directory exists
                if (!Directory.Exists(parentFolder))
                {
                    return NotFound(new { message = "Directory not found" });
                }

                // Search for the file based on SchemeId
                string[] files = Directory.GetFiles(parentFolder);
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
                byte[] fileBytes = System.IO.File.ReadAllBytes(matchedFile);
                string fileName = Path.GetFileName(matchedFile);

                // Return the file as a binary response
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }



        [HttpGet("Grouped_Xl_Download")]
        public async Task<ActionResult> Grouped_Xl_Download()
        {
            try
            {


                var fileName = "GroupedTable.xlsx";  // Name of the Excel file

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
                    var worksheet = workbook.Worksheets.Add("GroupedTable");
                    var data = context.Groupedtables.ToList(); // Ensure this fetches all necessary data

                    // Define the header row with the specified columns
                    string[] headers = new string[] {
            "SchemeId", "Customer", "NetQty", "NetAmount", "PointsSamebranch", "PointsAllbranch" , "QtnQty",
            "QtnPoints" ,"SlabachievedSb" , "SlabachievedAb" ,"PayoutachievedSb" ,"PayoutachievedAb","PayoutamountSb","PayoutamountAb",
            "SchemeName","SchemeSequence","BaName","BranchCode","BaType","DealerType","BaRegion"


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
                        worksheet.Cell(i + 2, 1).Value = item.SchemeId;
                        worksheet.Cell(i + 2, 2).Value = item.Customer;
                        worksheet.Cell(i + 2, 3).Value = item.NetQty;
                        worksheet.Cell(i + 2, 4).Value = item.NetAmount;
                        worksheet.Cell(i + 2, 5).Value = item.PointsSamebranch;
                        worksheet.Cell(i + 2, 6).Value = item.PointsAllbranch;
                        worksheet.Cell(i + 2, 7).Value = item.QtnQty;
                        worksheet.Cell(i + 2, 8).Value = item.QtnPoints;
                        worksheet.Cell(i + 2, 9).Value = item.SlabachievedSb;
                        worksheet.Cell(i + 2, 10).Value = item.SlabachievedAb;
                        worksheet.Cell(i + 2, 11).Value = item.PayoutachievedSb;
                        worksheet.Cell(i + 2, 12).Value = item.PayoutachievedAb;
                        worksheet.Cell(i + 2, 13).Value = item.PayoutamountSb;
                        worksheet.Cell(i + 2, 14).Value = item.PayoutamountAb;
                        worksheet.Cell(i + 2, 15).Value = item.SchemeName;
                        worksheet.Cell(i + 2, 16).Value = item.SchemeSequence;
                        worksheet.Cell(i + 2, 17).Value = item.BaName;
                        worksheet.Cell(i + 2, 18).Value = item.BranchCode;
                        worksheet.Cell(i + 2, 19).Value = item.BaType;
                        worksheet.Cell(i + 2, 20).Value = item.DealerType;
                        worksheet.Cell(i + 2, 21).Value = item.BaRegion;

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
    }
}
