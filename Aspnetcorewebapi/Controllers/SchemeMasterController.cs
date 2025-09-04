using Aspnetcorewebapi.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging;
using System.IO;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchemeMasterController : ControllerBase
    {
        private readonly Ado_dbContext context;

        public SchemeMasterController(Ado_dbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<SchemeMaster>>> GetSchemeMaster([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 200)
        {
            if (chunkNumber <= 0 || chunkSize <= 0)
            {
                return BadRequest("Chunk number and chunk size must be greater than zero.");
            }

            int skip = (chunkNumber - 1) * chunkSize;


            var totalCount = await context.SchemeMasters.CountAsync();

            var data = await context.SchemeMasters.OrderByDescending(i => i.Id)
                       .Skip(skip)  // Skip the records already retrieved (pagination)
                        .Take(chunkSize)
                         .ToListAsync();

            if (!data.Any())
            {
                return NotFound($"No Scheme Data found for chunk number {chunkNumber}.");
            }

            var Total = new { data, totalCount };
            return Ok(Total);
        }

        [HttpGet("CloseScheme")]
        public async Task<ActionResult<List<SchemeMaster>>> CloseApiClose(string SchemeId)
        {
            try
            {
                var data = (from a in context.SchemeMasters where a.SchemeId == SchemeId select a).ToList();

                if (data.Count == 0)
                {
                    return NotFound(new { message = "Scheme not found." });
                }

                bool anyUpdated = false;

                foreach (var ab in data)
                {
                    if (ab.Status == null || ab.Status == 0) // Check if Status is either null or 0
                    {
                        ab.Status = 1; // Update Status to "1"
                        ab.ClosingDate = DateTime.Now;
                        context.Entry(ab).State = EntityState.Modified;
                        anyUpdated = true;
                    }
                }

                if (anyUpdated)
                {
                    await context.SaveChangesAsync(); // Save changes only if there were updates
                    return Ok(new { message = "Scheme closed successfully." });
                }

                return BadRequest(new { message = "Scheme is already closed or has an invalid status." });
            }
            catch (Exception ex)
            {
                // Log the exception (optional: you can use a logging framework)
                return StatusCode(500, new { message = "An error occurred while processing the request.", details = ex.Message });
            }
        }




        [HttpGet("{Id}")]
        public async Task<ActionResult<SchemeMaster>> GetSchemeMasterById(int Id)
        {
            var schemeMasters = await context.SchemeMasters.FindAsync(Id);
            if (schemeMasters == null)
            {
                return NotFound();
            }
            return schemeMasters;
        }

        [HttpPost]
        public async Task<ActionResult<SchemeMaster>> CreateSchemeMaster(SchemeMaster schemeMaster)
        {
            await context.SchemeMasters.AddAsync(schemeMaster);
            await context.SaveChangesAsync();
            return Ok(schemeMaster);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SchemeMaster>> UpdateSchemeMaster(int id, SchemeMaster schemeMaster)
        {
            if (id != schemeMaster.Id)
            {
                return BadRequest();
            }
            context.Entry(schemeMaster).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok(schemeMaster);
        }

        [HttpGet("ApprovalSchemeList")]
        //public async Task<ActionResult<SchemeMaster>> ChekApprovedOrNot(string UserId)
        //{
        //    var result = (from approval in context.ApprovalMasters
        //                  where approval.Type == "S"
        //                  select approval).ToList();
        //    foreach (var a in result)
        //    {
        //        var matchingLevels = new List<string>();
        //        // Check if UserId matches all levels
        //        if (a.Level1 == UserId) matchingLevels.Add("Level1");
        //        if (a.Level2 == UserId) matchingLevels.Add("Level2");
        //        if (a.Level3 == UserId) matchingLevels.Add("Level3");
        //        if (a.Level4 == UserId) matchingLevels.Add("Level4");
        //        if (a.Level5 == UserId) matchingLevels.Add("Level5");
        //        if (a.Level6 == UserId) matchingLevels.Add("Level6");
        //        if (a.Level7 == UserId) matchingLevels.Add("Level7");
        //        if (a.Level8 == UserId) matchingLevels.Add("Level8");
        //        if (a.Level9 == UserId) matchingLevels.Add("Level9");
        //        if (a.Level10 == UserId) matchingLevels.Add("Level10");
        //        if (matchingLevels.Any())
        //        {
        //            for (int i = 0; i < matchingLevels.Count; i++)
        //            {
        //                var currentLevel = matchingLevels[i];

        //                if (currentLevel == "Level1")
        //                {
        //                    var L1 = "L1";
        //                    var data = (from b in context.SchemeMasters where b.ApproverLevel == L1 select b).ToList();
        //                }
        //                if (currentLevel == "Level2")
        //                {
        //                    var L1 = "L1";
        //                    var data = (from b in context.SchemeMasters where b.ApproverLevel == L1 select b).ToList();
        //                }
        //                if (currentLevel == "Level3")
        //                {
        //                    var L2 = "L2";
        //                    var data = (from b in context.SchemeMasters where b.ApproverLevel == L2 select b).ToList();
        //                }
        //                if (currentLevel == "Level4")
        //                {
        //                    var L3 = "L3";
        //                    var data = (from b in context.SchemeMasters where b.ApproverLevel == L3 select b).ToList();
        //                }
        //                if (currentLevel == "Level5")
        //                {
        //                    var L4 = "L4";
        //                    var data = (from b in context.SchemeMasters where b.ApproverLevel == L4 select b).ToList();
        //                }
        //                if (currentLevel == "Level6")
        //                {
        //                    var L5 = "L5";
        //                    var data = (from b in context.SchemeMasters where b.ApproverLevel == L5 select b).ToList();
        //                }
        //                if (currentLevel == "Level7")
        //                {
        //                    var L6 = "L6";
        //                    var data = (from b in context.SchemeMasters where b.ApproverLevel == L6 select b).ToList();
        //                }
        //                if (currentLevel == "Level8")
        //                {
        //                    var L7 = "L7";
        //                    var data = (from b in context.SchemeMasters where b.ApproverLevel == L7 select b).ToList();
        //                }
        //                if (currentLevel == "Level9")
        //                {
        //                    var L8 = "L8";
        //                    var data = (from b in context.SchemeMasters where b.ApproverLevel == L8 select b).ToList();
        //                }
        //                if (currentLevel == "Level10")
        //                {
        //                    var L9 = "L9";
        //                    var data = (from b in context.SchemeMasters where b.ApproverLevel == L9 select b).ToList();
        //                }
        //            }
        //        }
        //    }
        //    return Ok(result);
        //}

        public async Task<ActionResult<SchemeMaster>> ChekApprovedOrNot(string UserId, [FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 300)

        {
            var result = (from approval in context.ApprovalMasters
                          where approval.Type == "S"
                          select approval).ToList();

            // This will hold the data for the levels
            List<SchemeMaster> data = new List<SchemeMaster>();
            int totalCount = 0;

            foreach (var a in result)
            {
                var matchingLevels = new List<string>();

                // Check if UserId matches the levels
                if (a.Level1 == UserId) matchingLevels.Add("Level1");
                if (a.Level2 == UserId) matchingLevels.Add("Level2");
                if (a.Level3 == UserId) matchingLevels.Add("Level3");
                if (a.Level4 == UserId) matchingLevels.Add("Level4");
                if (a.Level5 == UserId) matchingLevels.Add("Level5");
                if (a.Level6 == UserId) matchingLevels.Add("Level6");
                if (a.Level7 == UserId) matchingLevels.Add("Level7");
                if (a.Level8 == UserId) matchingLevels.Add("Level8");
                if (a.Level9 == UserId) matchingLevels.Add("Level9");
                if (a.Level10 == UserId) matchingLevels.Add("Level10");

                // If there are any matching levels
                if (matchingLevels.Any())
                {
                    // Iterate through matching levels
                    foreach (var currentLevel in matchingLevels)
                    {
                        if (currentLevel == "Level1")
                        {

                            // return Ok(new { data = Array.Empty<object>() });
                            //return StatusCode(StatusCodes.Status403Forbidden, new { message = "Data not found for Level1" });
                            if (data == null || !data.Any())
                            {
                                // Return an empty array if no data is found
                                return Ok(new object[0]);
                            }

                            // Return the data if found
                            return Ok(data);
                        }
                        // Define the approver level based on the current level
                        string approverLevel = currentLevel switch
                        {
                            "Level1" => "L1",
                            "Level2" => "L2",
                            "Level3" => "L3",
                            "Level4" => "L4",
                            "Level5" => "L5",
                            "Level6" => "L6",
                            "Level7" => "L7",
                            "Level8" => "L8",
                            "Level9" => "L9",
                            "Level10" => "L10",
                            _ => null
                        };

                        // Fetch data based on the approver level
                        if (approverLevel != null)
                        {
                            string queryLevel = approverLevel switch
                            {
                                "L2" => "L1", // If it's L2, query for L1
                                "L3" => "L2", // If it's L3, query for L2
                                "L4" => "L3", // If it's L4, query for L3
                                "L5" => "L4", // If it's L5, query for L4
                                "L6" => "L5", // If it's L6, query for L5
                                "L7" => "L6", // If it's L7, query for L6
                                "L8" => "L7", // If it's L8, query for L7
                                "L9" => "L8", // If it's L9, query for L8
                                "L10" => "L9", // If it's L10, query for L9
                                _ => approverLevel // For L1, keep it as L1
                            };
                            if (chunkNumber <= 0 || chunkSize <= 0)
                            {
                                return BadRequest("Chunk number and chunk size must be greater than zero.");
                            }

                            int skip = (chunkNumber - 1) * chunkSize;

                            var levelData = (from b in context.SchemeMasters
                                             where b.ApproverLevel == queryLevel
                                             select b)
                                             .Skip(skip)  // Skip the records already retrieved (pagination)
                                             .Take(chunkSize)
                                                .ToList();


                            totalCount = await (from b in context.SchemeMasters
                                                where b.ApproverLevel == queryLevel
                                                select b).CountAsync();

                            // var Total = new { levelData, totalCount };
                            // Add the data to the overall list
                            data.AddRange(levelData);

                        }
                    }
                }
            }

            // Return the populated data

            // Return an appropriate error message if no data was found
            // return Ok("No data found for the provided user and approver levels.");

            if (!data.Any())
            {
                return NotFound("No data found for the provided user and approver levels.");
            }

            var response = new { Data = data, TotalCount = totalCount };
            return Ok(response);
        }


        [HttpGet("ApprovalSalesPayout")]

        public async Task<ActionResult<PayoutHeader>> ChekApprovedOrNotInSalesPayout(string UserId, [FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 100)
        {
            var result = (from approval in context.ApprovalMasters
                          where approval.Type == "P"
                          select approval).ToList();

            // This will hold the data for the levels
            List<PayoutHeader> data = new List<PayoutHeader>();
            int totalCount = 0;

            foreach (var a in result)
            {
                var matchingLevels = new List<string>();

                // Check if UserId matches the levels
                if (a.Level1 == UserId) matchingLevels.Add("Level1");
                if (a.Level2 == UserId) matchingLevels.Add("Level2");
                if (a.Level3 == UserId) matchingLevels.Add("Level3");
                if (a.Level4 == UserId) matchingLevels.Add("Level4");
                if (a.Level5 == UserId) matchingLevels.Add("Level5");
                if (a.Level6 == UserId) matchingLevels.Add("Level6");
                if (a.Level7 == UserId) matchingLevels.Add("Level7");
                if (a.Level8 == UserId) matchingLevels.Add("Level8");
                if (a.Level9 == UserId) matchingLevels.Add("Level9");
                if (a.Level10 == UserId) matchingLevels.Add("Level10");

                // If there are any matching levels
                if (matchingLevels.Any())
                {
                    // Iterate through matching levels
                    foreach (var currentLevel in matchingLevels)
                    {
                        if (currentLevel == "Level1")
                        {
                            // return Ok("Level1 Data Not Found");
                            if (data == null || !data.Any())
                            {
                                // Return an empty array if no data is found
                                return Ok(new object[0]);
                            }

                            // Return the data if found
                            return Ok(data);
                        }

                        // Define the approver level based on the current level
                        string approverLevel = currentLevel switch
                        {
                            "Level1" => "L1",
                            "Level2" => "L2",
                            "Level3" => "L3",
                            "Level4" => "L4",
                            "Level5" => "L5",
                            "Level6" => "L6",
                            "Level7" => "L7",
                            "Level8" => "L8",
                            "Level9" => "L9",
                            "Level10" => "L10",
                            _ => null
                        };

                        // Fetch data based on the approver level
                        if (approverLevel != null)
                        {
                            string queryLevel = approverLevel switch
                            {
                                "L2" => "L1", // If it's L2, query for L1
                                "L3" => "L2", // If it's L3, query for L2
                                "L4" => "L3", // If it's L4, query for L3
                                "L5" => "L4", // If it's L5, query for L4
                                "L6" => "L5", // If it's L6, query for L5
                                "L7" => "L6", // If it's L7, query for L6
                                "L8" => "L7", // If it's L8, query for L7
                                "L9" => "L8", // If it's L9, query for L8
                                "L10" => "L9", // If it's L10, query for L9
                                _ => approverLevel // For L1, keep it as L1
                            };
                            var levelData = (from b in context.PayoutHeaders
                                             where b.ApproverLevel == queryLevel
                                             select b).ToList();

                            //totalCount = await (from b in context.SchemeMasters
                            //                    where b.ApproverLevel == queryLevel
                            //                    select b).CountAsync();

                            totalCount = await (from b in context.PayoutHeaders
                                                where b.ApproverLevel == queryLevel
                                                select b).CountAsync();
                            for (int i = 0; i < levelData.Count; i++)
                            {
                                var UserName1 = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                                if (UserName1 != null)
                                {
                                    levelData[i].ApproverId = UserName1.Username; // Replace with the actual Username field from Users table
                                                                                  // Replace with the actual Username field from Users table
                                }
                            }


                            for (int i = 0; i < levelData.Count; i++)
                            {
                                var UserName1 = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                                if (UserName1 != null)
                                {
                                    levelData[i].Createdby = UserName1.Username; // Replace with the actual Username field from Users table
                                                                                 // Replace with the actual Username field from Users table
                                }
                            }

                            var UserName = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                            // Add the data to the overall list
                            data.AddRange(levelData);

                        }
                    }
                }
            }

            // Return the populated data

            // Return an appropriate error message if no data was found
            // return Ok("No data found for the provided user and approver levels.");
            if (!data.Any())
            {
                return NotFound("No data found for the provided user and approver levels.");
            }

            var response = new { Data = data, TotalCount = totalCount };
            return Ok(response);
        }

        //[HttpGet("export")]
        //public IActionResult ExportToExcel()
        //{

        //    var fileName = "SchemeMasters.xlsx";  // Name of the Excel file

        //    var folderPath = @"D:\Secondary_Assets";  // Directory to store Excel files

        //    var filePath = Path.Combine(folderPath, fileName);


        //    if (!Directory.Exists(folderPath))
        //    {
        //        Directory.CreateDirectory(folderPath);
        //    }

        //    if (System.IO.File.Exists(filePath)) 
        //    { 
        //        System.IO.File.Delete(filePath); 
        //    }





        //        using (var workbook = new XLWorkbook())
        //        {
        //            var worksheet = workbook.Worksheets.Add("SchemeMaster");
        //            var data = context.SchemeMasters.ToList(); // Ensure this fetches all necessary data

        //            // Define the header row with the specified columns
        //            string[] headers = new string[] {
        //    "Id", "SchemeId", "SchemeName", "SchemeSequence", "StartDate", "EndDate",
        //    "LastComparisonStartDate", "LastComparisonEndDate", "Region", "RegionNames", "Branch", "BranchNames",
        //    "Customer", "CustomerName", "Category", "SubCategory", "Finish", "MaterialCode", "Type", "Unit", "Point",
        //    "Slab1Value1", "Slab1Value2", "Slab1GrowthPercentage",
        //    "Slab2Value1", "Slab2Value2", "Slab2GrowthPercentage",
        //    "Slab3Value1", "Slab3Value2", "Slab3GrowthPercentage",
        //    "Slab4Value1", "Slab4Value2", "Slab4GrowthPercentage",
        //    "Slab5Value1", "Slab5Value2", "Slab5GrowthPercentage",
        //    "Slab6Value1", "Slab6Value2", "Slab6GrowthPercentage",
        //    "Slab7Value1", "Slab7Value2", "Slab7GrowthPercentage",
        //    "Slab8Value1", "Slab8Value2", "Slab8GrowthPercentage",
        //    "Slab9Value1", "Slab9Value2", "Slab9GrowthPercentage",
        //    "Slab10Value1", "Slab10Value2", "Slab10GrowthPercentage",
        //    "Slab11Value1", "Slab11Value2", "Slab11GrowthPercentage",
        //    "Slab12Value1", "Slab12Value2", "Slab12GrowthPercentage",
        //    "Slab13Value1", "Slab13Value2", "Slab13GrowthPercentage",
        //    "Slab14Value1", "Slab14Value2", "Slab14GrowthPercentage",
        //    "Slab15Value1", "Slab15Value2", "Slab15GrowthPercentage",
        //    "MatrixId", "ApproverId", "ApprovalStatus", "ApproverLevel",
        //    "ApprovalDate", "CreatedOn", "CreatedBy", "ChangedBy", "ChangedOn",
        //    "Batype", "LockedOn", "DealerType", "Status", "Closing_Date"
        //};

        //            // Set the headers
        //            for (int i = 0; i < headers.Length; i++)
        //            {
        //                worksheet.Cell(1, i + 1).Value = headers[i];
        //            }

        //            // Data rows
        //            for (int i = 0; i < data.Count; i++)
        //            {
        //                var item = data[i];
        //                worksheet.Cell(i + 2, 1).Value = item.Id;
        //                worksheet.Cell(i + 2, 2).Value = item.SchemeId;
        //                worksheet.Cell(i + 2, 3).Value = item.SchemeName;
        //                worksheet.Cell(i + 2, 4).Value = item.SchemeSequence;
        //                worksheet.Cell(i + 2, 5).Value = item.StartDate;
        //                worksheet.Cell(i + 2, 6).Value = item.EndDate;
        //                worksheet.Cell(i + 2, 7).Value = item.LastComparisonStartDate;
        //                worksheet.Cell(i + 2, 8).Value = item.LastComparisonEndDate;
        //                worksheet.Cell(i + 2, 9).Value = item.Region;
        //                worksheet.Cell(i + 2, 10).Value = item.RegionNames;
        //                worksheet.Cell(i + 2, 11).Value = item.Branch;
        //                worksheet.Cell(i + 2, 12).Value = item.BranchNames;
        //                worksheet.Cell(i + 2, 13).Value = item.Customer;
        //                worksheet.Cell(i + 2, 14).Value = item.CustomerName;
        //                worksheet.Cell(i + 2, 15).Value = item.Category;
        //                worksheet.Cell(i + 2, 16).Value = item.SubCategory;
        //                worksheet.Cell(i + 2, 17).Value = item.Finish;
        //                worksheet.Cell(i + 2, 18).Value = item.MaterialCode;
        //                worksheet.Cell(i + 2, 19).Value = item.Type;
        //                worksheet.Cell(i + 2, 20).Value = item.Unit;
        //                worksheet.Cell(i + 2, 21).Value = item.Point;

        //                // Manually setting each slab value
        //                worksheet.Cell(i + 2, 22).Value = item.Slab1Value1;
        //                worksheet.Cell(i + 2, 23).Value = item.Slab1Value2;
        //                worksheet.Cell(i + 2, 24).Value = item.Slab1GrowthPercentage;
        //                worksheet.Cell(i + 2, 25).Value = item.Slab2Value1;
        //                worksheet.Cell(i + 2, 26).Value = item.Slab2Value2;
        //                worksheet.Cell(i + 2, 27).Value = item.Slab2GrowthPercentage;
        //                worksheet.Cell(i + 2, 28).Value = item.Slab3Value1;
        //                worksheet.Cell(i + 2, 29).Value = item.Slab3Value2;
        //                worksheet.Cell(i + 2, 30).Value = item.Slab3GrowthPercentage;
        //                worksheet.Cell(i + 2, 31).Value = item.Slab4Value1;
        //                worksheet.Cell(i + 2, 32).Value = item.Slab4Value2;
        //                worksheet.Cell(i + 2, 33).Value = item.Slab4GrowthPercentage;
        //                worksheet.Cell(i + 2, 34).Value = item.Slab5Value1;
        //                worksheet.Cell(i + 2, 35).Value = item.Slab5Value2;
        //                worksheet.Cell(i + 2, 36).Value = item.Slab5GrowthPercentage;
        //                worksheet.Cell(i + 2, 37).Value = item.Slab6Value1;
        //                worksheet.Cell(i + 2, 38).Value = item.Slab6Value2;
        //                worksheet.Cell(i + 2, 39).Value = item.Slab6GrowthPercentage;
        //                worksheet.Cell(i + 2, 40).Value = item.Slab7Value1;
        //                worksheet.Cell(i + 2, 41).Value = item.Slab7Value2;
        //                worksheet.Cell(i + 2, 42).Value = item.Slab7GrowthPercentage;
        //                worksheet.Cell(i + 2, 43).Value = item.Slab8Value1;
        //                worksheet.Cell(i + 2, 44).Value = item.Slab8Value2;
        //                worksheet.Cell(i + 2, 45).Value = item.Slab8GrowthPercentage;
        //                worksheet.Cell(i + 2, 46).Value = item.Slab9Value1;
        //                worksheet.Cell(i + 2, 47).Value = item.Slab9Value2;
        //                worksheet.Cell(i + 2, 48).Value = item.Slab9GrowthPercentage;
        //                worksheet.Cell(i + 2, 49).Value = item.Slab10Value1;
        //                worksheet.Cell(i + 2, 50).Value = item.Slab10Value2;
        //                worksheet.Cell(i + 2, 51).Value = item.Slab10GrowthPercentage;
        //                worksheet.Cell(i + 2, 52).Value = item.Slab11Value1;
        //                worksheet.Cell(i + 2, 53).Value = item.Slab11Value2;
        //                worksheet.Cell(i + 2, 54).Value = item.Slab11GrowthPercentage;
        //                worksheet.Cell(i + 2, 55).Value = item.Slab12Value1;
        //                worksheet.Cell(i + 2, 56).Value = item.Slab12Value2;
        //                worksheet.Cell(i + 2, 57).Value = item.Slab12GrowthPercentage;
        //                worksheet.Cell(i + 2, 58).Value = item.Slab13Value1;
        //                worksheet.Cell(i + 2, 59).Value = item.Slab13Value2;
        //                worksheet.Cell(i + 2, 60).Value = item.Slab13GrowthPercentage;
        //                worksheet.Cell(i + 2, 61).Value = item.Slab14Value1;
        //                worksheet.Cell(i + 2, 62).Value = item.Slab14Value2;
        //                worksheet.Cell(i + 2, 63).Value = item.Slab14GrowthPercentage;
        //                worksheet.Cell(i + 2, 64).Value = item.Slab15Value1;
        //                worksheet.Cell(i + 2, 65).Value = item.Slab15Value2;
        //                worksheet.Cell(i + 2, 66).Value = item.Slab15GrowthPercentage;

        //                worksheet.Cell(i + 2, 67).Value = item.MatrixId;
        //                worksheet.Cell(i + 2, 68).Value = item.ApproverId;
        //                worksheet.Cell(i + 2, 69).Value = item.ApprovalStatus;
        //                worksheet.Cell(i + 2, 70).Value = item.ApproverLevel;
        //                worksheet.Cell(i + 2, 71).Value = item.ApprovalDate;
        //                worksheet.Cell(i + 2, 72).Value = item.CreatedOn;
        //                worksheet.Cell(i + 2, 73).Value = item.CreatedBy;
        //                worksheet.Cell(i + 2, 74).Value = item.ChangedBy;
        //                worksheet.Cell(i + 2, 75).Value = item.ChangedOn;
        //                worksheet.Cell(i + 2, 76).Value = item.Batype;
        //                worksheet.Cell(i + 2, 77).Value = item.LockedOn;
        //                worksheet.Cell(i + 2, 78).Value = item.DealerType;
        //                worksheet.Cell(i + 2, 79).Value = item.Status;
        //                worksheet.Cell(i + 2, 80).Value = item.ClosingDate;



        //            workbook.SaveAs(filePath);
        //        }

        //            //using (var stream = new MemoryStream())
        //            //{
        //            //    workbook.SaveAs(stream);
        //            //    var content = stream.ToArray();



        //            //    // Return the file as a binary response
        //            //    // return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

        //            //    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SchemeMaster.xlsx");
        //            //}




        //            // Save the workbook to the disk


        //            // Read the newly created file to return it
        //            var content = System.IO.File.ReadAllBytes(filePath);
        //            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

        //        }
        //    }

        [HttpGet("export")]
        public IActionResult ExportToExcelShortNew()
        {
            var fileName = "SchemeMaster.xlsx";  // Name of the Excel file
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
                var worksheet = workbook.Worksheets.Add("SchemeData");

                // Define the header row with the specified columns
                string[] headers = {
            "SchemeName", "SchemeSequence", "StartDate", "EndDate",
            "LastComparisonStartDate", "LastComparisonEndDate", "Region", "Branch", "Customer", "Category",
            "SubCategory", "Finish", "MaterialCode", "Type", "Unit", "Point",
            "Slab1Value1", "Slab1Value2", "Slab1GrowthPercentage",
            "Slab2Value1", "Slab2Value2", "Slab2GrowthPercentage",
            "Slab3Value1", "Slab3Value2", "Slab3GrowthPercentage",
            "Slab4Value1", "Slab4Value2", "Slab4GrowthPercentage",
            "Slab5Value1", "Slab5Value2", "Slab5GrowthPercentage",
            "Slab6Value1", "Slab6Value2", "Slab6GrowthPercentage",
            "Slab7Value1", "Slab7Value2", "Slab7GrowthPercentage",
            "Slab8Value1", "Slab8Value2", "Slab8GrowthPercentage",
            "Slab9Value1", "Slab9Value2", "Slab9GrowthPercentage",
            "Slab10Value1", "Slab10Value2", "Slab10GrowthPercentage",
            "Slab11Value1", "Slab11Value2", "Slab11GrowthPercentage",
            "Slab12Value1", "Slab12Value2", "Slab12GrowthPercentage",
            "Slab13Value1", "Slab13Value2", "Slab13GrowthPercentage",
            "Slab14Value1", "Slab14Value2", "Slab14GrowthPercentage",
            "Slab15Value1", "Slab15Value2", "Slab15GrowthPercentage",
            "Batype", "LockedOn", "DealerType"
        };

                // Set the headers
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = headers[i];
                }

                int batchSize = 1000;  // Define the size of each batch
                int pageNumber = 0;    // Initialize page number for batch processing
                bool hasMoreData = true;

                while (hasMoreData)
                {
                    // Fetch a batch of data
                    var data = context.SchemeMasters
                                      .OrderBy(x => x.Id)
                                      .Skip(pageNumber * batchSize)
                                      .Take(batchSize)
                                      .ToList();

                    if (data.Count == 0)
                    {
                        hasMoreData = false;
                    }
                    else
                    {
                        for (int i = 0; i < data.Count; i++)
                        {
                            var item = data[i];
                            int row = pageNumber * batchSize + i + 2;  // Calculate the starting row index for this batch

                            // Populate each cell with data from your source
                            worksheet.Cell(row, 1).Value = item.SchemeName;
                            worksheet.Cell(row, 2).Value = item.SchemeSequence;
                            worksheet.Cell(row, 3).Value = item.StartDate;
                            worksheet.Cell(row, 4).Value = item.EndDate;
                            worksheet.Cell(row, 5).Value = item.LastComparisonStartDate;
                            worksheet.Cell(row, 6).Value = item.LastComparisonEndDate;
                            worksheet.Cell(row, 7).Value = item.Region;
                            worksheet.Cell(row, 8).Value = item.Branch;
                            worksheet.Cell(row, 9).Value = item.Customer;
                            worksheet.Cell(row, 10).Value = item.Category;
                            worksheet.Cell(row, 11).Value = item.SubCategory;
                            worksheet.Cell(row, 12).Value = item.Finish;
                            worksheet.Cell(row, 13).Value = item.MaterialCode;
                            worksheet.Cell(row, 14).Value = item.Type;
                            worksheet.Cell(row, 15).Value = item.Unit;
                            worksheet.Cell(row, 16).Value = item.Point;

                            //int cellIndex = 17;
                            //for (int j = 1; j <= 15; j++)
                            //{
                            //    worksheet.Cell(row, cellIndex++).Value = item.GetType().GetProperty($"Slab{j}Value1")?.GetValue(item, null);
                            //    worksheet.Cell(row, cellIndex++).Value = item.GetType().GetProperty($"Slab{j}Value2")?.GetValue(item, null);
                            //    worksheet.Cell(row, cellIndex++).Value = item.GetType().GetProperty($"Slab{j}GrowthPercentage")?.GetValue(item, null);
                            //}

                            //worksheet.Cell(row, cellIndex++).Value = item.Batype;
                            //worksheet.Cell(row, cellIndex++).Value = item.LockedOn;
                            //worksheet.Cell(row, cellIndex).Value = item.DealerType;
                            int cellIndex = 17; // Starting index for slabs
                                                // Manually setting each slab value
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab1Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab1Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab1GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab2Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab2Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab2GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab3Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab3Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab3GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab4Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab4Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab4GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab5Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab5Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab5GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab6Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab6Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab6GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab7Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab7Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab7GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab8Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab8Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab8GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab9Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab9Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab9GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab10Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab10Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab10GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab11Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab11Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab11GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab12Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab12Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab12GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab13Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab13Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab13GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab14Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab14Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab14GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab15Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab15Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab15GrowthPercentage;

                            worksheet.Cell(i + 2, cellIndex++).Value = item.Batype;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.LockedOn;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.DealerType;

                        }
                        pageNumber++;  // Move to the next page
                    }
                }

                workbook.SaveAs(filePath);  // Save the workbook
            }

            var content = System.IO.File.ReadAllBytes(filePath);
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }







        [HttpGet("exportNew")]
        public IActionResult ExportToExcelAnother()
        {
            var fileName = "SchemeMasters.xlsx";  // Name of the Excel file
            var folderPath = @"D:\Secondary_Assets";  // Directory to store Excel files
            var filePath = Path.Combine(folderPath, fileName);

            // Ensure the directory exists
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
                string[] headers = {
    "Id", "SchemeId", "SchemeName", "SchemeSequence", "StartDate", "EndDate",
    "LastComparisonStartDate", "LastComparisonEndDate", "Region", "RegionNames", "Branch", "BranchNames",
    "Customer", "CustomerName", "Category", "SubCategory", "Finish", "MaterialCode", "Type", "Unit", "Point",
    "Slab1Value1", "Slab1Value2", "Slab1GrowthPercentage",
    "Slab2Value1", "Slab2Value2", "Slab2GrowthPercentage",
    "Slab3Value1", "Slab3Value2", "Slab3GrowthPercentage",
    "Slab4Value1", "Slab4Value2", "Slab4GrowthPercentage",
    "Slab5Value1", "Slab5Value2", "Slab5GrowthPercentage",
    "Slab6Value1", "Slab6Value2", "Slab6GrowthPercentage",
    "Slab7Value1", "Slab7Value2", "Slab7GrowthPercentage",
    "Slab8Value1", "Slab8Value2", "Slab8GrowthPercentage",
    "Slab9Value1", "Slab9Value2", "Slab9GrowthPercentage",
    "Slab10Value1", "Slab10Value2", "Slab10GrowthPercentage",
    "Slab11Value1", "Slab11Value2", "Slab11GrowthPercentage",
    "Slab12Value1", "Slab12Value2", "Slab12GrowthPercentage",
    "Slab13Value1", "Slab13Value2", "Slab13GrowthPercentage",
    "Slab14Value1", "Slab14Value2", "Slab14GrowthPercentage",
    "Slab15Value1", "Slab15Value2", "Slab15GrowthPercentage",
    "MatrixId", "ApproverId", "ApprovalStatus", "ApproverLevel",
    "ApprovalDate", "CreatedOn", "CreatedBy", "ChangedBy", "ChangedOn",
    "Batype", "LockedOn", "DealerType", "Status", "Closing_Date"
};
               

                // Set the headers in the first row

                // Set the headers
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = headers[i];
                }

                int currentRow = 2;  // Start from the second row (first row is headers)
                int batchSize = 1000;  // Number of rows in each batch
                int pageNumber = 0;  // Current page number for pagination
                bool moreData = true;  // Flag to indicate more data to fetch


                while (moreData)
                {
                    var data = context.SchemeMasters
                                      .OrderBy(x => x.Id)
                                      .Skip(pageNumber * batchSize)
                                      .Take(batchSize)
                                      .ToList();  // Fetch batch of data

                    if (data.Count == 0)
                    {
                        moreData = false;  // No more data to process
                    }
                    else
                    {
                        foreach (var item in data)
                        {
                            worksheet.Cell(currentRow, 1).Value = item.Id;
                            worksheet.Cell(currentRow, 2).Value = item.SchemeId;
                            worksheet.Cell(currentRow, 3).Value = item.SchemeName;
                            worksheet.Cell(currentRow, 4).Value = item.SchemeSequence;
                            worksheet.Cell(currentRow, 5).Value = item.StartDate;
                            worksheet.Cell(currentRow, 6).Value = item.EndDate;
                            worksheet.Cell(currentRow, 7).Value = item.LastComparisonStartDate;
                            worksheet.Cell(currentRow, 8).Value = item.LastComparisonEndDate;
                            worksheet.Cell(currentRow, 9).Value = item.Region;
                            worksheet.Cell(currentRow, 10).Value = item.RegionNames;
                            worksheet.Cell(currentRow, 11).Value = item.Branch;
                            worksheet.Cell(currentRow, 12).Value = item.BranchNames;
                            worksheet.Cell(currentRow, 13).Value = item.Customer;
                            worksheet.Cell(currentRow, 14).Value = item.CustomerName;
                            worksheet.Cell(currentRow, 15).Value = item.Category;
                            worksheet.Cell(currentRow, 16).Value = item.SubCategory;
                            worksheet.Cell(currentRow, 17).Value = item.Finish;
                            worksheet.Cell(currentRow, 18).Value = item.MaterialCode;
                            worksheet.Cell(currentRow, 19).Value = item.Type;
                            worksheet.Cell(currentRow, 20).Value = item.Unit;
                            worksheet.Cell(currentRow, 21).Value = item.Point;
                            worksheet.Cell(currentRow, 22).Value = item.Slab1Value1;
                            worksheet.Cell(currentRow, 23).Value = item.Slab1Value2;
                            worksheet.Cell(currentRow, 24).Value = item.Slab1GrowthPercentage;
                            worksheet.Cell(currentRow, 25).Value = item.Slab2Value1;
                            worksheet.Cell(currentRow, 26).Value = item.Slab2Value2;
                            worksheet.Cell(currentRow, 27).Value = item.Slab2GrowthPercentage;
                            worksheet.Cell(currentRow, 28).Value = item.Slab3Value1;
                            worksheet.Cell(currentRow, 29).Value = item.Slab3Value2;
                            worksheet.Cell(currentRow, 30).Value = item.Slab3GrowthPercentage;
                            worksheet.Cell(currentRow, 31).Value = item.Slab4Value1;
                            worksheet.Cell(currentRow, 32).Value = item.Slab4Value2;
                            worksheet.Cell(currentRow, 33).Value = item.Slab4GrowthPercentage;
                            worksheet.Cell(currentRow, 34).Value = item.Slab5Value1;
                            worksheet.Cell(currentRow, 35).Value = item.Slab5Value2;
                            worksheet.Cell(currentRow, 36).Value = item.Slab5GrowthPercentage;
                            worksheet.Cell(currentRow, 37).Value = item.Slab6Value1;
                            worksheet.Cell(currentRow, 38).Value = item.Slab6Value2;
                            worksheet.Cell(currentRow, 39).Value = item.Slab6GrowthPercentage;
                            worksheet.Cell(currentRow, 40).Value = item.Slab7Value1;
                            worksheet.Cell(currentRow, 41).Value = item.Slab7Value2;
                            worksheet.Cell(currentRow, 42).Value = item.Slab7GrowthPercentage;
                            worksheet.Cell(currentRow, 43).Value = item.Slab8Value1;
                            worksheet.Cell(currentRow, 44).Value = item.Slab8Value2;
                            worksheet.Cell(currentRow, 45).Value = item.Slab8GrowthPercentage;
                            worksheet.Cell(currentRow, 46).Value = item.Slab9Value1;
                            worksheet.Cell(currentRow, 47).Value = item.Slab9Value2;
                            worksheet.Cell(currentRow, 48).Value = item.Slab9GrowthPercentage;
                            worksheet.Cell(currentRow, 49).Value = item.Slab10Value1;
                            worksheet.Cell(currentRow, 50).Value = item.Slab10Value2;
                            worksheet.Cell(currentRow, 51).Value = item.Slab10GrowthPercentage;
                            worksheet.Cell(currentRow, 52).Value = item.Slab11Value1;
                            worksheet.Cell(currentRow, 53).Value = item.Slab11Value2;
                            worksheet.Cell(currentRow, 54).Value = item.Slab11GrowthPercentage;
                            worksheet.Cell(currentRow, 55).Value = item.Slab12Value1;
                            worksheet.Cell(currentRow, 56).Value = item.Slab12Value2;
                            worksheet.Cell(currentRow, 57).Value = item.Slab12GrowthPercentage;
                            worksheet.Cell(currentRow, 58).Value = item.Slab13Value1;
                            worksheet.Cell(currentRow, 59).Value = item.Slab13Value2;
                            worksheet.Cell(currentRow, 60).Value = item.Slab13GrowthPercentage;
                            worksheet.Cell(currentRow, 61).Value = item.Slab14Value1;
                            worksheet.Cell(currentRow, 62).Value = item.Slab14Value2;
                            worksheet.Cell(currentRow, 63).Value = item.Slab14GrowthPercentage;
                            worksheet.Cell(currentRow, 64).Value = item.Slab15Value1;
                            worksheet.Cell(currentRow, 65).Value = item.Slab15Value2;
                            worksheet.Cell(currentRow, 66).Value = item.Slab15GrowthPercentage;

                            // Approval and status details, previously set
                            worksheet.Cell(currentRow, 67).Value = item.MatrixId;
                            worksheet.Cell(currentRow, 68).Value = item.ApproverId;
                            worksheet.Cell(currentRow, 69).Value = item.ApprovalStatus;
                            worksheet.Cell(currentRow, 70).Value = item.ApproverLevel;
                            worksheet.Cell(currentRow, 71).Value = item.ApprovalDate;
                            worksheet.Cell(currentRow, 72).Value = item.CreatedOn;
                            worksheet.Cell(currentRow, 73).Value = item.CreatedBy;
                            worksheet.Cell(currentRow, 74).Value = item.ChangedBy;
                            worksheet.Cell(currentRow, 75).Value = item.ChangedOn;
                            worksheet.Cell(currentRow, 76).Value = item.Batype;
                            worksheet.Cell(currentRow, 77).Value = item.LockedOn;
                            worksheet.Cell(currentRow, 78).Value = item.DealerType;
                            worksheet.Cell(currentRow, 79).Value = item.Status == 1 ? "Yes" : "No";
                            worksheet.Cell(currentRow, 80).Value = item.ClosingDate;
                            // Continue setting values for all cells as needed
                            // Remember to use the correct cell indexes and property values

                            currentRow++;  // Move to the next row
                        }
                        pageNumber++;  // Increment to the next batch
                    }
                }

                workbook.SaveAs(filePath);  // Save the workbook to the specified path
            }
            var content = System.IO.File.ReadAllBytes(filePath);
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }



       



        [HttpGet("exportFewColumnsNew")]
        public IActionResult ExportToExcelShortNew1()
        {
            var fileName = "SchemeMaster.xlsx";  // Name of the Excel file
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
                var worksheet = workbook.Worksheets.Add("SchemeData");

                // Define the header row with the specified columns
                string[] headers = {
            "SchemeName", "SchemeSequence", "StartDate", "EndDate",
            "LastComparisonStartDate", "LastComparisonEndDate", "Region", "Branch", "Customer", "Category",
            "SubCategory", "Finish", "MaterialCode", "Type", "Unit", "Point",
            "Slab1Value1", "Slab1Value2", "Slab1GrowthPercentage",
            "Slab2Value1", "Slab2Value2", "Slab2GrowthPercentage",
            "Slab3Value1", "Slab3Value2", "Slab3GrowthPercentage",
            "Slab4Value1", "Slab4Value2", "Slab4GrowthPercentage",
            "Slab5Value1", "Slab5Value2", "Slab5GrowthPercentage",
            "Slab6Value1", "Slab6Value2", "Slab6GrowthPercentage",
            "Slab7Value1", "Slab7Value2", "Slab7GrowthPercentage",
            "Slab8Value1", "Slab8Value2", "Slab8GrowthPercentage",
            "Slab9Value1", "Slab9Value2", "Slab9GrowthPercentage",
            "Slab10Value1", "Slab10Value2", "Slab10GrowthPercentage",
            "Slab11Value1", "Slab11Value2", "Slab11GrowthPercentage",
            "Slab12Value1", "Slab12Value2", "Slab12GrowthPercentage",
            "Slab13Value1", "Slab13Value2", "Slab13GrowthPercentage",
            "Slab14Value1", "Slab14Value2", "Slab14GrowthPercentage",
            "Slab15Value1", "Slab15Value2", "Slab15GrowthPercentage",
            "Batype", "LockedOn", "DealerType"
        };

                // Set the headers
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = headers[i];
                }

                int batchSize = 1000;  // Define the size of each batch
                int pageNumber = 0;    // Initialize page number for batch processing
                bool hasMoreData = true;

                while (hasMoreData)
                {
                    // Fetch a batch of data
                    var data = context.SchemeMasters
                                      .OrderBy(x => x.Id)
                                      .Skip(pageNumber * batchSize)
                                      .Take(batchSize)
                                      .ToList();

                    if (data.Count == 0)
                    {
                        hasMoreData = false;
                    }
                    else
                    {
                        for (int i = 0; i < data.Count; i++)
                        {
                            var item = data[i];
                            int row = pageNumber * batchSize + i + 2;  // Calculate the starting row index for this batch

                            // Populate each cell with data from your source
                            worksheet.Cell(row, 1).Value = item.SchemeName;
                            worksheet.Cell(row, 2).Value = item.SchemeSequence;
                            worksheet.Cell(row, 3).Value = item.StartDate;
                            worksheet.Cell(row, 4).Value = item.EndDate;
                            worksheet.Cell(row, 5).Value = item.LastComparisonStartDate;
                            worksheet.Cell(row, 6).Value = item.LastComparisonEndDate;
                            worksheet.Cell(row, 7).Value = item.Region;
                            worksheet.Cell(row, 8).Value = item.Branch;
                            worksheet.Cell(row, 9).Value = item.Customer;
                            worksheet.Cell(row, 10).Value = item.Category;
                            worksheet.Cell(row, 11).Value = item.SubCategory;
                            worksheet.Cell(row, 12).Value = item.Finish;
                            worksheet.Cell(row, 13).Value = item.MaterialCode;
                            worksheet.Cell(row, 14).Value = item.Type;
                            worksheet.Cell(row, 15).Value = item.Unit;
                            worksheet.Cell(row, 16).Value = item.Point;

                            //int cellIndex = 17;
                            //for (int j = 1; j <= 15; j++)
                            //{
                            //    worksheet.Cell(row, cellIndex++).Value = item.GetType().GetProperty($"Slab{j}Value1")?.GetValue(item, null);
                            //    worksheet.Cell(row, cellIndex++).Value = item.GetType().GetProperty($"Slab{j}Value2")?.GetValue(item, null);
                            //    worksheet.Cell(row, cellIndex++).Value = item.GetType().GetProperty($"Slab{j}GrowthPercentage")?.GetValue(item, null);
                            //}

                            //worksheet.Cell(row, cellIndex++).Value = item.Batype;
                            //worksheet.Cell(row, cellIndex++).Value = item.LockedOn;
                            //worksheet.Cell(row, cellIndex).Value = item.DealerType;
                            int cellIndex = 17; // Starting index for slabs
                                                // Manually setting each slab value
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab1Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab1Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab1GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab2Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab2Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab2GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab3Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab3Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab3GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab4Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab4Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab4GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab5Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab5Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab5GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab6Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab6Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab6GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab7Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab7Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab7GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab8Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab8Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab8GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab9Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab9Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab9GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab10Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab10Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab10GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab11Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab11Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab11GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab12Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab12Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab12GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab13Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab13Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab13GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab14Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab14Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab14GrowthPercentage;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab15Value1;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab15Value2;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.Slab15GrowthPercentage;

                            worksheet.Cell(i + 2, cellIndex++).Value = item.Batype;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.LockedOn;
                            worksheet.Cell(i + 2, cellIndex++).Value = item.DealerType;

                        }
                        pageNumber++;  // Move to the next page
                    }
                }

                workbook.SaveAs(filePath);  // Save the workbook
            }

            var content = System.IO.File.ReadAllBytes(filePath);
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }


    }
    }

