using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UpdateApproverPayoutController : ControllerBase
    {
        //SQLHelper sh = null;
        //private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        //public static IConfiguration Configuration;
        private readonly Ado_dbContext _context;
        public UpdateApproverPayoutController(Ado_dbContext context)
        {
            //_hostingEnvironment = hostingEnvironment;
            //Configuration = configuration;
            _context = context;
        }
        [HttpPost("approve")]
        public IActionResult ApprovePayout([FromBody] ApprovalRequest request)
        {
            // var payout = _context.PayoutHeaders.FirstOrDefault(ph => ph.MatrixId == request.MatrixId && ph.ApproverId == request.ApprovalId && ph.SchemeId == request.SchemeId);
            var payouts = _context.PayoutHeaders
                          .Where(ph => ph.Payoutid == request.PayoutId)

                          .ToList();

            if (payouts == null)
                return NotFound("Payout header not found.");

            var approvalMaster = _context.ApprovalMasters.FirstOrDefault(am => am.MatrixId == request.MatrixId);
            if (approvalMaster == null)
                return NotFound("Approval master not found.");

            foreach (var payout in payouts) // Loop through each record
            {
                if (!IsValidApprover(payout.ApproverLevel, payout.ApproverId, approvalMaster, request.ApprovalId))
                    return BadRequest("Invalid approver ID for the current approval level.");

                if (request.ApprovalStatus == "R")
                {
                    payout.ApprovalStatus = "R";
                    payout.ApproverId = "5";
                    payout.ApproverLevel = "L1";

                    _context.SaveChanges();
                    return Ok(payouts);
                }

                
                string nextApproverId;
                switch (payout.ApproverLevel)
                {
                    case "L1":
                        //nextApproverId = approvalMaster.Level2;
                        nextApproverId = approvalMaster.Level2.ToString();
                        payout.ApproverLevel = "L2";
                        break;
                    case "L2":
                        //nextApproverId = approvalMaster.Level3;
                        nextApproverId = approvalMaster.Level3.ToString();
                        payout.ApproverLevel = "L3";
                        break;

                    case "L3":
                        //nextApproverId = approvalMaster.Level3;
                        nextApproverId = approvalMaster.Level3.ToString();
                        payout.ApproverLevel = "L4";
                        break;

                    case "L4":
                        //nextApproverId = approvalMaster.Level3;
                        nextApproverId = approvalMaster.Level3.ToString();
                        payout.ApproverLevel = "L5";
                        break;

                    case "L5":
                        //nextApproverId = approvalMaster.Level3;
                        nextApproverId = approvalMaster.Level3.ToString();
                        payout.ApproverLevel = "L6";
                        break;

                    case "L6":
                        //nextApproverId = approvalMaster.Level3;
                        nextApproverId = approvalMaster.Level3.ToString();
                        payout.ApproverLevel = "L7";
                        break;

                    case "L7":
                        //nextApproverId = approvalMaster.Level3;
                        nextApproverId = approvalMaster.Level3.ToString();
                        payout.ApproverLevel = "L8";
                        break;

                    case "L8":
                        //nextApproverId = approvalMaster.Level3;
                        nextApproverId = approvalMaster.Level3.ToString();
                        payout.ApproverLevel = "L9";
                        break;

                    case "L9":
                        //nextApproverId = approvalMaster.Level3;
                        nextApproverId = approvalMaster.Level3.ToString();
                        payout.ApproverLevel = "L10";
                        break;

                    case "L10":
                        //nextApproverId = approvalMaster.Level3;
                        return NotFound("Level 11 is Not found");
                    //nextApproverId = approvalMaster.Level3.ToString();
                    //payout.ApproverLevel = "L3";

                    // Add cases for other levels up to L10 as needed
                    default:
                        return BadRequest("Invalid approval level.");
                }

                payout.ApproverId = nextApproverId;
                payout.ApprovalStatus = request.ApprovalStatus;
              // payout.ApprovalStatus = request.ApprovalStatus == "Complete" ? "A" : "W";
                payout.ApproverDate = DateTime.Now;
            }
            _context.SaveChanges();
            return Ok("Payout Approved Succesfully");
        }

        //            string msg = string.Empty;
        //            SQLHelper sh = new SQLHelper(Configuration);
        //            try
        //            {
        //                SqlCommand cmd;
        //                SqlParameter[] parms = new SqlParameter[5];
        //                parms[0] = new SqlParameter("@MatrixId", SqlDbType.VarChar);
        //                parms[0].Value = obj.MatrixId;
        //                parms[1] = new SqlParameter("@Status", SqlDbType.VarChar);
        //                parms[1].Value = obj.ApprovalStatus;
        //                parms[2] = new SqlParameter("@UserId", SqlDbType.VarChar);
        //                parms[2].Value = obj.UserId;
        //                parms[3] = new SqlParameter("@SchemeId", SqlDbType.VarChar);
        //                parms[3].Value = obj.SchemeId;
        //                parms[4] = new SqlParameter("@Level", SqlDbType.VarChar);
        //                parms[4].Value = obj.Level;

        //                cmd = new SqlCommand();
        //                foreach (SqlParameter p in parms)
        //                {
        //                    cmd.Parameters.Add(p);
        //                }
        //                cmd.CommandText = "usp_UpdatePayoutApproverLevel";
        //                cmd.CommandType = CommandType.StoredProcedure;

        //                int iResult = await sh.UpdateApproverLevel(cmd);
        //                if (iResult == 1)
        //                {
        //                    msg = "Payout level has been updated successfully.";
        //                }
        //                else if (iResult == 11)
        //                {
        //                    msg = "This user does not have the authority to approve the Payout.";
        //                }
        //                else if (iResult == 2)
        //                {
        //                    msg = "Payout has been rejected successfully.";
        //                }
        //                else
        //                {
        //                    msg = "This user does not have the authority to reject the Payout";
        //                }
        //            }

        //            catch (Exception ex)
        //            {
        //                List<clsBadRequestApprove> objList = new List<clsBadRequestApprove>();
        //                clsBadRequestApprove objData = new clsBadRequestApprove();
        //                objData.ErrorCode = "400";
        //                objData.ErrorMessage = "Error Occured.";
        //                objList.Add(objData);
        //                return BadRequest(objList);
        //            }
        //            return msg;
        //        }
        //    }
        //    public class clsBadRequestApprove
        //    {
        //        public string ErrorCode { get; set; }
        //        public string ErrorMessage { get; set; }
        //    }
        //}


        private bool IsValidApprover(string approverLevel, string currentApproverId, ApprovalMaster approvalMaster, string submittedApproverId)
        {
            switch (approverLevel)
            {
                case "L1":
                    return approvalMaster.Level2 == submittedApproverId;
                case "L2":
                    return approvalMaster.Level3 == submittedApproverId;
                case "L3":
                    return approvalMaster.Level4 == submittedApproverId;
                case "L4":
                    return approvalMaster.Level5 == submittedApproverId;
                case "L5":
                    return approvalMaster.Level6 == submittedApproverId;
                case "L6":
                    return approvalMaster.Level7 == submittedApproverId;
                case "L7":
                    return approvalMaster.Level8 == submittedApproverId;
                case "L8":
                    return approvalMaster.Level9 == submittedApproverId;
                case "L9":
                    return approvalMaster.Level10 == submittedApproverId;
                case "L10":
                    return approvalMaster.Level10 == submittedApproverId;
                //case "L11":
                //    return NotFound();





                // Extend cases as necessary
                default:
                    return false;
            }
        }
    }
}
