using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalMasterUpdate : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;

        public ApprovalMasterUpdate(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }

        //    [HttpPut("{UpdateApprovalMaster}")]
        //    public async Task<IActionResult> UpdateDealer(ApprovalMaster ApprovalMasters)
        //    {
        //        var ApprovalMasterData = await context.ApprovalMasters.FirstOrDefaultAsync();


        //        // Save changes to the database
        //        try
        //        {
        //            await context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            return StatusCode(500, "An error occurred while updating the dealer.");
        //        }


        //        return Ok(ApprovalMasterData); // Return 204 No Content on successful update

        //    }
        //}

        [HttpPut("UpdateApprovalMaster")]
        public async Task<IActionResult> UpdateDealer(ApprovalMaster approvalMaster)
        {
            //var MatrixId = approvalMaster.MatrixId;

            if (approvalMaster == null)
            {
                return BadRequest("ApprovalMaster data is required.");
            }
            //if (MatrixId == null || MatrixId <= 0)
            //{
            //    return BadRequest("Invalid MatrixId.");
            //}
            //var existingApprovalMaster = await context.ApprovalMasters.FindAsync(MatrixId);
            //var ApprovalMasterData = await context.ApprovalMasters.FirstOrDefaultAsync();
            var existingApprovalMaster = await context.ApprovalMasters
           .Where(am => am.MatrixId == approvalMaster.MatrixId)
           .FirstOrDefaultAsync();

            // Check if the record exists
            if (existingApprovalMaster == null)
            {
                return NotFound("ApprovalMaster not found.");
            }
            DateTime currentDate = DateTime.Now;
            string TodayDate = currentDate.ToString("yyyy/MM/dd");
            // Update the necessary properties
            existingApprovalMaster.Changedby = approvalMaster.UserId;
            existingApprovalMaster.Changedon = Convert.ToDateTime(TodayDate);
            existingApprovalMaster.Level1 = approvalMaster.Level1;
            existingApprovalMaster.Level2 = approvalMaster.Level2;
            existingApprovalMaster.Level3 = approvalMaster.Level3;
            existingApprovalMaster.Level4 = approvalMaster.Level4;
            existingApprovalMaster.Level5 = approvalMaster.Level5;
            existingApprovalMaster.Level6 = approvalMaster.Level6;
            existingApprovalMaster.Level7 = approvalMaster.Level7;
            existingApprovalMaster.Level8 = approvalMaster.Level8;
            existingApprovalMaster.Level9 = approvalMaster.Level9;
            existingApprovalMaster.Level10 = approvalMaster.Level10;
           
            context.ApprovalMasters.Update(existingApprovalMaster);

            // Save changes to the database
            await context.SaveChangesAsync();

            // Return a response (204 No Content for successful update)
            return Ok("ApprovalMaster Data Update successfully");
        }

        public partial class ApprovalMaster
        {
            public string MatrixId { get; set; } = null!;
            public string? Level1 { get; set; }
            public string? Level2 { get; set; }
            public string? Level3 { get; set; }
            public string? Level4 { get; set; }
            public string? Level5 { get; set; }
            public string? Level6 { get; set; }
            public string? Level7 { get; set; }
            public string? Level8 { get; set; }
            public string? Level9 { get; set; }
            public string? Level10 { get; set; }
            public string? UserId { get; set; }
            
        }

        [HttpGet("GetUserData")]
        public async Task<IActionResult> GetUserData()
        {
            try
            { 
                var userData = await (from a in context.Users
                                      select new
                                      {
                                          a.Id,         
                                          a.Username,   /// rohit
                                          a.EmailId   
                                      }).ToListAsync();

                // Return the queried data
                return Ok(userData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while fetching user data. Please try again later.");
            }
        }

        /*  [HttpGet("NameWithUser")]
          public async Task<IActionResult> GetApprovalMatrixData()
          {
              try
              {
                  var ApprovalMatrixDataNameAndUser = await context.ApprovalMasters.ToListAsync();

                  var approvalDataWithUsers = new List<object>();
                  var SchemeApproval = new
                  {
                      Level1 = new List<object>(),
                      Level2 = new List<object>(),
                      Level3 = new List<object>(),
                      Level4 = new List<object>(),
                      Level5 = new List<object>(),
                      Level6 = new List<object>(),
                      Level7 = new List<object>(),
                      Level8 = new List<object>(),
                      Level9 = new List<object>(),
                      Level10 = new List<object>(),
                  };
                  var approvalEntry = new
                  {
                      Level1 = new List<object>(),
                      Level2 = new List<object>(),
                      Level3 = new List<object>(),
                      Level4 = new List<object>(),
                      Level5 = new List<object>(),
                      Level6 = new List<object>(),
                      Level7 = new List<object>(),
                      Level8 = new List<object>(),
                      Level9 = new List<object>(),
                      Level10 = new List<object>(),
                  };
                  // Iterate through the Approval Matrix data
                  for (int i = 0; i < ApprovalMatrixDataNameAndUser.Count; i++)
                  {
                      // Create an object for this entry


                      // Level 1 processing
                      if (ApprovalMatrixDataNameAndUser[i].Level1 != null)
                      {
                          if(ApprovalMatrixDataNameAndUser[i].Type == "S")
                          {
                              var level1Value = ApprovalMatrixDataNameAndUser[i].Level1;
                              var result = await (from a in context.ApprovalMasters
                                                  join u in context.Users1 on a.Level1 equals Convert.ToString(u.Id)
                                                  where a.Level1 == level1Value && a.Type == "S"
                                                  select new { a.Level1, u.Username, a.MatrixId, a.MatrixName, a.Type,a.Changedby,a.Changedon }).Distinct().ToListAsync();
                              SchemeApproval.Level1.Add(result);
                          }
                          if (ApprovalMatrixDataNameAndUser[i].Type == "P")
                          {
                              var level1Value = ApprovalMatrixDataNameAndUser[i].Level1;
                              var result1 = await (from a in context.ApprovalMasters
                                                  join u in context.Users1 on a.Level1 equals Convert.ToString(u.Id)
                                                  where a.Level1 == level1Value && a.Type == "P"
                                                  select new { a.Level1, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              approvalEntry.Level1.Add(result1);
                          }
                      }

                      // Level 2 processing
                      if (ApprovalMatrixDataNameAndUser[i].Level2 != null)
                      {
                          if (ApprovalMatrixDataNameAndUser[i].Type == "S")
                          {
                              var level2Value = ApprovalMatrixDataNameAndUser[i].Level2;
                              var result2 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level2 equals Convert.ToString(u.Id)
                                                   where a.Level2 == level2Value && a.Type == "S"
                                                   select new { a.Level2, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              SchemeApproval.Level2.Add(result2);
                          }
                          if (ApprovalMatrixDataNameAndUser[i].Type == "P")
                          {
                              var level2Value = ApprovalMatrixDataNameAndUser[i].Level2;
                              var result3 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level2 equals Convert.ToString(u.Id)
                                                   where a.Level2 == level2Value && a.Type == "P"
                                                   select new { a.Level2, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              approvalEntry.Level2.Add(result3);
                          }
                      }


                      // Level 3 processing
                      if (ApprovalMatrixDataNameAndUser[i].Level3 != null)
                      {
                          if (ApprovalMatrixDataNameAndUser[i].Type == "S")
                          {
                              var level3Value = ApprovalMatrixDataNameAndUser[i].Level3;
                              var result4 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level3 equals Convert.ToString(u.Id)
                                                   where a.Level3 == level3Value && a.Type == "S"
                                                   select new { a.Level3, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              SchemeApproval.Level3.Add(result4);
                          }
                          if (ApprovalMatrixDataNameAndUser[i].Type == "P")
                          {
                              var level3Value = ApprovalMatrixDataNameAndUser[i].Level3;
                              var result5 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level3 equals Convert.ToString(u.Id)
                                                   where a.Level3 == level3Value && a.Type == "P"
                                                   select new { a.Level3, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              approvalEntry.Level3.Add(result5);
                          }
                      }

                      //Level 4 processing
                      if (ApprovalMatrixDataNameAndUser[i].Level4 != null)
                      {
                          if (ApprovalMatrixDataNameAndUser[i].Type == "S")
                          {
                              var level4Value = ApprovalMatrixDataNameAndUser[i].Level4;
                              var result6 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level4 equals Convert.ToString(u.Id)
                                                   where a.Level4 == level4Value && a.Type == "S"
                                                   select new { a.Level4, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              SchemeApproval.Level4.Add(result6);
                          }

                          if (ApprovalMatrixDataNameAndUser[i].Type == "P")
                          {
                              var level4Value = ApprovalMatrixDataNameAndUser[i].Level4;
                              var result7 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level4 equals Convert.ToString(u.Id)
                                                   where a.Level4 == level4Value && a.Type == "P"
                                                   select new { a.Level4, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              approvalEntry.Level4.Add(result7);
                          }
                      }

                      // Level 5 processing
                      if (ApprovalMatrixDataNameAndUser[i].Level5 != null)
                      {
                          if (ApprovalMatrixDataNameAndUser[i].Type == "S")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level5;
                              var result8 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level5 equals Convert.ToString(u.Id)
                                                   where a.Level5 == level5Value && a.Type == "S"
                                                   select new { a.Level5, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              SchemeApproval.Level5.Add(result8);
                          }

                          if (ApprovalMatrixDataNameAndUser[i].Type == "P")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level5;
                              var result9 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level5 equals Convert.ToString(u.Id)
                                                   where a.Level5 == level5Value && a.Type == "P"
                                                   select new { a.Level5, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              approvalEntry.Level5.Add(result9);
                          }
                      }

                      if (ApprovalMatrixDataNameAndUser[i].Level6 != null)
                      {
                          if (ApprovalMatrixDataNameAndUser[i].Type == "S")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level6;
                              var result8 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level6 equals Convert.ToString(u.Id)
                                                   where a.Level5 == level5Value && a.Type == "S"
                                                   select new { a.Level6, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              SchemeApproval.Level5.Add(result8);
                          }

                          if (ApprovalMatrixDataNameAndUser[i].Type == "P")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level6;
                              var result9 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level6 equals Convert.ToString(u.Id)
                                                   where a.Level5 == level5Value && a.Type == "P"
                                                   select new { a.Level6, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              approvalEntry.Level6.Add(result9);
                          }
                      }

                      if (ApprovalMatrixDataNameAndUser[i].Level7 != null)
                      {
                          if (ApprovalMatrixDataNameAndUser[i].Type == "S")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level7;
                              var result10 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level7 equals Convert.ToString(u.Id)
                                                   where a.Level7 == level5Value && a.Type == "S"
                                                   select new { a.Level7, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              SchemeApproval.Level7.Add(result10);
                          }

                          if (ApprovalMatrixDataNameAndUser[i].Type == "P")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level7;
                              var result11 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level7 equals Convert.ToString(u.Id)
                                                   where a.Level7 == level5Value && a.Type == "P"
                                                   select new { a.Level7, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              approvalEntry.Level7.Add(result11);
                          }
                      }

                      if (ApprovalMatrixDataNameAndUser[i].Level8 != null)
                      {
                          if (ApprovalMatrixDataNameAndUser[i].Type == "S")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level8;
                              var result12 = await (from a in context.ApprovalMasters
                                                    join u in context.Users1 on a.Level8 equals Convert.ToString(u.Id)
                                                    where a.Level8 == level5Value && a.Type == "S"
                                                    select new { a.Level8, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              SchemeApproval.Level8.Add(result12);
                          }

                          if (ApprovalMatrixDataNameAndUser[i].Type == "P")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level8;
                              var result13 = await (from a in context.ApprovalMasters
                                                   join u in context.Users1 on a.Level8 equals Convert.ToString(u.Id)
                                                   where a.Level8 == level5Value && a.Type == "P"
                                                   select new { a.Level8, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              approvalEntry.Level8.Add(result13);
                          }
                      }

                      if (ApprovalMatrixDataNameAndUser[i].Level9 != null)
                      {
                          if (ApprovalMatrixDataNameAndUser[i].Type == "S")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level9;
                              var result14 = await (from a in context.ApprovalMasters
                                                    join u in context.Users1 on a.Level9 equals Convert.ToString(u.Id)
                                                    where a.Level9 == level5Value && a.Type == "S"
                                                    select new { a.Level9, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              SchemeApproval.Level9.Add(result14);
                          }

                          if (ApprovalMatrixDataNameAndUser[i].Type == "P")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level9;
                              var result15 = await (from a in context.ApprovalMasters
                                                    join u in context.Users1 on a.Level9 equals Convert.ToString(u.Id)
                                                    where a.Level9 == level5Value && a.Type == "P"
                                                    select new { a.Level9, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              approvalEntry.Level9.Add(result15);
                          }
                      }

                      if (ApprovalMatrixDataNameAndUser[i].Level10 != null)
                      {
                          if (ApprovalMatrixDataNameAndUser[i].Type == "S")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level10;
                              var result16 = await (from a in context.ApprovalMasters
                                                    join u in context.Users1 on a.Level10 equals Convert.ToString(u.Id)
                                                    where a.Level10 == level5Value && a.Type == "S"
                                                    select new { a.Level10, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              SchemeApproval.Level10.Add(result16);
                          }

                          if (ApprovalMatrixDataNameAndUser[i].Type == "P")
                          {
                              var level5Value = ApprovalMatrixDataNameAndUser[i].Level10;
                              var result17= await (from a in context.ApprovalMasters
                                                    join u in context.Users1 on a.Level10 equals Convert.ToString(u.Id)
                                                    where a.Level10 == level5Value && a.Type == "P"
                                                    select new { a.Level9, u.Username, a.MatrixId, a.MatrixName, a.Type, a.Changedby, a.Changedon }).Distinct().ToListAsync();
                              approvalEntry.Level10.Add(result17);
                          }
                      }

                      // Add this entry to the final result
                      approvalDataWithUsers.Add(approvalEntry);
                      approvalDataWithUsers.Add(SchemeApproval);
                  }
                  var data = new { approvalEntry, SchemeApproval };
                  return Ok(data);
              }
              catch (Exception ex)
              {
                  return StatusCode(500, "An error occurred while fetching user data. Please try again later.");
              }
          }
  */

        [HttpGet("NameWithUser")]
        public async Task<IActionResult> GetApprovalMatrixData()
        {
            try
            {
                var approvalMatrixData = await context.ApprovalMasters.ToListAsync();

                var resultData = new List<object>();

                foreach (var matrix in approvalMatrixData)
                {
                    var UserId = matrix.Changedby;
                    var UserName1 = await context.Users.SingleOrDefaultAsync(a => a.Id ==  Convert.ToInt32(UserId));
                    if(UserName1 != null)
                    {
                        matrix.Changedby = UserName1.Username;
                    }
                    var userDetails = new Dictionary<string, object>();

                    for (int level = 1; level <= 10; level++)
                    {
                        var levelProperty = $"Level{level}";
                        var levelValue = matrix.GetType().GetProperty(levelProperty)?.GetValue(matrix)?.ToString();

                        if (!string.IsNullOrEmpty(levelValue))
                        {
                            var user = await context.Users.FirstOrDefaultAsync(u => u.Id.ToString() == levelValue);
                            userDetails[levelProperty] = new
                            {
                                UserId = levelValue,
                                UserName = user?.Username
                            };
                        }
                        else
                        {
                            userDetails[levelProperty] = new
                            {
                                UserId = (string)null,
                                UserName = (string)null
                            };
                        }
                    }

                    var matrixResult = new
                    {
                        MatrixId = matrix.MatrixId,
                        MatrixName = matrix.MatrixName,
                        Type = matrix.Type,
                        ChangedBy = matrix.Changedby,
                        ChangedOn = matrix.Changedon,  
                        UserDetails = userDetails 
                    };

                    resultData.Add(matrixResult);
                }

                return Ok(resultData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while fetching user data. Please try again later.");
            }
        }
    }
}
