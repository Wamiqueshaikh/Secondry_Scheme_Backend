using System;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using Aspnetcorewebapi.Models;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OfficeOpenXml;
using static Aspnetcorewebapi.Controllers.PayoutCreation;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Cn_Create : ControllerBase
    {
        SQLHelper CN = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;
        /// </summary>
        public SqlConnection? conn;
        public Cn_Create(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;
            string conString = Configuration.GetConnectionString("dbcs");
            conn = new SqlConnection(conString);

        }

        [HttpPost]
        public async Task<ActionResult<string>> CnDataInsert(string payoutid, string UserId)
        {
            try
            {
                string ab = string.Empty;
                string jsonclass = string.Empty;
                int CNID = 1;
                // Fetch the latest PayoutHeader record to generate the new PayoutId
                int totalCount = context.RequestedCns.Select(s => s.CnRequestId).Distinct().Count();
                //var result1 = context.RequestedCns.OrderByDescending(er => er.Sno).FirstOrDefault();

                if (totalCount != null)
                {
                    CNID = Convert.ToInt32(totalCount);
                    CNID = CNID + 1;
                }

                // Generate the PayoutId string
                ab = GenerateCnId(CNID);

                //string payoutid = "123";
                var PayoutCnData = await context.PayoutCnData
                    .Where(ab => ab.Payoutid == payoutid) // Convert Payoutid to string
                    .ToListAsync();
                if (PayoutCnData == null || !PayoutCnData.Any())
                {
                    return Ok("Data not Available in PayoutCnData.");
                }
                //var jsonResult = System.Text.Json.JsonSerializer.Serialize(PayoutCnData);

                jsonclass = jsonclass + "{\"Payout_ID\":\"" + payoutid + "\",\"ImpData\":[";
                //,\"Header_Text\":\"" + objcrt.Header_Text + "\",\"Sales_Org\":\"" + objcrt.Sales_Org + "\",\"Dist_Channel\":\"" + objcrt.Dist_Channel + "\",\"Division\":\"" + objcrt.Division + "\",\"Customer\":\"" + distinctCustomer[j] + "\",\"Plant\":\"" + plant+ "\",\"ImpData\":[";
                string data = string.Empty;
                string sImpData = string.Empty;
                //sImpData = sImpData + "\" ImpData\":[;
                int lnItm = 10;
                for (int k = 0; k < PayoutCnData.Count; k++)
                {
                    //string[] arMatrial = arrItemGrp[k].ToString().Split('_');
                    sImpData = sImpData + "{\"Header_Text\":\"" + PayoutCnData[k].HeaderText + "\",\"Sales_Org\":\"" + PayoutCnData[k].SalesOrg + "\",\"Dist_Channel\":\"" + PayoutCnData[k].DistChannel + "\",\"Division\":\"" + PayoutCnData[k].Division + "\",\"Customer\":\"" + PayoutCnData[k].Customer + "\",\"Plant\":\"" + PayoutCnData[k].Plant + "\",\"Line_Item\":\"" + PayoutCnData[k].Plant + "\",\"Material\":\"" + PayoutCnData[k].ItemCodeSap + "\",\"Quantity\":\"" + PayoutCnData[k].TotalSaleQty + "\",\"Condition_Amount\":\"" + PayoutCnData[k].ConditionAmount + "\"},";
                    lnItm = lnItm + 10;
                }
                //sImpData = sImpData + "]";
                if (!string.IsNullOrEmpty(sImpData))
                {
                    sImpData = sImpData.Substring(0, sImpData.Length - 1);
                }
                jsonclass = jsonclass + sImpData + "]}";

                //#region  Call Token SAP API to get  token
                HttpClient client = new HttpClient();
                //Development
                //string baseAddress = @"https://mil-ci-dev-c9w961z1.authentication.in30.hana.ondemand.com/oauth/token";
                //string grant_type = "client_credentials";
                //string client_id = "sb-1182742e-9443-4da8-82d1-e6d909e194d6!b1739|it-rt-mil-ci-dev-c9w961z1!b148";
                //string client_secret = "860092ce-4630-476d-b9f1-84ab5f2e776c$PPOAlBHGfk4a_NH6z5p-PcBlEL7Xi_p9IRW9MrZBT6U=";
                //production
                string baseAddress = @"https://mil-ci-prd-2n9cteip.authentication.in30.hana.ondemand.com/oauth/token";
                string grant_type = "client_credentials";
                string client_id = "sb-b992a4d2-b79b-404e-9e8e-b7b5f6fa6422!b6432|it-rt-mil-ci-prd-2n9cteip!b148";
                string client_secret = "4d29890b-b882-419a-8892-cc39b8705e7b$I0J2qz5ELItnebeZG17E7beSW41WFJcIOMM5_lH0St0=";
                var form = new Dictionary<string, string>
                {
                    {"grant_type", grant_type},
                    {"client_id", client_id},
                    {"client_secret", client_secret},
                };

                HttpResponseMessage tokenResponse = await client.PostAsync(baseAddress, new FormUrlEncodedContent(form));
                var jsonContent = await tokenResponse.Content.ReadAsStringAsync();
                cToken tok = JsonConvert.DeserializeObject<cToken>(jsonContent);
                //#endregion to get token

                // #region Call SAP API with requested parameter and get response from sap api 
                //Devlopment
                //string ba = "https://mil-ci-dev-c9w961z1.it-cpi021-rt.cfapps.in30.hana.ondemand.com/http/QA/sap/edw/transaction/creditnote";
                //Production
                string ba = "https://mil-ci-prd-2n9cteip.it-cpi021-rt.cfapps.in30.hana.ondemand.com/http/sap/edw/transaction/creditnote";

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(ba),
                    Content = new StringContent(jsonclass, Encoding.UTF8, MediaTypeNames.Application.Json), // or "application/json" in older versions
                };
                var client1 = new HttpClient();
                var authheader = new AuthenticationHeaderValue("Bearer", tok.AccessToken);
                client1.DefaultRequestHeaders.Authorization = authheader;
                var response = await client1.SendAsync(request).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (!responseBody.Contains("["))
                {
                    responseBody = responseBody.Replace("\"RetData\":{", "\"RetData\":[{").Replace("}}", "}]}");
                }
                RetDataWrapper result = JsonConvert.DeserializeObject<RetDataWrapper>(responseBody);

                List<RetDataItem> retDataList = result.RetData;

                foreach (var cndatasave in retDataList)
                {
                    /*var DistributorSapCode = (from a in context.PayoutCnData
                                              where a.Payoutid == cndatasave.Payout_ID
                                              select a.DistributorCodeSap).Distinct().ToList();
                    if (DistributorSapCode.Count == 0)
                    {
                        continue;
                    }
                    string concatenatedDistributorCodes = string.Join(",", DistributorSapCode);*/


                    DateTime currentDate = DateTime.Now;
                    string TodayDate = currentDate.ToString("yyyy/MM/dd");
                   
                        var newTableRecord = new RequestedCn
                        {

                            Payoutid = cndatasave.Payout_ID,
                            CnRequestId = ab,
                            DistributorCodeSap = cndatasave.Customer,
                            CreditMemo = cndatasave.Credit_Memo,
                            Invoice = cndatasave.Invoice,
                            ErrorType = cndatasave.Error_Type,
                            ErrorMessage = cndatasave.Error_Message,
                            HeaderText = cndatasave.Header_Text,
                            Createdon = Convert.ToDateTime(TodayDate),
                            Createdby = UserId
                        };
                        context.RequestedCns.Add(newTableRecord);
                        if (cndatasave.Error_Type == "S")
                        {
                            var recordToUpdate = context.PayoutHeaders.FirstOrDefault(a => a.Payoutid == cndatasave.Payout_ID);
                            recordToUpdate.Cnstatus = "Yes";
                        }

                    }
                
                await context.SaveChangesAsync();

                return Ok($"CN created successfully with CnRequestId: {ab}");
            }
            catch (Exception ex)
            {
                // Log the exception and return a meaningful error message
                // Optionally, you can log the exception to a file, database, or monitoring system here

                return BadRequest($"An error occurred while processing the request: {ex.Message}");
            }
        }

        [HttpGet]
        public string GenerateCnId(int CNID)
        {
            string CN_CREATATION = "Req" + CNID.ToString().PadLeft(9, '0');
            return CN_CREATATION;
        }


        [HttpGet("CN-GETDATA")]
        public async Task<ActionResult<IEnumerable<RequestedCn>>> GetCnData([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 300)
        {
            if (chunkNumber <= 0 || chunkSize <= 0)
            {
                return BadRequest("Chunk number and chunk size must be greater than zero.");
            }
            int skip = (chunkNumber - 1) * chunkSize;

            var cnData = await context.RequestedCns.OrderByDescending(x => x.CnRequestId)
              .Skip(skip)
             .Take(chunkSize)
            .ToListAsync();

            var totalCount = await context.RequestedCns.CountAsync();

            for (int i = 0; i < cnData.Count; i++)
            {
                var userId = int.Parse(cnData[i].Createdby);
                var UserName1 = await context.Users.SingleOrDefaultAsync(u => u.Id == userId);
                if (UserName1 != null)
                {
                    cnData[i].Createdby = UserName1.Username; // Replace with the actual Username field from Users table
                                                              // Replace with the actual Username field from Users table
                }
            }
            // Check if the list is empty
            if (cnData == null || cnData.Count == 0)
            {
                return Ok(new object[0]);
            }
            var data = new { cnData, totalCount };
            return Ok(data);
            // Return an Ok response with the data
            //return Ok(CnData);
        }


        [HttpGet("DownLoadExcel_Cn_GetData")]
        public async Task<ActionResult> CnGETDATAExcelDownLoad()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var cnDataExcelDownLoad = await context.RequestedCns.OrderByDescending(x => x.CnRequestId).ToListAsync();

            for (int i = 0; i < cnDataExcelDownLoad.Count; i++)
            {
                string UserId = cnDataExcelDownLoad[i].Createdby;
                var UserName = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                if (UserName != null)
                {
                    cnDataExcelDownLoad[i].Createdby = UserName.Username; // Replace with the actual Username field from Users table
                                                                          // Replace with the actual Username field from Users table
                }
            }
            if (cnDataExcelDownLoad == null || cnDataExcelDownLoad.Count == 0)
            {

                return NotFound("Data not found.");
            }

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet to the package
                var worksheet = package.Workbook.Worksheets.Add("CnDataExcel");

                worksheet.Cells[1, 1].Value = "cn_request_id";
                worksheet.Cells[1, 2].Value = "payoutid";
                worksheet.Cells[1, 3].Value = "Distributor_Code_SAP";
                worksheet.Cells[1, 4].Value = "Credit_Memo";
                worksheet.Cells[1, 5].Value = "Invoice";
                worksheet.Cells[1, 6].Value = "Error_Type";
                worksheet.Cells[1, 7].Value = "Error_Message";
                worksheet.Cells[1, 8].Value = "createdon";
                worksheet.Cells[1, 9].Value = "createdby";
                worksheet.Cells[1, 10].Value = "Header_text";

                for (int i = 0; i < cnDataExcelDownLoad.Count; i++)
                {
                    int row = i + 2; // start writing from row 2
                    worksheet.Cells[row, 1].Value = cnDataExcelDownLoad[i].CnRequestId;
                    worksheet.Cells[row, 2].Value = cnDataExcelDownLoad[i].Payoutid;
                    worksheet.Cells[row, 3].Value = cnDataExcelDownLoad[i].DistributorCodeSap;
                    worksheet.Cells[row, 4].Value = cnDataExcelDownLoad[i].CreditMemo;
                    worksheet.Cells[row, 5].Value = cnDataExcelDownLoad[i].Invoice;
                    worksheet.Cells[row, 6].Value = cnDataExcelDownLoad[i].ErrorType;
                    worksheet.Cells[row, 7].Value = cnDataExcelDownLoad[i].ErrorMessage;
                    worksheet.Cells[row, 8].Value = cnDataExcelDownLoad[i].Createdon?.ToString("dd/MM/yyyy"); ;
                    worksheet.Cells[row, 9].Value = cnDataExcelDownLoad[i].Createdby;
                    worksheet.Cells[row, 10].Value = cnDataExcelDownLoad[i].HeaderText;
                }


                // Set the content type for Excel file download
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CnDataExcel.xlsx");
            }
        }

        [HttpGet("Created-CN-GETDATA")]
        public async Task<ActionResult> GetPayoutData([FromQuery] int chunkNumber = 1, [FromQuery] int chunkSize = 300)
        {
            try
            {
                if (chunkNumber <= 0 || chunkSize <= 0)
                {
                    return BadRequest("Chunk number and chunk size must be greater than zero.");
                }

                int skip = (chunkNumber - 1) * chunkSize;
                var PayoutDataGet = await context.PayoutHeaders
                             .Where(p => p.Cnstatus != "Yes" && p.ApprovalStatus == "A")
                             .OrderByDescending(g => g.Payoutid)
                             .Skip(skip)
                             .Take(chunkSize)
                             .ToListAsync();

                var totalCount = await context.PayoutHeaders.Where(p => p.Cnstatus != "Yes" && p.ApprovalStatus == "A").CountAsync();


                for (int i = 0; i < PayoutDataGet.Count; i++)
                {
                    string UserId = PayoutDataGet[i].Createdby;
                    var UserName = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                    if (UserName != null)
                    {
                        PayoutDataGet[i].Createdby = UserName.Username;

                    }
                }
                if (PayoutDataGet == null || PayoutDataGet.Count == 0)
                {
                    // Return a NotFound status if no data exists
                    return NotFound("PayoutHeaders Data not found.");
                }


                if (!PayoutDataGet.Any())
                {
                    return NotFound($"No Payout Data found for chunk number {chunkNumber}.");
                }

                var TotalCount = new { PayoutDataGet, totalCount };
                return Ok(TotalCount);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("DownLoadExcel_Created-CN-GETDATA")]
        public async Task<ActionResult> GETDATAExcelDownLoad()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Fetch the list asynchronously
            //var massTransactions = await context.MassTransactions.ToListAsync();

            var PayoutDataGetForExcel = await context.PayoutHeaders
                             .Where(p => p.Cnstatus != "Yes" && p.ApprovalStatus == "A")
                             .OrderByDescending(g => g.Payoutid)
                             .ToListAsync();

            for (int i = 0; i < PayoutDataGetForExcel.Count; i++)
            {
                string UserId = PayoutDataGetForExcel[i].Createdby;
                var UserName = await context.Users.SingleOrDefaultAsync(u => u.Id == Convert.ToInt32(UserId));
                if (UserName != null)
                {
                    PayoutDataGetForExcel[i].Createdby = UserName.Username; // Replace with the actual Username field from Users table
                                                                            // Replace with the actual Username field from Users table
                }
            }
            if (PayoutDataGetForExcel == null || PayoutDataGetForExcel.Count == 0)
            {

                return NotFound("Data not found.");
            }

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet to the package
                var worksheet = package.Workbook.Worksheets.Add("CreateCnExcel");

                // Add headers to the worksheet (assuming ParentChildMappingList has these properties)
                //worksheet.Cells[1, 1].Value = "sno";  // Serial number column
                worksheet.Cells[1, 1].Value = "SchemeId";
                worksheet.Cells[1, 2].Value = "Customer";
                worksheet.Cells[1, 3].Value = "Net_qty";
                worksheet.Cells[1, 4].Value = "Net_amount";
                worksheet.Cells[1, 5].Value = "points_samebranch";
                worksheet.Cells[1, 6].Value = "points_allbranch";
                worksheet.Cells[1, 7].Value = "qtn_qty";
                worksheet.Cells[1, 8].Value = "qtn_points";
                worksheet.Cells[1, 9].Value = "slabachieved_sb";
                worksheet.Cells[1, 10].Value = "slabachieved_ab";
                worksheet.Cells[1, 11].Value = "payoutachieved_sb";
                worksheet.Cells[1, 12].Value = "payoutachieved_ab";
                worksheet.Cells[1, 13].Value = "payoutamount_sb";
                worksheet.Cells[1, 14].Value = "payoutamount_ab";
                worksheet.Cells[1, 15].Value = "SchemeName";
                worksheet.Cells[1, 16].Value = "SchemeSequence";
                worksheet.Cells[1, 17].Value = "BA_Name";
                worksheet.Cells[1, 18].Value = "Branch_code";
                worksheet.Cells[1, 19].Value = "BA_Type";
                worksheet.Cells[1, 20].Value = "Dealer_Type";
                worksheet.Cells[1, 21].Value = "BA_Region";
                worksheet.Cells[1, 22].Value = "payoutid";
                worksheet.Cells[1, 23].Value = "createdon";
                worksheet.Cells[1, 24].Value = "createdby";
                worksheet.Cells[1, 25].Value = "payout_type";
                worksheet.Cells[1, 26].Value = "Matrix_Id";
                worksheet.Cells[1, 27].Value = "Approver_ID";
                worksheet.Cells[1, 28].Value = "Approval_Status";
                worksheet.Cells[1, 29].Value = "Approver_Level";
                worksheet.Cells[1, 30].Value = "Approver_Date";
                worksheet.Cells[1, 31].Value = "cnstatus";

                for (int i = 0; i < PayoutDataGetForExcel.Count; i++)
                {
                    int row = i + 2; // start writing from row 2
                    worksheet.Cells[row, 1].Value = PayoutDataGetForExcel[i].SchemeId;
                    worksheet.Cells[row, 2].Value = PayoutDataGetForExcel[i].Customer;
                    worksheet.Cells[row, 3].Value = PayoutDataGetForExcel[i].NetQty;
                    worksheet.Cells[row, 4].Value = PayoutDataGetForExcel[i].NetAmount;
                    worksheet.Cells[row, 5].Value = PayoutDataGetForExcel[i].PointsSamebranch;
                    worksheet.Cells[row, 6].Value = PayoutDataGetForExcel[i].PointsAllbranch;
                    worksheet.Cells[row, 7].Value = PayoutDataGetForExcel[i].QtnQty;
                    worksheet.Cells[row, 8].Value = PayoutDataGetForExcel[i].QtnPoints;
                    worksheet.Cells[row, 9].Value = PayoutDataGetForExcel[i].SlabachievedSb;
                    worksheet.Cells[row, 10].Value = PayoutDataGetForExcel[i].SlabachievedAb;
                    worksheet.Cells[row, 11].Value = PayoutDataGetForExcel[i].PayoutachievedSb;
                    worksheet.Cells[row, 12].Value = PayoutDataGetForExcel[i].PayoutachievedAb;
                    worksheet.Cells[row, 13].Value = PayoutDataGetForExcel[i].PayoutamountSb;
                    worksheet.Cells[row, 14].Value = PayoutDataGetForExcel[i].PayoutamountAb;
                    worksheet.Cells[row, 15].Value = PayoutDataGetForExcel[i].SchemeName;
                    worksheet.Cells[row, 16].Value = PayoutDataGetForExcel[i].SchemeSequence;
                    worksheet.Cells[row, 17].Value = PayoutDataGetForExcel[i].BaName;
                    worksheet.Cells[row, 18].Value = PayoutDataGetForExcel[i].BranchCode;
                    worksheet.Cells[row, 19].Value = PayoutDataGetForExcel[i].BaType;
                    worksheet.Cells[row, 20].Value = PayoutDataGetForExcel[i].DealerType;
                    worksheet.Cells[row, 21].Value = PayoutDataGetForExcel[i].BaRegion;
                    worksheet.Cells[row, 22].Value = PayoutDataGetForExcel[i].Payoutid;
                    worksheet.Cells[row, 23].Value = PayoutDataGetForExcel[i].Createdon?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 24].Value = PayoutDataGetForExcel[i].Createdby;
                    worksheet.Cells[row, 25].Value = PayoutDataGetForExcel[i].PayoutType;
                    worksheet.Cells[row, 26].Value = PayoutDataGetForExcel[i].MatrixId;
                    worksheet.Cells[row, 27].Value = PayoutDataGetForExcel[i].ApproverId;
                    worksheet.Cells[row, 28].Value = PayoutDataGetForExcel[i].ApprovalStatus;
                    worksheet.Cells[row, 29].Value = PayoutDataGetForExcel[i].ApproverLevel;
                    worksheet.Cells[row, 30].Value = PayoutDataGetForExcel[i].ApproverDate?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 31].Value = PayoutDataGetForExcel[i].Cnstatus;
                }


                // Set the content type for Excel file download
                var fileContents = package.GetAsByteArray();

                // Return the file as a downloadable response
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CreateCnExcel.xlsx");
            }
        }

    }
}
