using Aspnetcorewebapi.Models;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.DotNet.MSIdentity.Shared;
using Microsoft.DotNet.Scaffolding.Shared.CodeModifier.CodeChange;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using NuGet.Common;
using System;
using System.Collections;
using System.Data;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CNCreationController : ControllerBase
    {

        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public CNCreationController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpPost]
        public async Task<ActionResult<string>> CNCreation(RequstedCN obj)
        {

            try
            {
                string sLAM = "1-LAM";
                ArrayList arList = new ArrayList();
                arList.Add("1-LAM");
                arList.Add("2-LAM-FINISH");
                arList.Add("3-LAM-HG");
                arList.Add("4-LAM-SLC");
                arList.Add("CAL+");
                arList.Add("SPECTRUM");
                arList.Add("1-FLEX-SF");
                arList.Add("B GRADE");
                arList.Add("DECOCAL");
                arList.Add("3-LAM-HG");
                arList.Add("OTHER");
                arList.Add("2-FLEX-Finish");

                string msg = string.Empty;
                string data = string.Empty;
                string sImpData = string.Empty;
                string plant = string.Empty;
                string PrevBrand = "";
                string Material = "";
                int qty = 0;
                int amt = 0;
                int lnItm = 0;
                string prevCustomer = string.Empty;
                string jsonclass = string.Empty;
                ArrayList arr = new ArrayList();
                string[] arrCustomer = obj.Customer.Split(',');
                string[] distinctCustomer = arrCustomer.Distinct().ToArray();
                jsonclass = jsonclass + "{\"Payout_ID\":\"" + obj.CustomerReference + "\",\"ImpData\":[";
                for (int j = 0; j < distinctCustomer.Length; j++)
                {

                    if (!arr.Contains(distinctCustomer[j].ToString()))
                    {
                        SqlCommand cmd1 = new SqlCommand();
                        SqlParameter[] Parameters = new SqlParameter[1];
                        Parameters[0] = new SqlParameter("@Customer", SqlDbType.VarChar);
                        Parameters[0].Value = arrCustomer[j];

                        foreach (SqlParameter p in Parameters)
                        {
                            cmd1.Parameters.Add(p);
                        }
                        SQLHelper sh = new SQLHelper(Configuration);
                        cmd1.CommandText = "usp_GetPlant";
                        cmd1.CommandType = CommandType.StoredProcedure;
                        DataTable dt = new DataTable();// await sh.FillPlantDataTable(cmd1);


                        //  #region Save requested data in to DB


                        if (dt.Rows.Count > 0)
                        {
                            plant = Convert.ToString(dt.Rows[0]["Plant"]);
                        }
                        else
                            plant = "1001";
                        //for (int i = 0; i < dt.Rows.Count; i++)
                        //{

                        msg = "";
                        CNCreated objcrt = new CNCreated();
                        objcrt.Payout_ID = obj.CustomerReference;
                        // objcrt.Line_Item = Convert.ToString(dt.Rows[i]["Brand_Group"]);
                        objcrt.Sales_Org = obj.SalesOrganisation;
                        objcrt.Dist_Channel = obj.DistributionChannel;
                        objcrt.Division = "10";// Sunil obj.DivisionCustomer;
                        objcrt.Customer = "0031000010";//Sunil obj.Customer;
                        objcrt.Plant = plant;// Convert.ToString(dt.Rows[i]["Plant"]);//Sunil obj.Plant
                        objcrt.Material = "PDCBMEXHMCBNFZAS1800AASFP021581SF021581";//Sunil obj.Material;
                        objcrt.Quantity = obj.Quantity;
                        objcrt.Condition_Amount = obj.ConditionAmount;
                        objcrt.Header_Text = obj.schemeid + "," + obj.SchemeName;// + "," + obj.BACode + "," + obj.BAName;
                                                                                 //  #endregion
                                                                                 //sunil request objcrt.Header_Text =obj.schemeid+","+obj.SchemeName+","+obj.bacode+","+obj.ba;


                        //  #region commented parameter

                        //objcrt.Payout_ID = "1234";
                        //objcrt.Line_Item = "10";
                        //objcrt.Sales_Org = "1000";
                        //objcrt.Dist_Channel = "01";
                        //objcrt.Division = "11";
                        //objcrt.Customer = "0031000010";
                        //objcrt.Plant = "1005";
                        //objcrt.Material = "PDCBMEXHMCBNFZAS1800AASFP021581SF021581";
                        //objcrt.Quantity = "10";
                        //objcrt.Condition_Amount = "1000";
                        //objcrt.Header_Text = "TestCNitem1";
                        //  #endregion

                        // string[] BrandGroup = Convert.ToString(dt.Rows[i]["Brand_Group"]).Split(',');

                        // jsonclass = jsonclass = "{\"Payout_ID\":\"" + objcrt.Payout_ID + "\",\"ImpData\":[{\"Line_Item\":\"10\",\"Sales_Org\":\"" + objcrt.Sales_Org + "\",\"Dist_Channel\":\"" + objcrt.Dist_Channel + "\",\"Division\":\"" + objcrt.Division + "\",\"Customer\":\"" + objcrt.Customer + "\",\"Plant\":\"1005\",\"Material\":\"" + objcrt.Material + "\",\"Quantity\":\"" + objcrt.Quantity + "\",\"Condition_Amount\":\"" + objcrt.Condition_Amount + "\",\"Header_Text\":\"" + objcrt.Header_Text + "\"}]}";
                        //if (BrandGroup.Length > 0)

                        // jsonclass = jsonclass + "{\"Payout_ID\":\"" + objcrt.Payout_ID + "\",\"ImpData\":[";
                        //,\"Header_Text\":\"" + objcrt.Header_Text + "\",\"Sales_Org\":\"" + objcrt.Sales_Org + "\",\"Dist_Channel\":\"" + objcrt.Dist_Channel + "\",\"Division\":\"" + objcrt.Division + "\",\"Customer\":\"" + distinctCustomer[j] + "\",\"Plant\":\"" + plant+ "\",\"ImpData\":[";

                        //sImpData = sImpData + "\" ImpData\":[;

                        // string[] arrItemGrp1 = obj.ItremBrndGrp.Split(',');

                        string[] arrItemGrp = obj.ItremBrndGrp.Split(',');
                        //var arrItremBrndGrp= arrItremBrndGrp

                        //string[] arrItemGrp = arrItremBrndGrp.Distinct().ToArray();



                        //var arrNet_Amounts = obj.Net_Amounts.Split(',');
                        //string[] arrarrNet_Amounts = arrNet_Amounts.Distinct().ToArray();

                        //string[] arrCondAmount = obj.Net_Amounts.Split(',');

                        //string[] arrQty = obj.Qty.Split(',');


                        for (int k = 0; k < arrItemGrp.Length; k++)
                        {

                            //if (k == arrItemGrp.Length-1)
                              //  k = arrItemGrp.Length - 1;
                            if (arList.Contains(arrItemGrp[k].Split('_')[3]))
                            {
                                //if (arrItemGrp[k].Split('_')[3] == sLAM)
                                //{
                                    Material = "";
                                if (k == 0)
                                {
                                    Material = arrItemGrp[k].Split('_')[0];
                                    qty = qty + Convert.ToInt16(arrItemGrp[k].Split('_')[1]);// + Convert.ToInt16(arrItemGrp[k].Split('_')[1]);
                                    amt = amt + Convert.ToInt16(arrItemGrp[k].Split('_')[2]);// + Convert.ToInt16(arrItemGrp[k].Split('_')[2]);
                                }
                                else
                                {
                                    Material = arrItemGrp[k - 1].Split('_')[0];
                                    qty = qty + Convert.ToInt16(arrItemGrp[k].Split('_')[1]);// + Convert.ToInt16(arrItemGrp[k].Split('_')[1]);
                                    amt = amt + Convert.ToInt16(arrItemGrp[k].Split('_')[2]);// + Convert.ToInt16(arrItemGrp[k].Split('_')[2]);

                                }

                                //}
                            }
                           
                            if (PrevBrand != arrItemGrp[k].Split('_')[3] && !string.IsNullOrEmpty(PrevBrand))
                            {
                                k = k - 1;
                                lnItm = lnItm + 10;
                                //if(k!=0)
                                //{
                                //    qty = qty + Convert.ToInt16(arrItemGrp[k - 2].Split('_')[1]) + Convert.ToInt16(arrItemGrp[k - 1].Split('_')[1]);
                                //    amt = amt + Convert.ToInt16(arrItemGrp[k - 2].Split('_')[2]) + Convert.ToInt16(arrItemGrp[k - 1].Split('_')[2]);
                                //}
                                
                                sImpData = sImpData + "{\"Header_Text\":\"" + objcrt.Header_Text + "\",\"Sales_Org\":\"" + objcrt.Sales_Org + "\",\"Dist_Channel\":\"" + objcrt.Dist_Channel + "\",\"Division\":\"" + objcrt.Division + "\",\"Customer\":\"" + distinctCustomer[j] + "\",\"Plant\":\"" + plant + "\",\"Line_Item\":\"" + lnItm + "\",\"Material\":\"" + Material + "\",\"Quantity\":\"" + qty + "\",\"Condition_Amount\":\"" + amt + "\"},";

                                qty = 0; //qty + Convert.ToInt16(arrItemGrp[k].Split('_')[1]);
                                amt = 0;// amt + Convert.ToInt16(arrItemGrp[k].Split('_')[2]);
                                PrevBrand = "";

                            }
                            else
                                PrevBrand = arrItemGrp[k].Split('_')[3];
                            if (k == arrItemGrp.Length - 1)
                            {
                                lnItm = lnItm + 10;
                                //qty = qty + Convert.ToInt16(arrItemGrp[k - 1].Split('_')[1]) + Convert.ToInt16(arrItemGrp[k].Split('_')[1]);
                                //amt = amt + Convert.ToInt16(arrItemGrp[k - 1].Split('_')[2]) + Convert.ToInt16(arrItemGrp[k].Split('_')[2]);
                                Material = arrItemGrp[k].Split('_')[0];
                                sImpData = sImpData + "{\"Header_Text\":\"" + objcrt.Header_Text + "\",\"Sales_Org\":\"" + objcrt.Sales_Org + "\",\"Dist_Channel\":\"" + objcrt.Dist_Channel + "\",\"Division\":\"" + objcrt.Division + "\",\"Customer\":\"" + distinctCustomer[j] + "\",\"Plant\":\"" + plant + "\",\"Line_Item\":\"" + lnItm + "\",\"Material\":\"" + Material + "\",\"Quantity\":\"" + qty + "\",\"Condition_Amount\":\"" + amt + "\"},";
                            }
                                //if (!string.IsNullOrEmpty(PrevBrand))
                            //{

                            //    // json = json + Material + "_" + qty + ",";
                            //    // json = json + "{\"Header_Text\":\"SchemeId\",\"Sales_Org\":\"SalesOrg\",\"Dist_Channel\":\"Chenl\",\"Division\":\"div\",\"Customer\":\"custm\",\"Plant\":\"Plant\",\"Line_Item\":\"" + lnItm + "\",\"Material\":\"" + Material + "\",\"Quantity\":\"" + qty + "\",\"Condition_Amount\":\"" + amt + "\"},";
                            //    sImpData = sImpData + "{\"Header_Text\":\"" + objcrt.Header_Text + "\",\"Sales_Org\":\"" + objcrt.Sales_Org + "\",\"Dist_Channel\":\"" + objcrt.Dist_Channel + "\",\"Division\":\"" + objcrt.Division + "\",\"Customer\":\"" + distinctCustomer[j] + "\",\"Plant\":\"" + plant + "\",\"Line_Item\":\"" + lnItm + "\",\"Material\":\"" + Material + "\",\"Quantity\":\"" + qty + "\",\"Condition_Amount\":\"" + amt + "\"},";
                            //    PrevBrand = "";
                            //    qty = 0;
                            //    amt = 0;
                            //}
                            //else
                            //{
                            //    PrevBrand = arrItemGrp[k].Split('_')[3];
                            //}

                            //string[] arMatrial = arrItemGrp[k].ToString().Split('_');
                            //sImpData = sImpData + "{\"Header_Text\":\"" + objcrt.Header_Text + "\",\"Sales_Org\":\"" + objcrt.Sales_Org + "\",\"Dist_Channel\":\"" + objcrt.Dist_Channel + "\",\"Division\":\"" + objcrt.Division + "\",\"Customer\":\"" + distinctCustomer[j] + "\",\"Plant\":\"" + plant + "\",\"Line_Item\":\"" + lnItm + "\",\"Material\":\"" + arrItemGrp[k].Split('_')[0] + "\",\"Quantity\":\"" + arrItemGrp[k].Split('_')[1] + "\",\"Condition_Amount\":\"" + arrItemGrp[k].Split('_')[2] + "\"},";

                        }
                        //sImpData = sImpData + "]";


                        arr.Add(arrCustomer[j]);
                        lnItm = 0;
                        PrevBrand = "";
                        qty = 0;
                        amt = 0;
                    }
                }

                    if (!string.IsNullOrEmpty(sImpData))
                    {
                        sImpData = sImpData.Substring(0, sImpData.Length - 1);
                    }
                    jsonclass = jsonclass + sImpData + "]}";
                    SqlCommand cmd2 = new SqlCommand();

                        try
                        {
                            SqlParameter[] sqlParameters = new SqlParameter[18];
                            sqlParameters[0] = new SqlParameter("@SalesOrganisation", SqlDbType.VarChar);
                            sqlParameters[0].Value = obj.SalesOrganisation;
                            sqlParameters[1] = new SqlParameter("@DistributionChannel", SqlDbType.VarChar);
                            sqlParameters[1].Value = obj.DistributionChannel;
                            sqlParameters[2] = new SqlParameter("@DivisionCustomer", SqlDbType.VarChar);
                            sqlParameters[2].Value = obj.DivisionCustomer;

                            sqlParameters[3] = new SqlParameter("@Customer", SqlDbType.VarChar);
                            sqlParameters[3].Value = "";// distinctCustomer[j];
                            sqlParameters[4] = new SqlParameter("@Plant", SqlDbType.VarChar);
                            sqlParameters[4].Value = plant; //Convert.ToString(dt.Rows[i]["Plant"]); //obj.Plant;


                            sqlParameters[5] = new SqlParameter("@Line_Item", SqlDbType.VarChar);
                            sqlParameters[5].Value = "";// Convert.ToString(dt.Rows[i]["Brand_Group"]);// obj.Line_Item;
                            sqlParameters[6] = new SqlParameter("@Material", SqlDbType.VarChar);
                            sqlParameters[6].Value = "";// obj.Material;
                            sqlParameters[7] = new SqlParameter("@Quantity", SqlDbType.VarChar);
                            sqlParameters[7].Value = "";// obj.Quantity;
                            sqlParameters[8] = new SqlParameter("@UOM", SqlDbType.VarChar);
                            sqlParameters[8].Value = "";// obj.UOM;
                            sqlParameters[9] = new SqlParameter("@ConditionAmount", SqlDbType.VarChar);
                            sqlParameters[9].Value = "";//obj.ConditionAmount"";
                            sqlParameters[10] = new SqlParameter("@CustomerReference", SqlDbType.VarChar);
                            sqlParameters[10].Value = obj.CustomerReference;
                            sqlParameters[11] = new SqlParameter("@TextId", SqlDbType.VarChar);
                            sqlParameters[11].Value = "";// obj.TextId;

                            sqlParameters[12] = new SqlParameter("@RequestedId", SqlDbType.VarChar, 100);
                            sqlParameters[12].Direction = ParameterDirection.Output;

                            sqlParameters[13] = new SqlParameter("@SchemeId", SqlDbType.VarChar);
                            sqlParameters[13].Value = obj.schemeid;
                            sqlParameters[14] = new SqlParameter("@SchemeName", SqlDbType.VarChar);
                            sqlParameters[14].Value = obj.SchemeName;
                            sqlParameters[15] = new SqlParameter("@BaCode", SqlDbType.VarChar);
                            sqlParameters[15].Value = "";// obj.BACode;
                            sqlParameters[16] = new SqlParameter("@BAName", SqlDbType.VarChar);
                            sqlParameters[16].Value = "";// obj.BAName;
                            sqlParameters[17] = new SqlParameter("@ImpData", SqlDbType.VarChar);
                            sqlParameters[17].Value = sImpData;

                            foreach (SqlParameter p in sqlParameters)
                            {
                                cmd2.Parameters.Add(p);
                            }
                            //   cmd.Parameters.Add(sqlParameters);
                            cmd2.CommandText = "usp_GenerateCN";
                            cmd2.CommandType = CommandType.StoredProcedure;
                    sh = new SQLHelper(Configuration);
                            msg = await sh.ExecuteNonQuery(cmd2);
                            // #region end save logic


                            obj.RequestedId = obj.RequestedId + msg + ",";
                        }
                        catch (Exception ex)
                        {

                            clsBadRequest objbad = new clsBadRequest();
                            objbad.ErrorCode = "400";
                            objbad.ErrorMessage = "Error Occured.";
                            SQLHelper shlp = new SQLHelper(Configuration);
                            shlp.ErrorLog("", ex.Message, ex.StackTrace.ToString());
                            return BadRequest(objbad);
                        }
                        //}
                    //}

                    //}
                 

                // #region  Call Token SAP API to get  token
                HttpClient client = new HttpClient();
                string baseAddress = @"https://mil-ci-dev-c9w961z1.authentication.in30.hana.ondemand.com/oauth/token";
                string grant_type = "client_credentials";
                string client_id = "sb-1182742e-9443-4da8-82d1-e6d909e194d6!b1739|it-rt-mil-ci-dev-c9w961z1!b148";
                string client_secret = "860092ce-4630-476d-b9f1-84ab5f2e776c$PPOAlBHGfk4a_NH6z5p-PcBlEL7Xi_p9IRW9MrZBT6U=";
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
                string ba = "https://mil-ci-dev-c9w961z1.it-cpi021-rt.cfapps.in30.hana.ondemand.com/http/QA/sap/edw/transaction/creditnote";



                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(ba),
                    Content = new StringContent(
                    jsonclass,
                    Encoding.UTF8,
                    MediaTypeNames.Application.Json), // or "application/json" in older versions
                };
                var client1 = new HttpClient();
                var authheader = new AuthenticationHeaderValue("Bearer", tok.AccessToken);
                client1.DefaultRequestHeaders.Authorization = authheader;
                var response = await client1.SendAsync(request).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
             
                if(!responseBody.Contains("["))
                {
                    responseBody = responseBody.Replace("\"RetData\":{", "\"RetData\":[{").Replace("}}", "}]}");
                }
                RetDataWrapper result = JsonConvert.DeserializeObject<RetDataWrapper>(responseBody);
                //if(result.RetData.Contains("{RetData:[" =="1)
                //{

                //}
                // Access the list
                List<RetDataItem> retDataList = result.RetData;
                foreach (var item in retDataList)
                {
                    SqlCommand cmd = new SqlCommand();
                    SqlParameter[] parms = new SqlParameter[6];
                    parms[0] = new SqlParameter("@PayoutId", SqlDbType.VarChar);
                    parms[0].Value = obj.CustomerReference;
                    parms[1] = new SqlParameter("@CreditMemo", SqlDbType.VarChar);
                    parms[1].Value = item.Credit_Memo;  //res.RetData.Credit_Memo;
                    parms[2] = new SqlParameter("@CreditMemoInvoice", SqlDbType.VarChar);
                    parms[2].Value = item.Invoice;//res.RetData.Invoice;
                    parms[3] = new SqlParameter("@ErrorType", SqlDbType.VarChar);
                    parms[3].Value = item.Error_Type;// res.RetData.Error_Type;
                    parms[4] = new SqlParameter("@ErrorMessage", SqlDbType.VarChar);
                    parms[4].Value = item.Error_Message;// res.RetData.Error_Message;
                    parms[5] = new SqlParameter("@RequestedId", SqlDbType.VarChar);
                    parms[5].Value = obj.RequestedId.Split(',')[0];
                    //msg= obj.RequestedId.Split(',')[0];
                    cmd = new SqlCommand();
                    foreach (SqlParameter p in parms)
                    {
                        cmd.Parameters.Add(p);
                    }
                    sh = new SQLHelper(Configuration);
                    cmd.CommandText = "usp_CreatedCN";
                    cmd.CommandType = CommandType.StoredProcedure;
                    await sh.ExecuteCreateCNNonQuery(cmd);
                }

            }
            catch(Exception ex)
            {
                sh = new SQLHelper(Configuration);
                sh.ErrorLog("", ex.Message, ex.StackTrace);
            }
            return obj.RequestedId;
        }
    }


    public class RetDataItem
    {
        public string Payout_ID { get; set; }
        public string Distributor_Code_SAP { get; set; }
        public string Credit_Memo { get; set; }
        public string Invoice { get; set; }
        public string Error_Type { get; set; }
        public string Error_Message { get; set; }
        public string Header_Text { get; set; }
        public string Customer { get; set; }

    }

    public class RetDataWrapper
    {
        public List<RetDataItem> RetData { get; set; } 
    }
}
