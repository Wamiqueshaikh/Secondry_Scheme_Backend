using System.Data;
using Aspnetcorewebapi.Models;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Humanizer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using static Aspnetcorewebapi.Controllers.PayoutCreation;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayoutCreation : ControllerBase
    {
        //SQLHelper PB = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        private readonly IEnumerable<object> payoutParams;
        public IConfiguration? Configuration;
        SqlParameter param = null;
        public SqlConnection? conn;

        public PayoutCreation(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;
            string conString = Configuration.GetConnectionString("dbcs");
            conn = new SqlConnection(conString);
        }
        // code by rohit
        
        [HttpPost]
        public async Task<IActionResult> CreatePayout([FromBody] List<PayoutPrams> payouts)
        {
            try
            {
                // Loop through each payout record
                foreach (var obj in payouts)
                {
                    string a = string.Empty;
                    int PayoutId = 1;
                    string UserId = obj.Userid;

                    // Fetch the latest PayoutHeader record to generate the new PayoutId
                    int totalCount = context.PayoutHeaders.Select(s => s.Payoutid).Distinct().Count();
                    //var result1 = context.PayoutHeaders.OrderByDescending(er => er.Sno).FirstOrDefault();

                    if (totalCount != null)
                    {
                        PayoutId = Convert.ToInt32(totalCount);
                        PayoutId = PayoutId + 1;
                    }

                    // Generate the PayoutId string
                    a = GeneratePayoutId(PayoutId);

                    // Fetch data from Groupedtables based on SchemeId and BA_GSTIN
                    var GroupedtableData = await context.Groupedtables
                        .Where(ab => ab.SchemeId == obj.SchemeId && ab.Customer == obj.BA_GSTIN)
                        .ToListAsync();

                    if (GroupedtableData == null || GroupedtableData.Count == 0)
                    {
                        return NotFound($"No matching records found for SchemeId: {obj.SchemeId} and BA_GSTIN: {obj.BA_GSTIN}");
                    }

                    DateTime currentDate = DateTime.Now;
                    string TodayDate = currentDate.ToString("yyyy/MM/dd");

                    // Insert data into PayoutHeaders
                    foreach (var item in GroupedtableData)
                    {
                        var newTableRecord = new PayoutHeader
                        {
                            Payoutid = a,
                            SchemeId = item.SchemeId,
                            Customer = item.Customer,
                            NetQty = item.NetQty,
                            NetAmount = item.NetAmount,
                            PointsSamebranch = item.PointsSamebranch,
                            PointsAllbranch = item.PointsAllbranch,
                            QtnQty = item.QtnQty,
                            QtnPoints = item.QtnPoints,
                            SlabachievedSb = item.SlabachievedSb,
                            SlabachievedAb = item.SlabachievedAb,
                            PayoutachievedSb = item.PayoutachievedSb,
                            PayoutachievedAb = item.PayoutachievedAb,
                            PayoutamountSb = item.PayoutamountSb,
                            PayoutamountAb = item.PayoutamountAb,
                            SchemeName = item.SchemeName,
                            SchemeSequence = item.SchemeSequence,
                            BaName = item.BaName,
                            BranchCode = item.BranchCode,
                            BaType = item.BaType,
                            DealerType = item.DealerType,
                            BaRegion = item.BaRegion,
                            Createdby = UserId,
                            PayoutType = obj.Type,
                            MatrixId = "APM000002",
                            ApproverLevel = "L1",
                            Createdon = Convert.ToDateTime(TodayDate),
                            ApproverDate = Convert.ToDateTime(TodayDate),
                            ApprovalStatus = "W",
                            ApproverId = UserId
                        };
                        context.PayoutHeaders.Add(newTableRecord);
                    }

                    // Fetch data from Table2 based on SchemeId and BA_GSTIN
                    var Table2Data = await context.Table2s
                        .Where(ac => ac.SchemeId == obj.SchemeId && ac.Customer == obj.BA_GSTIN)
                        .ToListAsync();

                    // Insert data into PayoutItems
                    foreach (var item in Table2Data)
                    {
                        var newTableItem = new PayoutItem
                        {
                            Payoutid = a,
                            SchemeId = item.SchemeId,
                            Customer = item.Customer,
                            StartDate = item.StartDate,
                            EndDate = item.EndDate,
                            Category = item.Category,
                            Point = item.Point,
                            SecSaleInvId = item.SecSaleInvId,
                            SalesBranch = item.SalesBranch,
                            VoucherNo = item.VoucherNo,
                            VoucherDate = item.VoucherDate,
                            DistributorCode = item.DistributorCode,
                            DistributorCodeSap = item.DistributorCodeSap,
                            DistributorName = item.DistributorName,
                            ItemCodeSap = item.ItemCodeSap,
                            SaleQty = item.SaleQty,
                            Amount = item.Amount,
                            TransactionType = item.TransactionType,
                            CreatedOn = item.CreatedOn,
                            PointsSamebranch = item.PointsSamebranch,
                            PointsAllbranch = item.PointsAllbranch,
                            DealerBranch = item.DealerBranch,
                            QtnQty = item.QtnQty,
                            QtnPoints = item.QtnPoints,
                            ItemGroup = item.ItemGroup,
                            PayoutSb = item.PayoutSb,
                            PayoutAb = item.PayoutAb,
                            PayoutamtSb = item.PayoutamtSb,
                            PayoutamtAb = item.PayoutamtAb,
                            SlabAb = item.SlabAb,
                            SlabSb = item.SlabSb,
                            BaGstin = item.BaGstin
                        };
                        context.PayoutItems.Add(newTableItem);
                    }
                    await context.SaveChangesAsync();

                    // SQL database operation
                    using (var conn = new SqlConnection("Server=192.168.2.38,1433;User Id=saisatwik;Password=Sai@Satwik#$;Database=MerinoSecScheme;Trusted_Connection=False;MultipleActiveResultSets=True;"))
                    {
                        try
                        {
                            await conn.OpenAsync();

                            // Validate the connection
                            if (conn.State != ConnectionState.Open)
                            {
                                return StatusCode(500, "Failed to open the connection.");
                            }

                            // Create parameters and handle nulls
                            var schemeIdParameter = new SqlParameter("@schemeid", SqlDbType.VarChar, 50)
                            {
                                Value = obj.SchemeId ?? (object)DBNull.Value
                            };

                            var baGstinParameter = new SqlParameter("@ba_gstin", SqlDbType.VarChar, 15)
                            {
                                Value = obj.BA_GSTIN ?? (object)DBNull.Value
                            };

                            // Create and configure the SQL command
                            using (var cmd = new SqlCommand("insert_data_payout_cn_data", conn))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                // Add parameters to the SQL command
                                cmd.Parameters.Add(schemeIdParameter);
                                cmd.Parameters.Add(baGstinParameter);

                                // Execute the stored procedure
                                var result = await cmd.ExecuteNonQueryAsync();

                                if (result > 0)
                                {
                                    Console.WriteLine("Data inserted successfully.");
                                }
                                else
                                {
                                    Console.WriteLine("No rows affected.");
                                }
                            }
                        }
                        catch (SqlException ex)
                        {
                            // Handle SQL exceptions
                            Console.WriteLine("SQL Error: " + ex.Message);
                            return StatusCode(500, $"SQL Error: {ex.Message}");
                        }
                        catch (Exception ex)
                        {
                            // Handle general exceptions
                            Console.WriteLine("Error: " + ex.Message);
                            return StatusCode(500, $"Error: {ex.Message}");
                        }
                    }
                    if (payouts.Count == 1)
                    {
                        return Ok($"Payouts created successfully. Payout ID: {a}");
                    }
                }

                return Ok($"Payouts created successfully. Total count: {payouts.Count}");
            }
            catch (Exception ex)
            {
                // Log the exception and return an appropriate response
                //Console.WriteLine("Exception: " + ex.Message);
                return BadRequest($"An error occurred while processing the request: {ex.Message}");
            }
        }



        [HttpGet]
        public string GeneratePayoutId(int PayoutId)
        {
            string PayoutCreation = string.Empty;

            if (PayoutId == 1)
            {

                PayoutCreation = "ZP1" + "000000" + 1;
            }
            else
            {
                if (PayoutId < 10)
                {
                    PayoutCreation = "ZP1" + "00000" + (PayoutId).ToString();
                }
                if (PayoutId >= 10 && PayoutId < 100)
                {
                    PayoutCreation = "ZP1" + "00000" + (PayoutId).ToString();
                }
                if (PayoutId >= 100)
                {
                    PayoutCreation = "ZP1" + "00000" + (PayoutId).ToString();
                }
            }
            return PayoutCreation;
        }
        public class PayoutPrams
        {
            public string Userid { get; set; }
            public string SchemeId { get; set; }
            public string BA_GSTIN { get; set; }
            public string Type { get; set; }
        }

    }
}
