using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json.Linq;
using System;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
namespace Aspnetcorewebapi
{
    public class SQLHelper
    {

        private readonly Ado_dbContext _context;

        public SQLHelper(Ado_dbContext context)
        {
            _context = context;
        }
        SqlParameter param = null;
        public IConfiguration? Configuration;
        /// </summary>
        public SqlConnection? conn;
        private Ado_dbContext context;

        public SQLHelper(IConfiguration configuration)
        {
            Configuration = configuration;
            string conString = Configuration.GetConnectionString("dbcs");
            conn = new SqlConnection(conString);
        }

        public SQLHelper(IConfiguration configuration, Ado_dbContext context) : this(configuration)
        {
            this.context = context;
        }

        public void OpenConnection()
        {
            conn.Open();

        }
        public void CloseConnection()
        {
            conn.Close();

        }

        public async Task<string> Cn_Craete(string payoutid)
        {
            string msg = string.Empty;
            DataTable dt = new DataTable();

            try
            {
                if (string.IsNullOrEmpty(msg))
                {
                    OpenConnection();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = "Cn_Creation_For_Payout";
                    cmd.CommandType = CommandType.StoredProcedure;
                    param = new SqlParameter();
                    param.Value = dt;
                    param = new SqlParameter();
                    param.ParameterName = "@payoutid";
                    param.SqlDbType = SqlDbType.VarChar;
                    param.Value = payoutid;
                    cmd.Parameters.Add(param);
                    int i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        msg = "CN Data Created.";
                    }
                }
            }
            catch (Exception ex)
            {
                msg = "Error occurred: " + ex.Message;
            }
            CloseConnection();

            return msg;  // Return the message (empty if no error)
        }

        public async Task<string> DataFillDataTable(string username, string filePath)
        {
            string msg = string.Empty;
            DataTable dt = new DataTable();

            try
            {
                string conString = Configuration.GetConnectionString("Exceldbcs");
                conString = string.Format(conString, filePath);

                // Establish connection to Excel file
                OleDbConnection connExcel = new OleDbConnection(conString);
                connExcel.Open();

                OleDbCommand cmdExcel = new OleDbCommand();
                OleDbDataAdapter odaExcel = new OleDbDataAdapter();

                cmdExcel.Connection = connExcel;

                // Get the name of the first sheet
                DataTable dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                connExcel.Close();
                // Read data from the first sheet
                cmdExcel.CommandText = "SELECT * FROM [" + sheetName + "]";
                odaExcel.SelectCommand = cmdExcel;

                // Fill data into DataTable
                odaExcel.Fill(dt);
                if (dt.Rows.Count > 5000)
                {
                    throw new InvalidOperationException("Excel file exceeds the maximum allowed length of 5000 rows.");
                }

                if (string.IsNullOrEmpty(msg))
                {
                    OpenConnection();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = "usp_InsertSchemeMaster_Point_Booster";
                    cmd.CommandType = CommandType.StoredProcedure;
                    param = new SqlParameter();
                    param.ParameterName = "@typeSchemeMaster";
                    param.SqlDbType = SqlDbType.Structured;
                    param.Value = dt;
                    param.TypeName = "dbo.typ_SchemeMaster";
                    cmd.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@userName";
                    param.SqlDbType = SqlDbType.VarChar;
                    param.Value = username;
                    cmd.Parameters.Add(param);
                    int i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        msg = "Data uploaded.";
                    }
                }
            }
            catch (Exception ex)
            {
                msg = "Error occurred: " + ex.Message;
            }
            CloseConnection();

            return msg;  // Return the message (empty if no error)
        }

        public async Task<string> QuatationData(string filePath)
        {
            string msg = string.Empty;
            DataTable dt = new DataTable();

            try
            {
                string conString = Configuration.GetConnectionString("Exceldbcs");
                conString = string.Format(conString, filePath);

                // Establish connection to Excel file
                OleDbConnection connExcel = new OleDbConnection(conString);
                connExcel.Open();

                OleDbCommand cmdExcel = new OleDbCommand();
                OleDbDataAdapter odaExcel = new OleDbDataAdapter();

                cmdExcel.Connection = connExcel;

                // Get the name of the first sheet
                DataTable dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                connExcel.Close();
                // Read data from the first sheet
                cmdExcel.CommandText = "SELECT * FROM [" + sheetName + "]";
                odaExcel.SelectCommand = cmdExcel;

                // Fill data into DataTable
                odaExcel.Fill(dt);

                if (string.IsNullOrEmpty(msg))
                {
                    OpenConnection();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = "usp_InsertQuatationData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    param = new SqlParameter();
                    param.Value = dt;
                    int i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        msg = "Data uploaded.";
                    }
                }
            }
            catch (Exception ex)
            {
                msg = "Error occurred: " + ex.Message;
            }
            CloseConnection();

            return msg;  // Return the message (empty if no error)
        }

        public void ExcelUpload(DataTable dt, string ParameterName, string TypeName)
        {
            try
            {
                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_InsertInPOints";
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter param = new SqlParameter();
                param.ParameterName = ParameterName; //with @
                param.SqlDbType = SqlDbType.Structured;
                param.Value = dt;
                param.TypeName = TypeName;//with dbo
                cmd.Parameters.Add(param);
                cmd.ExecuteNonQuery();
                CloseConnection();
            }
            catch (Exception ex)
            {
                ErrorLog("", ex.Message, ex.StackTrace.ToString());
                throw;
            }
            finally
            {
                CloseConnection();
            }
        }
        public async Task<string> FillDataTable(string username, string filePath)
        {
            string msg = string.Empty;
            DataTable dt = new DataTable();
            try
            {
                string conString = Configuration.GetConnectionString("Exceldbcs");
                conString = string.Format(conString, filePath);
                OleDbConnection connExcel = new OleDbConnection(conString);
                connExcel.Open();
                OleDbCommand cmdExcel = new OleDbCommand();
                OleDbDataAdapter odaExcel = new OleDbDataAdapter();
                cmdExcel.Connection = connExcel;
                //Get the name of First Sheet.
                DataTable dtExcelSchema;
                dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                connExcel.Close();
                //Read Data from First Sheet.
                cmdExcel.CommandText = "SELECT * From [" + sheetName + "]";
                odaExcel.SelectCommand = cmdExcel;
                // AddColumn(dt);
                odaExcel.Fill(dt);
                // Check if the DataTable exceeds 5000 rows.
                if (dt.Rows.Count > 5000)
                {
                    throw new InvalidOperationException("Excel file exceeds the maximum allowed length of 5000 rows.");
                }
                //var list = new List<Dictionary<string, object>>();
                //foreach (DataRow row in dt.Rows)
                //{
                //    var dict = new Dictionary<string, object>();

                //    foreach (DataColumn column in dt.Columns)
                //    {
                //        dict[column.ColumnName] = row[column];
                //    }

                //    list.Add(dict);
                //}
                //foreach (var dictionary in list)
                //{
                //    if (dictionary.ContainsKey("SchemeSequence"))
                //    {

                //        var value = dictionary["SchemeSequence"];

                //        if (value == null || value.ToString() == "")
                //        {
                //            msg = "SchemeSequence Value is empty";
                //        }
                //    }
                //    if (dictionary.ContainsKey("SchemeName"))
                //    {
                //        var value1 = dictionary["SchemeName"];
                //        if (value1 == null || value1.ToString() == "")
                //        {
                //            msg = "SchemeName Value is empty";
                //        }

                //    }

                //    if (dictionary.ContainsKey("ValidFromDate"))
                //    {
                //        var value1 = dictionary["ValidFromDate"];
                //        if (value1 == null || value1.ToString() == "")
                //        {
                //            msg = "ValidFromDate Value is empty";
                //        }

                //    }

                //    if (dictionary.ContainsKey("ValidToDate"))
                //    {
                //        var value1 = dictionary["ValidToDate"];
                //        if (value1 == null || value1.ToString() == "")
                //        {
                //            msg = "ValidToDate Value is empty";
                //        }

                //    }

                //    if (dictionary.ContainsKey("Type"))
                //    {
                //        var value1 = dictionary["Type"];
                //        if (value1 == null || value1.ToString() == "")
                //        {
                //            msg = "Type Value is empty";
                //        }

                //    }

                //    if (dictionary.ContainsKey("Unit"))
                //    {
                //        var value1 = dictionary["Unit"];
                //        if (value1 == null || value1.ToString() == "")
                //        {
                //            msg = "Unit Value is empty";
                //        }

                //    }

                //    if (dictionary.ContainsKey("Points"))
                //    {
                //        var value1 = dictionary["Points"];
                //        if (value1 == null || value1.ToString() == "")
                //        {
                //            msg = "Points Value is empty";
                //        }

                //    }

                //    if (dictionary.ContainsKey("BAType"))
                //    {
                //        var value1 = dictionary["BAType"];
                //        if (value1 == null || value1.ToString() == "")
                //        {
                //            msg = "BAType Value is empty";
                //        }

                //    }

                //    if (dictionary.ContainsKey("LockedOn"))
                //    {
                //        var value1 = dictionary["LockedOn"];
                //        if (value1 == null || value1.ToString() == "")
                //        {
                //            msg = "LockedOn Value is empty";
                //        }

                //    }

                //    if (dictionary.ContainsKey("DealerType"))
                //    {
                //        var value1 = dictionary["DealerType"];
                //        if (value1 == null || value1.ToString() == "")
                //        {
                //            msg = "DealerType Value is empty";
                //        }

                //    }
                //}
                //Insert Excel Data in Sql Table using SP
                //Add column in dt

                if (string.IsNullOrEmpty(msg))
                {
                    OpenConnection();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = "usp_InsertSchemeMaster";
                    cmd.CommandType = CommandType.StoredProcedure;
                    param = new SqlParameter();
                    param.ParameterName = "@typeSchemeMaster";
                    param.SqlDbType = SqlDbType.Structured;
                    param.Value = dt;
                    param.TypeName = "dbo.typ_SchemeMaster";
                    cmd.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@userName";
                    param.SqlDbType = SqlDbType.VarChar;
                    param.Value = username;
                    cmd.Parameters.Add(param);
                    int i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        msg = "Data uploaded successfully.";
                    }
                    CloseConnection();

                }
            }
            catch (Exception ex)
            {
                //ErrorLog(username, ex.Message, ex.Message.ToString());
                throw ex;
            }
            finally
            {
                CloseConnection();
            }
            return msg;
        }
        public void AddColumn(DataTable dt)
        {
            dt.Columns.Add("SchemeName");
            dt.Columns.Add("StartDate");
            dt.Columns.Add("EndDate");
            dt.Columns.Add("Type");
            dt.Columns.Add("Region");
            dt.Columns.Add("Branch");
            dt.Columns.Add("Customer");
            dt.Columns.Add("Category");
            dt.Columns.Add("SubCategory");
            dt.Columns.Add("Finish");
            dt.Columns.Add("MaterialCode");
            dt.Columns.Add("Unit");
            dt.Columns.Add("Slab1Value1");
            dt.Columns.Add("Slab1Value2");
            dt.Columns.Add("Slab2Value1");
            dt.Columns.Add("Slab2Value2");
            dt.Columns.Add("Slab3Value1");
            dt.Columns.Add("Slab3Value2");
            dt.Columns.Add("Slab4Value1");
            dt.Columns.Add("Slab4Value2");
            dt.Columns.Add("Slab5Value1");
            dt.Columns.Add("Slab5Value2");
            dt.Columns.Add("Slab6Value1");
            dt.Columns.Add("Slab6Value2");
            dt.Columns.Add("Slab7Value1");
            dt.Columns.Add("Slab7Value2");
            dt.Columns.Add("Slab8Value1");
            dt.Columns.Add("Slab8Value2");
            dt.Columns.Add("Slab9Value1");
            dt.Columns.Add("Slab9Value2");
            dt.Columns.Add("Slab10Value1");
            dt.Columns.Add("Slab10alue2");
            dt.Columns.Add("Slab11Value1");
            dt.Columns.Add("Slab11alue2");
            dt.Columns.Add("Slab12Value1");
            dt.Columns.Add("Slab12alue2");
            dt.Columns.Add("Slab13Value1");
            dt.Columns.Add("Slab13alue2");
            dt.Columns.Add("Slab14Value1");
            dt.Columns.Add("Slab14alue2");
            dt.Columns.Add("Slab15Value1");
            dt.Columns.Add("Slab15alue2");
        }

        public void ErrorLog(string user, string ErrorMessage, string StackException)
        {
            OpenConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "usp_InsertErrorLog";
            cmd.CommandType = CommandType.StoredProcedure;
            param = new SqlParameter();
            param.ParameterName = "@user";
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = user;
            cmd.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@ErrorMessage";
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = ErrorMessage;
            cmd.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@StackException";
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = StackException;
            cmd.Parameters.Add(param);

            cmd.ExecuteNonQuery();
            CloseConnection();
        }

        public async Task<List<ZoneMaster>> FillList()
        {
            List<ZoneMaster> list = new List<ZoneMaster>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetZone";
                cmd.CommandType = CommandType.StoredProcedure;
                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ZoneMaster obj = new ZoneMaster();
                        obj.Zone = reader.GetInt32(reader.GetOrdinal("Zone"));
                        obj.ZoneName = reader.GetString(reader.GetOrdinal("ZoneName"));
                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }
        public async Task<List<Branchmaster>> FillBranchList()
        {
            List<Branchmaster> list = new List<Branchmaster>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetBranch";
                cmd.CommandType = CommandType.StoredProcedure;
                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Branchmaster obj = new Branchmaster();
                        //obj.BranchCode = reader.GetString(reader.GetOrdinal("BranchCode"));
                        //obj.BranchName = reader.GetString(reader.GetOrdinal("BranchName"));
                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }
        public async Task<List<Finishmaster>> FillFinishList()
        {
            List<Finishmaster> list = new List<Finishmaster>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetFinish";
                cmd.CommandType = CommandType.StoredProcedure;
                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Finishmaster obj = new Finishmaster();
                        //obj.Finish = reader.GetInt32(reader.GetOrdinal("FinishCode"));
                        //obj.FinishName = reader.GetString(reader.GetOrdinal("FinishName"));
                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }
        public async Task<List<MaterialMaster>> FillMaterialList()
        {
            List<MaterialMaster> list = new List<MaterialMaster>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetMaterial";
                cmd.CommandType = CommandType.StoredProcedure;
                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        MaterialMaster obj = new MaterialMaster();
                        obj.MaterialCode = reader.GetInt32(reader.GetOrdinal("MaterialCode"));
                        obj.MaterialName = reader.GetString(reader.GetOrdinal("MaterialName"));
                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }

        //   public async Task<List<Users>> FillUserList(string userName, string Password)
        public async Task<List<Users>> FillUserList(string userName, string Password, string userPaword)
        {
            List<Users> list = new List<Users>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetUserDetails";
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@UserName", SqlDbType.VarChar);
                param[0].Value = userName;
                param[1] = new SqlParameter("@Password", SqlDbType.VarChar);
                param[1].Value = userPaword;
                cmd.Parameters.AddRange(param);
                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Users obj = new Users();
                        obj.UserId = reader.GetString(reader.GetOrdinal("UserId"));
                        obj.UserName = reader.GetString(reader.GetOrdinal("UserName"));
                        if (!reader.IsDBNull("Role"))
                        {
                            obj.RoleName = reader.GetString(reader.GetOrdinal("Role"));
                        }
                        if (!reader.IsDBNull("EmailId"))
                        {
                            obj.Email = reader.GetString(reader.GetOrdinal("EmailId"));
                        }
                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }

        public async Task<List<SalesInvoice>> FillSalesInvoiseList()
        //public async Task<List<InvoiceDetails>> FillSalesInvoiseList()
        {
            List<SalesInvoice> list = new List<SalesInvoice>();
            // List<InvoiceDetails> list = new List<InvoiceDetails>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetSalesInvoiceDetails";
                cmd.CommandType = CommandType.StoredProcedure;

                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {

                        //InvoiceDetails obj = new InvoiceDetails();
                        //obj.Value= reader.GetString(reader.GetOrdinal("value"));
                        //list.Add(obj);

                        SalesInvoice obj = new SalesInvoice();

                        obj.SecSaleInvID = reader.GetInt32(reader.GetOrdinal("SecSaleInvID"));
                        // obj.IndexKey = reader.GetString(reader.GetOrdinal("IndexKey"));
                        if (!reader.IsDBNull("Sale_Qty"))
                        {
                            obj.Sale_Qty = reader.GetDouble(reader.GetOrdinal("Sale_Qty"));
                        }
                        if (!reader.IsDBNull("FOC_Qty"))
                        {
                            obj.FOC_Qty = reader.GetDouble(reader.GetOrdinal("FOC_Qty"));
                        }
                        if (!reader.IsDBNull("Basic_Rate"))
                        {
                            obj.Basic_Rate = reader.GetDouble(reader.GetOrdinal("Basic_Rate"));
                        }
                        if (!reader.IsDBNull("Amount"))
                        {
                            obj.Amount = reader.GetDouble(reader.GetOrdinal("Amount"));
                        }
                        if (!reader.IsDBNull("Discount_Amount"))
                        {
                            obj.Discount_Amount = reader.GetDouble(reader.GetOrdinal("Discount_Amount"));
                        }
                        if (!reader.IsDBNull("Amount_After_Discount"))
                        {
                            obj.Amount_After_Discount = reader.GetDouble(reader.GetOrdinal("Amount_After_Discount"));
                        }
                        if (!reader.IsDBNull("Distributor_code"))
                        {
                            obj.Distributor_code = reader.GetString(reader.GetOrdinal("Distributor_code"));
                        }
                        if (!reader.IsDBNull("Distributor_name"))
                        {
                            obj.Distributor_name = reader.GetString(reader.GetOrdinal("Distributor_name"));
                        }
                        if (!reader.IsDBNull("Distributor_Code_SAP"))
                        {
                            obj.Distributor_Code_SAP = reader.GetString(reader.GetOrdinal("Distributor_Code_SAP"));
                        }
                        if (!reader.IsDBNull("Distributor_gst"))
                        {
                            obj.Distributor_gst = reader.GetString(reader.GetOrdinal("Distributor_gst"));
                        }
                        if (!reader.IsDBNull("Transaction_Type"))
                        {
                            obj.Transaction_Type = reader.GetString(reader.GetOrdinal("Transaction_Type"));
                        }
                        if (!reader.IsDBNull("BA_Code"))
                        {
                            obj.BA_Code = reader.GetString(reader.GetOrdinal("BA_Code"));
                        }
                        if (!reader.IsDBNull("BA_Name"))
                        {
                            obj.BA_Name = reader.GetString(reader.GetOrdinal("BA_Name"));
                        }
                        if (!reader.IsDBNull("BA_GSTIN"))
                        {
                            obj.BA_GSTIN = reader.GetString(reader.GetOrdinal("BA_GSTIN"));
                        }
                        if (!reader.IsDBNull("RegionName"))
                        {
                            obj.Region = reader.GetString(reader.GetOrdinal("RegionName"));
                        }
                        if (!reader.IsDBNull("Category"))
                        {
                            obj.Category = reader.GetString(reader.GetOrdinal("Category"));
                        }
                        if (!reader.IsDBNull("SubCategory"))
                        {
                            obj.SubCategory = reader.GetString(reader.GetOrdinal("SubCategory"));
                        }
                        if (!reader.IsDBNull("Branch_Code"))
                        {
                            obj.Branch_Code = reader.GetString(reader.GetOrdinal("Branch_Code"));
                        }
                        //if (!reader.IsDBNull("Branch_Office_Name"))
                        //{
                        //    obj.Branch_Office_Name = reader.GetString(reader.GetOrdinal("Branch_Office_Name"));
                        //}
                        //if (!reader.IsDBNull("Invoice_Created_Date"))
                        //{
                        //    obj.Invoice_Created_Date = reader.GetString(reader.GetOrdinal("Invoice_Created_Date"));
                        //}
                        if (!reader.IsDBNull("Voucher_Date"))
                        {
                            obj.Voucher_Date = reader.GetString(reader.GetOrdinal("Voucher_Date"));
                        }
                        //if (!reader.IsDBNull("Created_Date"))
                        //{
                        //    obj.Created_Date = reader.GetString(reader.GetOrdinal("Created_Date"));
                        //}
                        if (!reader.IsDBNull("Finish"))
                        {
                            obj.Finish = reader.GetString(reader.GetOrdinal("Finish"));
                        }
                        if (!reader.IsDBNull("MaterialCode"))
                        {
                            obj.Item_Code = reader.GetString(reader.GetOrdinal("MaterialCode"));
                        }
                        //if (!reader.IsDBNull("Item_Code_SAP"))
                        //{
                        //    obj.Item_Code_SAP = reader.GetString(reader.GetOrdinal("Item_Code_SAP"));
                        //}
                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }

        public async Task<List<CustomerDetails>> FillCustomerList()
        {
            List<CustomerDetails> list = new List<CustomerDetails>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetCustomerData";
                cmd.CommandType = CommandType.StoredProcedure;

                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CustomerDetails obj = new CustomerDetails();
                        obj.Customer = reader.GetString(reader.GetOrdinal("Customer"));
                        //obj.SalesOrg = reader.GetString(reader.GetOrdinal("SalesOrg"));
                        //obj.SalesOrgDesc = reader.GetString(reader.GetOrdinal("SalesOrgDesc"));
                        //obj.DistributionChannel = reader.GetString(reader.GetOrdinal("DistributionChannel"));
                        //obj.DistributionChannelName = reader.GetString(reader.GetOrdinal("DistributionChannelName"));
                        //obj.Division = reader.GetString(reader.GetOrdinal("Division"));
                        //obj.DivisionDesc = reader.GetString(reader.GetOrdinal("DivisionDesc"));
                        //obj.SalesOffice = reader.GetString(reader.GetOrdinal("SalesOffice"));
                        //obj.SalesOfficeDesc = reader.GetString(reader.GetOrdinal("SalesOfficeDesc"));
                        //obj.SalesGroup = reader.GetString(reader.GetOrdinal("SalesGroup"));
                        //obj.SalesGroupDesc = reader.GetString(reader.GetOrdinal("SalesGroupDesc"));
                        obj.Name1 = reader.GetString(reader.GetOrdinal("Name1"));
                        //obj.Name2 = reader.GetString(reader.GetOrdinal("Name2"));
                        //obj.Street = reader.GetString(reader.GetOrdinal("Street"));
                        //obj.HouseNo = reader.GetString(reader.GetOrdinal("HouseNo"));
                        // obj.PostalCode = reader.GetString(reader.GetOrdinal("PostalCode"));
                        obj.City = reader.GetString(reader.GetOrdinal("City"));
                        obj.Region = reader.GetString(reader.GetOrdinal("Region"));
                        //  obj.CustomerRegionName = reader.GetString(reader.GetOrdinal("CustomerRegionName"));
                        // obj.Country = reader.GetString(reader.GetOrdinal("Country"));
                        obj.CountryName = reader.GetString(reader.GetOrdinal("CountryName"));
                        //obj.SearchTerm = reader.GetString(reader.GetOrdinal("SearchTerm"));
                        //obj.SearchTerm2 = reader.GetString(reader.GetOrdinal("SearchTerm2"));
                        //obj.Telephone1 = reader.GetString(reader.GetOrdinal("Telephone1"));
                        //obj.CentralOrderBlock = reader.GetString(reader.GetOrdinal("CentralOrderBlock"));
                        //obj.CentralOrderBlockDesc = reader.GetString(reader.GetOrdinal("CentralOrderBlockDesc"));
                        //obj.OrderBlockSalesArea = reader.GetString(reader.GetOrdinal("OrderBlockSalesArea"));
                        //obj.OrderBlockSalesAreaDesc = reader.GetString(reader.GetOrdinal("OrderBlockSalesAreaDesc"));
                        //obj.CentralDeliveryBlock = reader.GetString(reader.GetOrdinal("CentralDeliveryBlock"));
                        //obj.CentralDeliveryBlockDesc = reader.GetString(reader.GetOrdinal("CentralDeliveryBlockDesc"));
                        //obj.DeliveryBlockSalesArea = reader.GetString(reader.GetOrdinal("DeliveryBlockSalesArea"));
                        //obj.DeliveryBlockSalesAreaDes = reader.GetString(reader.GetOrdinal("DeliveryBlockSalesAreaDesc"));
                        //obj.CentralBillingBlock = reader.GetString(reader.GetOrdinal("CentralBillingBlock"));
                        //obj.CentralBillingBlockDesc = reader.GetString(reader.GetOrdinal("CentralBillingBlockDesc"));
                        //obj.BillingBlockSalesArea = reader.GetString(reader.GetOrdinal("BillingBlockSalesArea"));
                        //obj.BillingBlockSalesAreaDesc = reader.GetString(reader.GetOrdinal("BillingBlockSalesAreaDesc"));
                        //obj.CentralDeletionFlag = reader.GetString(reader.GetOrdinal("CentralDeletionFlag"));
                        //obj.CentralDeletionFlagDesc = reader.GetString(reader.GetOrdinal("CentralDeletionFlagDesc"));
                        //obj.Del_IndicatorSalesArea = reader.GetString(reader.GetOrdinal("Del_IndicatorSalesArea"));
                        //obj.DeletionIndicatorSADesc = reader.GetString(reader.GetOrdinal("DeletionIndicatorSADesc"));
                        //obj.CentralDel_Block = reader.GetString(reader.GetOrdinal("CentralDel_Block"));
                        //obj.CentralDelBlockDesc = reader.GetString(reader.GetOrdinal("CentralDelBlockDesc"));
                        //obj.SalesDistrict = reader.GetString(reader.GetOrdinal("SalesDistrict"));
                        //obj.SalesDistrictDesc = reader.GetString(reader.GetOrdinal("SalesDistrictDesc"));
                        //obj.CustomerPriceGroup = reader.GetString(reader.GetOrdinal("CustomerPriceGroup"));
                        //obj.CustomerPriceGroupDesc = reader.GetString(reader.GetOrdinal("CustomerPriceGroupDesc"));
                        //obj.ShippingConditions = reader.GetString(reader.GetOrdinal("ShippingConditions"));
                        //obj.ShippingConditionsDesc = reader.GetString(reader.GetOrdinal("ShippingConditionsDesc"));
                        //obj.Incoterms = reader.GetString(reader.GetOrdinal("Incoterms"));
                        //obj.Incoterms2 = reader.GetString(reader.GetOrdinal("Incoterms2"));
                        //obj.TermsPayment = reader.GetString(reader.GetOrdinal("TermsPayment"));
                        //obj.TermsPaymentDesc = reader.GetString(reader.GetOrdinal("TermsPaymentDesc"));
                        //obj.CustomerClassific = reader.GetString(reader.GetOrdinal("CustomerClassific"));
                        //obj.CustomerClassificationDesc = reader.GetString(reader.GetOrdinal("CustomerClassificationDesc"));
                        obj.EMail = reader.GetString(reader.GetOrdinal("EMail"));
                        //obj.IncotermsLoc1 = reader.GetString(reader.GetOrdinal("IncotermsLoc1"));
                        //obj.AccountGroup = reader.GetString(reader.GetOrdinal("AccountGroup"));
                        //obj.AccountGroupName = reader.GetString(reader.GetOrdinal("AccountGroupName"));
                        //obj.BusinessLine = reader.GetString(reader.GetOrdinal("BusinessLine"));
                        //obj.BusinessLineDesc = reader.GetString(reader.GetOrdinal("BusinessLineDesc"));
                        //obj.ParentCode = reader.GetString(reader.GetOrdinal("ParentCode"));
                        obj.GSTIN = reader.GetString(reader.GetOrdinal("GSTIN"));
                        obj.PAN = reader.GetString(reader.GetOrdinal("PAN"));
                        //obj.OwnerName = reader.GetString(reader.GetOrdinal("OwnerName"));
                        //obj.OwnerEmail = reader.GetString(reader.GetOrdinal("OwnerEmail"));
                        //obj.OwnerMobile = reader.GetString(reader.GetOrdinal("OwnerMobile"));
                        //obj.SalesRepInternal = reader.GetString(reader.GetOrdinal("SalesRepInternal"));
                        //obj.SalesRepInternalName = reader.GetString(reader.GetOrdinal("SalesRepInternalName"));
                        //obj.SalesRepExternal = reader.GetString(reader.GetOrdinal("SalesRepExternal"));
                        //obj.SalesRepExternalName = reader.GetString(reader.GetOrdinal("SalesRepExternalName"));
                        //obj.DefaultBillingAddress = reader.GetString(reader.GetOrdinal("DefaultBillingAddress"));
                        //obj.BillToPartyCode = reader.GetString(reader.GetOrdinal("BillToPartyCode"));
                        //obj.BillingCity = reader.GetString(reader.GetOrdinal("BillingCity"));
                        //obj.BillingRegion = reader.GetString(reader.GetOrdinal("BillingRegion"));
                        //obj.BillingRegionName = reader.GetString(reader.GetOrdinal("BillingRegionName"));
                        //obj.BillingCountry = reader.GetString(reader.GetOrdinal("BillingCountry"));
                        //obj.BillingCountryName = reader.GetString(reader.GetOrdinal("BillingCountryName"));
                        //obj.DefaultShipToAddress = reader.GetString(reader.GetOrdinal("DefaultShipToAddress"));
                        //obj.ShipToPartyCode = reader.GetString(reader.GetOrdinal("ShipToPartyCode"));
                        //obj.ShipToCity = reader.GetString(reader.GetOrdinal("ShipToCity"));
                        //obj.ShipToRegion = reader.GetString(reader.GetOrdinal("ShipToRegion"));
                        //obj.ShipToRegionName = reader.GetString(reader.GetOrdinal("ShipToRegionName"));
                        //obj.ShipToCountry = reader.GetString(reader.GetOrdinal("ShipToCountry"));
                        //obj.ShipToCountryName = reader.GetString(reader.GetOrdinal("ShipToCountryName"));
                        //obj.ActivationDate = reader.GetDateTime(reader.GetOrdinal("ActivationDate"));
                        //if (!reader.IsDBNull("DeactivationDate"))
                        //{
                        //    obj.DeactivationDate = reader.GetDateTime(reader.GetOrdinal("DeactivationDate"));
                        //}
                        //  if (!reader.IsDBNull("CreationDate"))
                        // {
                        obj.CreationDate = reader.GetString(reader.GetOrdinal("CreationDate"));
                        // }
                        //if (!reader.IsDBNull("ModificationDate"))
                        //{
                        //    obj.ModificationDate = reader.GetDateTime(reader.GetOrdinal("ModificationDate"));
                        //}
                        //if (!reader.IsDBNull("AuditDate"))
                        //{
                        //    obj.AuditDate = reader.GetDateTime(reader.GetOrdinal("AuditDate"));
                        //}
                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }

        public async Task<List<Material>> GetMaterialList()
        {
            List<Material> list = new List<Material>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetMaterialData";
                cmd.CommandType = CommandType.StoredProcedure;

                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Material obj = new Material();
                        if (!reader.IsDBNull("MaterialTypeDesc"))
                        {
                            obj.MaterialTypeDesc = reader.GetString(reader.GetOrdinal("MaterialTypeDesc"));
                        }
                        if (!reader.IsDBNull("MaterialDescription"))
                        {

                            obj.MaterialDescription = reader.GetString(reader.GetOrdinal("MaterialDescription"));
                        }

                        if (!reader.IsDBNull("MaterialCharacterstics01Desc"))
                        {

                            obj.MaterialCharacterstics01Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics01Desc"));
                        }
                        if (!reader.IsDBNull("MaterialCharacterstics02Desc"))
                        {

                            obj.MaterialCharacterstics02Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics02Desc"));
                        }
                        if (!reader.IsDBNull("MaterialCharacterstics03Desc"))
                        {

                            obj.MaterialCharacterstics03Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics03Desc"));
                        }
                        if (!reader.IsDBNull("MaterialCharacterstics04Desc"))
                        {

                            obj.MaterialCharacterstics04Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics04Desc"));
                        }
                        if (!reader.IsDBNull("MaterialCharacterstics05Desc"))
                        {

                            obj.MaterialCharacterstics05Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics05Desc"));
                        }
                        if (!reader.IsDBNull("MaterialCharacterstics06Desc"))
                        {

                            obj.MaterialCharacterstics06Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics06Desc"));
                        }
                        //if (!reader.IsDBNull("MaterialCharacterstics07Desc"))
                        //{

                        //    obj.MaterialCharacterstics07Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics07Desc"));
                        //}
                        //if (!reader.IsDBNull("MaterialCharacterstics08Desc"))
                        //{

                        //    obj.MaterialCharacterstics08Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics08Desc"));
                        //}
                        //if (!reader.IsDBNull("MaterialCharacterstics09Desc"))
                        //{

                        //    obj.MaterialCharacterstics09Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics09Desc"));
                        //}
                        //if (!reader.IsDBNull("MaterialCharacterstics10Desc"))
                        //{

                        //    obj.MaterialCharacterstics10Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics10Desc"));
                        //}
                        //if (!reader.IsDBNull("MaterialCharacterstics11Desc"))
                        //{

                        //    obj.MaterialCharacterstics11Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics11Desc"));
                        //}
                        //if (!reader.IsDBNull("MaterialCharacterstics12Desc"))
                        //{

                        //    obj.MaterialCharacterstics12Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics12Desc"));
                        //}
                        //if (!reader.IsDBNull("MaterialCharacterstics13Desc"))
                        //{

                        //    obj.MaterialCharacterstics13Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics13Desc"));
                        //}
                        //if (!reader.IsDBNull("MaterialCharacterstics14Desc"))
                        //{

                        //    obj.MaterialCharacterstics14Desc = reader.GetString(reader.GetOrdinal("MaterialCharacterstics14Desc"));
                        //}
                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }

        public async Task<List<SalesPayout>> GetSalesAmountPayout(string SchSummaryId, int pageNumber)
        {
            List<SalesPayout> list = new List<SalesPayout>();
            try
            {
                //SqlParameter param = null;
                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                param = new SqlParameter();
                param.ParameterName = "@SchSummaryId";
                param.SqlDbType = SqlDbType.VarChar;
                param.Value = SchSummaryId;
                cmd.Parameters.Add(param);
                param = new SqlParameter();
                param.ParameterName = "@PageNumber";
                param.SqlDbType = SqlDbType.VarChar;
                param.Value = pageNumber;
                cmd.Parameters.Add(param);
                cmd.Connection = conn;
                cmd.CommandText = "GetCalculatePayoutData";
                cmd.CommandType = CommandType.StoredProcedure;

                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SalesPayout obj = new SalesPayout();

                        
                        if (!reader.IsDBNull("Finish"))
                        {
                            obj.Finish = reader.GetString(reader.GetOrdinal("Finish"));
                        }
                        if (!reader.IsDBNull("Sale_Qty_Discounted"))
                        {
                            obj.Sale_Qty_Discounted = reader.GetString(reader.GetOrdinal("Sale_Qty_Discounted"));
                        }
                        if (!reader.IsDBNull("Amount_For_Payout_Qty_Wise"))
                        {
                            obj.Amount_For_Payout_Qty_Wise = reader.GetString(reader.GetOrdinal("Amount_For_Payout_Qty_Wise"));
                        }

                        if (!reader.IsDBNull("Sale_Qty_Discounted"))
                        {
                            obj.Sale_Qty_Discounted = reader.GetString(reader.GetOrdinal("Sale_Qty_Discounted"));
                        }

                        if (!reader.IsDBNull("MaterialCode"))
                        {
                            obj.Material = reader.GetString(reader.GetOrdinal("MaterialCode"));
                        }

                        if (!reader.IsDBNull("Region"))
                        {
                            obj.Region = reader.GetString(reader.GetOrdinal("Region"));
                        }
                        if (!reader.IsDBNull("PayOutCalculationId"))
                        {
                            obj.PayOutCalculationId = reader.GetString(reader.GetOrdinal("PayOutCalculationId"));
                        }
                        if (!reader.IsDBNull("Branch_Code"))
                        {
                            obj.Branch_Code = reader.GetString(reader.GetOrdinal("Branch_Code"));
                        }
                        //if (!reader.IsDBNull("Transaction_Type"))
                        //{
                        //    obj.TransactionType = reader.GetString(reader.GetOrdinal("Transaction_Type"));
                        //}

                        //obj.SecSaleInvID = reader.GetInt32(reader.GetOrdinal("SecSaleInvID"));

                        obj.SchemeName = reader.GetString(reader.GetOrdinal("SchemeName"));
                        obj.SchemeId = reader.GetString(reader.GetOrdinal("SchemeId"));
                        obj.Point = reader.GetDecimal(reader.GetOrdinal("Point"));
                        obj.Unit = reader.GetString(reader.GetOrdinal("Unit"));
                        obj.Type = reader.GetString(reader.GetOrdinal("Type"));
                        if (!reader.IsDBNull("Category"))
                            obj.Category = reader.GetString(reader.GetOrdinal("Category"));
                        if (!reader.IsDBNull("SubCategory"))
                            obj.SubCategory = reader.GetString(reader.GetOrdinal("SubCategory"));
                      //  obj.Distributor_code = reader.GetString(reader.GetOrdinal("Distributor_code")); 
                        obj.Distributor_name = reader.GetString(reader.GetOrdinal("Distributor_name"));;
                        //obj.Distributor_name= obj.Distributor_name.Split(',').Distinct();
                        var DistributorName = obj.Distributor_name.Split(',')
                                  .Distinct();
                        string commaDistributorName = String.Join(", ", DistributorName).Replace(", T...","");
                        obj.Distributor_name = "";
                        obj.Distributor_name = commaDistributorName;
                        obj.Qty= reader.GetString(reader.GetOrdinal("Qty"));
                        obj.Net_Amounts = reader.GetString(reader.GetOrdinal("Net_Amounts"));
                        obj.ItemBrndGrp = reader.GetString(reader.GetOrdinal("ItemBrandGrp"));


                      
                        obj.Distributor_Code_SAP = reader.GetString(reader.GetOrdinal("Distributor_Code_SAP"));
                        var DistributorCodeSAP = obj.Distributor_Code_SAP.Split(',') .Distinct();
                        string commaDistributorCodeSAP = String.Join(", ", DistributorCodeSAP).Replace(", T...", "");
                        obj.Distributor_Code_SAP = "";
                        obj.Distributor_Code_SAP = commaDistributorCodeSAP;


                        // arrCustomer.Distinct()
                       // obj.Distributor_gst = reader.GetString(reader.GetOrdinal("Distributor_gst"));
                        
                       // obj.BA_Code = reader.GetString(reader.GetOrdinal("BA_Code"));
                        //obj.BA_Name = reader.GetString(reader.GetOrdinal("BA_Name"));
                       
                       // obj.BA_GSTIN = reader.GetString(reader.GetOrdinal("BA_GSTIN"));
                        // obj.Invoice_Created_Date = reader.GetString(reader.GetOrdinal("Invoice_Created_Date"));
                        // obj.Created_Date = reader.GetString(reader.GetOrdinal("Created_Date"));
                      //  obj.BA_Code = reader.GetString(reader.GetOrdinal("BA_Code"));



                        obj.BA_Name = reader.GetString(reader.GetOrdinal("BA_Name"));
                        var vBA_Name = obj.BA_Name.Split(',').Distinct();
                        string commaBA_Name = String.Join(", ", vBA_Name).Replace(", T...", "");
                        obj.BA_Name = "";
                        obj.BA_Name = commaBA_Name;




                        obj.BA_GSTIN = reader.GetString(reader.GetOrdinal("BA_GSTIN"));
                        var vBA_GSTIN = obj.BA_GSTIN.Split(',').Distinct();
                        string commaBA_GSTIN = String.Join(", ", vBA_GSTIN).Replace(", T...", "");
                        obj.BA_GSTIN = "";
                        obj.BA_GSTIN = commaBA_GSTIN;

                        





                       
                        obj.Target_Achieved_After_State_Check = reader.GetString(reader.GetOrdinal("Target_Achieved_After_State_Check"));
                        //obj.Payout_Amount_Same_Branch = reader.GetString(reader.GetOrdinal("Payout_Amount_Other_Branch"));
                        obj.FOC_Qty = reader.GetString(reader.GetOrdinal("FOC_Qty"));
                        obj.Total_Sale_Qty = reader.GetString(reader.GetOrdinal("Tot_Sale_Qty"));
                        obj.Return_QTY = reader.GetString(reader.GetOrdinal("Returns_QTY"));
                        obj.Net_QTY = reader.GetString(reader.GetOrdinal("Sale_Qty"));

                        obj.Total_Sale_Amount = reader.GetString(reader.GetOrdinal("Sales_Amount"));
                        obj.Total_Return_Amount = reader.GetString(reader.GetOrdinal("Return_Amount"));
                        obj.Net_Amount = reader.GetString(reader.GetOrdinal("Amount"));
                        obj.Discount_Amount = reader.GetString(reader.GetOrdinal("Discount_Amount"));
                        obj.AmountAfterDiscount = reader.GetString(reader.GetOrdinal("Amount_After_Discount"));
                        //obj.Basic_Rate = reader.GetDouble(reader.GetOrdinal("Basic_Rate"));
                        obj.Target_Achieved = reader.GetString(reader.GetOrdinal("Target_Achieved"));
                        obj.Slab_Achieved = reader.GetString(reader.GetOrdinal("Slab_Achieved"));
                        obj.Slab1GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab1GrowthPercentage"));
                        obj.Slab2GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab2GrowthPercentage"));
                        obj.Slab3GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab3GrowthPercentage"));
                        obj.Slab4GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab4GrowthPercentage"));
                        obj.Slab5GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab5GrowthPercentage"));
                        obj.Slab6GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab6GrowthPercentage"));
                        obj.Slab7GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab7GrowthPercentage"));
                        obj.Slab8GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab8GrowthPercentage"));
                        obj.Slab9GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab9GrowthPercentage"));
                        obj.Slab10GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab10GrowthPercentage"));
                        obj.Slab11GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab11GrowthPercentage"));
                        obj.Slab12GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab12GrowthPercentage"));
                        obj.Slab13GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab13GrowthPercentage"));
                        obj.Slab14GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab14GrowthPercentage"));
                        obj.Slab15GrowthPercentage = reader.GetString(reader.GetOrdinal("Slab15GrowthPercentage"));

                        SqlCommand cmd1 = new SqlCommand();
                        param = new SqlParameter();
                        param.ParameterName = "@SchemeId";
                        param.SqlDbType = SqlDbType.VarChar;
                        param.Value = obj.SchemeId;
                        cmd1.Parameters.Add(param);
                        param = new SqlParameter();
                        param.ParameterName = "@Region";
                        param.SqlDbType = SqlDbType.VarChar;
                        param.Value = obj.Region;
                        cmd1.Parameters.Add(param);
                        param = new SqlParameter();
                        param.ParameterName = "@Branch";
                        param.SqlDbType = SqlDbType.VarChar;
                        param.Value = obj.Branch_Code;
                        cmd1.Parameters.Add(param);
                        param = new SqlParameter();
                        param.ParameterName = "@Finish";
                        param.SqlDbType = SqlDbType.VarChar;
                        param.Value = obj.Finish;
                        cmd1.Parameters.Add(param);
                        param = new SqlParameter();
                        param.ParameterName = "@Material";
                        param.SqlDbType = SqlDbType.VarChar;
                        param.Value = obj.Material;
                        cmd1.Parameters.Add(param);
                        param = new SqlParameter();
                        param.ParameterName = "@Category";
                        param.SqlDbType = SqlDbType.VarChar;
                        param.Value = obj.Category;
                        cmd1.Parameters.Add(param);
                        param = new SqlParameter();
                        param.ParameterName = "@SubCategory";
                        param.SqlDbType = SqlDbType.VarChar;
                        param.Value = obj.SubCategory;
                        cmd1.Parameters.Add(param);
                        param = new SqlParameter();
                        param.ParameterName = "@BAGSTIN";
                        param.SqlDbType = SqlDbType.VarChar;
                        param.Value = obj.BA_GSTIN;
                        cmd1.Parameters.Add(param);

                        cmd1.Connection = conn;
                        cmd1.CommandText = "uspGetComparisonQty";
                        cmd1.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd1);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0 && !string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][0])))
                        {
                            double growthPercentage;
                            obj.Amount_For_Payout = "0";
                            obj.SlabAchievedPercentage = "0";

                            obj.NetComparisonQty = Convert.ToString(dt.Rows[0][0]);
                            obj.NetComparisonAmount = Convert.ToString(dt.Rows[0][1]);

                            if (Convert.ToString(dt.Rows[0][0]) == "0")
                            {
                                if (Convert.ToString(obj.Net_QTY) == "0")
                                {
                                    growthPercentage = 0;
                                }
                                else
                                {
                                    growthPercentage = 100;
                                }
                            }
                            else
                            {
                                growthPercentage = Math.Round(((Convert.ToDouble(obj.Net_QTY) - Convert.ToDouble(dt.Rows[0][0])) / Convert.ToDouble(dt.Rows[0][0])) * 100, 2);
                            }
                            obj.GrowthSalePercentage = Convert.ToString(growthPercentage);
                            if (growthPercentage > Convert.ToDouble(obj.Slab1GrowthPercentage) && Convert.ToInt16(obj.Slab1GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "1";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab2GrowthPercentage) && Convert.ToInt16(obj.Slab2GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "2";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            // }
                            if (growthPercentage > Convert.ToDouble(obj.Slab3GrowthPercentage) && Convert.ToInt16(obj.Slab3GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "3";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}

                            if (growthPercentage > Convert.ToDouble(obj.Slab4GrowthPercentage) && Convert.ToInt16(obj.Slab4GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "4";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab5GrowthPercentage) && Convert.ToInt16(obj.Slab5GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "5";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab6GrowthPercentage) && Convert.ToInt16(obj.Slab6GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "6";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab7GrowthPercentage) && Convert.ToInt16(obj.Slab7GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "7";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab8GrowthPercentage) && Convert.ToInt16(obj.Slab8GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "8";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab9GrowthPercentage) && Convert.ToInt16(obj.Slab9GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "9";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab10GrowthPercentage) && Convert.ToInt16(obj.Slab10GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "10";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab11GrowthPercentage) && Convert.ToInt16(obj.Slab11GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "11";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab12GrowthPercentage) && Convert.ToInt16(obj.Slab12GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "12";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab13GrowthPercentage) && Convert.ToInt16(obj.Slab13GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "13";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab14GrowthPercentage) && Convert.ToInt16(obj.Slab14GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "14";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                            if (growthPercentage > Convert.ToDouble(obj.Slab15GrowthPercentage) && Convert.ToInt16(obj.Slab15GrowthPercentage) != 0)
                            {
                                obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                                obj.SlabAchievedPercentage = "15";
                            }
                            //else
                            //{
                            //    obj.Amount_For_Payout = "0";
                            //    obj.SlabAchievedPercentage = "0";
                            //}
                        }
                        else
                        {
                            obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                            obj.NetComparisonQty = "0";
                            obj.NetComparisonAmount = "0";
                            obj.GrowthSalePercentage = "100";
                            obj.SlabAchievedPercentage = "0";
                        }


                        list.Add(obj);
                    }
                    if (reader.NextResult())
                    {
                        // list[1].lstTotalRecordslstTotalRecords objCount = new lstTotalRecords();
                        while (reader.Read())
                        {
                            SalesPayout obj = new SalesPayout();
                            obj.totRecords = reader.GetString(reader.GetOrdinal("TotalRecords"));
                            list.Add(obj);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                //throw;
            }
            finally
            {
                CloseConnection();
            }


            return list;
        }
        public async Task ExecuteCreateCNNonQuery(SqlCommand cmd)
        {
            string msg = string.Empty;
            try
            {
                OpenConnection();
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();
                //msg = "Payout has been freez successfully.";
            }
            catch (Exception ex)
            {
                msg = "Error occured";
                ErrorLog("", ex.Message, ex.StackTrace);
                throw;
            }
            finally
            {
                CloseConnection();
            }

        }
        public async Task<List<ConsolidateSalesDataSchemeWise>> GetConsolidateSalesDataSchemeWise(int pageNumber)
        {
            List<ConsolidateSalesDataSchemeWise> list = new List<ConsolidateSalesDataSchemeWise>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_SchConsilidateSummary";
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter param = new SqlParameter();
                param = new SqlParameter();
                param.ParameterName = "@PageNumber";
                param.SqlDbType = SqlDbType.VarChar;
                param.Value = pageNumber;
                cmd.Parameters.Add(param);
                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ConsolidateSalesDataSchemeWise obj = new ConsolidateSalesDataSchemeWise();

                        if (!reader.IsDBNull("SchemeId"))
                        {
                            obj.SchemeId = reader.GetString(reader.GetOrdinal("SchemeId"));
                        }
                        if (!reader.IsDBNull("Finish"))
                        {
                            obj.Finish = reader.GetString(reader.GetOrdinal("Finish"));
                        }
                        if (!reader.IsDBNull("Customer"))
                        {
                            obj.Customer = reader.GetString(reader.GetOrdinal("Customer"));
                        }

                        if (!reader.IsDBNull("MaterialCode"))
                        {
                            obj.Material = reader.GetString(reader.GetOrdinal("MaterialCode"));
                        }
                        if (!reader.IsDBNull("SchConsilidateId"))
                        {
                            obj.ConsolidateSummaryId = reader.GetString(reader.GetOrdinal("SchConsilidateId"));
                        }
                        if (!reader.IsDBNull("Region"))
                        {
                            obj.Region = reader.GetString(reader.GetOrdinal("Region"));
                        }
                        if (!reader.IsDBNull("BranchCode"))
                        {
                            obj.BranchCode = reader.GetString(reader.GetOrdinal("BranchCode"));
                        }
                        if (!reader.IsDBNull("Point"))
                        {
                            obj.Point = reader.GetString(reader.GetOrdinal("Point"));
                        }
                        if (!reader.IsDBNull("Unit"))
                        {
                            obj.Unit = reader.GetString(reader.GetOrdinal("Unit"));
                        }
                        if (!reader.IsDBNull("Type"))
                        {
                            obj.Type = reader.GetString(reader.GetOrdinal("Type"));
                        }
                        if (!reader.IsDBNull("Total_Sale_Qty"))
                        {
                            obj.TotalSaleQty = reader.GetString(reader.GetOrdinal("Total_Sale_Qty"));
                        }


                        if (!reader.IsDBNull("TotalSaleAmount"))
                        {
                            obj.TotalSaleAmount = reader.GetString(reader.GetOrdinal("TotalSaleAmount"));
                        }

                        if (!reader.IsDBNull("NetAmount"))
                        {
                            obj.NetSaleAmount = reader.GetString(reader.GetOrdinal("NetAmount"));
                        }

                        if (!reader.IsDBNull("Category"))
                        {
                            obj.Category = reader.GetString(reader.GetOrdinal("Category"));
                        }
                        if (!reader.IsDBNull("SubCategory"))
                        {
                            obj.SubCategory = reader.GetString(reader.GetOrdinal("SubCategory"));
                        }
                        if (!reader.IsDBNull("Returns_QTY"))
                        {
                            obj.ReturnSaleQty = reader.GetString(reader.GetOrdinal("Returns_QTY"));
                        }
                        if (!reader.IsDBNull("NetQty"))
                        {
                            obj.TotalSaleNetQty = reader.GetString(reader.GetOrdinal("NetQty"));
                        }
                        if (!reader.IsDBNull("Discount_Amount"))
                        {
                            obj.DiscountAmount = reader.GetString(reader.GetOrdinal("Discount_Amount"));
                        }
                        if (!reader.IsDBNull("Amount_After_Discount"))
                        {
                            obj.AmountAfterDiscount = reader.GetString(reader.GetOrdinal("Amount_After_Discount"));
                        }
                        //obj.lstTotalRecords=
                        list.Add(obj);
                    }
                    if (reader.NextResult())
                    {
                        // list[1].lstTotalRecordslstTotalRecords objCount = new lstTotalRecords();
                        while (reader.Read())
                        {
                            ConsolidateSalesDataSchemeWise obj = new ConsolidateSalesDataSchemeWise();
                            obj.totRecords = reader.GetString(reader.GetOrdinal("TotalRecords"));
                            list.Add(obj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }

        public async Task<string> ExecuteFreezNonQuery(SqlCommand cmd)
        {
            string msg = string.Empty;
            try
            {
                OpenConnection();
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();
                //msg = "Payout has been freez successfully.";
            }
            catch (Exception ex)
            {
                msg = "Error occured";
                ErrorLog("", ex.Message, ex.StackTrace);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            // msg = (string)cmd.Parameters["@RequestedId"].Value;

            return msg;
        }
        public async Task<string> ExecuteNonQuery(SqlCommand cmd)
        {
            string msg = string.Empty;
            try
            {
                OpenConnection();
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();
                //msg = "Payout has been freez successfully.";
            }
            catch (Exception ex)
            {
                msg = "Error occured";
                ErrorLog("", ex.Message, ex.StackTrace);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            msg = (string)cmd.Parameters["@RequestedId"].Value;

            return msg;
        }
        public async Task<string> ExecuteScalar(SqlCommand cmd)
        {
            string msg = string.Empty;
            try
            {
                OpenConnection();
                cmd.Connection = conn;
                msg = (string)cmd.ExecuteScalar();
                //msg = "Payout has been freez successfully.";
            }
            catch (Exception ex)
            {
                msg = "Error occured";
                ErrorLog("", ex.Message, ex.StackTrace);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return msg;
        }
        public async Task<List<SalesPayout>> GetGeneratedPayoutForFinance()
        {
            List<SalesPayout> list = new List<SalesPayout>();
            try
            {
                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetGeneratedPayoutForFinance";
                cmd.CommandType = CommandType.StoredProcedure;

                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SalesPayout obj = new SalesPayout();
                        if (!reader.IsDBNull("CreatedDate"))
                        {
                            obj.CreatedOn = reader.GetString(reader.GetOrdinal("CreatedDate"));
                        }

                        if (!reader.IsDBNull("SchSummaryId"))
                        {
                            obj.SchSummaryId = reader.GetString(reader.GetOrdinal("SchSummaryId"));
                        }
                        if (!reader.IsDBNull("Region"))
                        {
                            obj.Region = reader.GetString(reader.GetOrdinal("Region"));
                        }
                        if (!reader.IsDBNull("PayOutCalculationId"))
                        {
                            obj.PayOutCalculationId = reader.GetString(reader.GetOrdinal("PayOutCalculationId"));
                        }
                        if (!reader.IsDBNull("Branch_Code"))
                        {
                            obj.Branch_Code = reader.GetString(reader.GetOrdinal("Branch_Code"));
                        }
                        //if (!reader.IsDBNull("Transaction_Type"))
                        //{
                        //    obj.TransactionType = reader.GetString(reader.GetOrdinal("Transaction_Type"));
                        //}

                        //obj.SecSaleInvID = reader.GetInt32(reader.GetOrdinal("SecSaleInvID"));

                        //Add new 3 columns
                        obj.Qty = reader.GetString(reader.GetOrdinal("Qty"));
                        obj.Net_Amounts = reader.GetString(reader.GetOrdinal("Net_Amounts"));
                        obj.ItemBrndGrp = reader.GetString(reader.GetOrdinal("ItemBrandGrp"));


                        obj.SchemeName = reader.GetString(reader.GetOrdinal("SchemeName"));
                        obj.SchemeId = reader.GetString(reader.GetOrdinal("SchemeId"));
                        obj.Point = reader.GetDecimal(reader.GetOrdinal("Point"));
                        obj.Unit = reader.GetString(reader.GetOrdinal("Unit"));
                        obj.Type = reader.GetString(reader.GetOrdinal("Type"));
                        obj.Category = reader.GetString(reader.GetOrdinal("Category"));
                        obj.SubCategory = reader.GetString(reader.GetOrdinal("SubCategory"));
                        obj.Distributor_code = reader.GetString(reader.GetOrdinal("Distributor_code"));
                        obj.Distributor_name = reader.GetString(reader.GetOrdinal("Distributor_name"));

                        /// start code by rohit
                        //  obj.Distributor_code = reader.GetString(reader.GetOrdinal("Distributor_code")); 
                        obj.Distributor_name = reader.GetString(reader.GetOrdinal("Distributor_name")); ;
                        //obj.Distributor_name= obj.Distributor_name.Split(',').Distinct();
                        var DistributorName = obj.Distributor_name.Split(',')
                                  .Distinct();
                        string commaDistributorName = String.Join(", ", DistributorName).Replace(", T...", "");
                        obj.Distributor_name = "";
                        obj.Distributor_name = commaDistributorName;

                        obj.Distributor_Code_SAP = reader.GetString(reader.GetOrdinal("Distributor_Code_SAP"));

                        var DistributorCodeSAP = obj.Distributor_Code_SAP.Split(',').Distinct();

                        string commaDistributorCodeSAP = String.Join(", ", DistributorCodeSAP).Replace(", T...", "");

                        obj.Distributor_Code_SAP = "";

                        obj.Distributor_Code_SAP = commaDistributorCodeSAP;

                        // obj.Distributor_Code_SAP = reader.GetString(reader.GetOrdinal("Distributor_Code_SAP"));

                        //// end code by rohit

                        obj.Distributor_gst = reader.GetString(reader.GetOrdinal("Distributor_gst"));
                        obj.BA_Code = reader.GetString(reader.GetOrdinal("BA_Code"));
                        obj.BA_Name = reader.GetString(reader.GetOrdinal("BA_Name"));
                        obj.BA_GSTIN = reader.GetString(reader.GetOrdinal("BA_GSTIN"));
                        // obj.Invoice_Created_Date = reader.GetString(reader.GetOrdinal("Invoice_Created_Date"));
                        // obj.Created_Date = reader.GetString(reader.GetOrdinal("Created_Date"));
                        obj.BA_Code = reader.GetString(reader.GetOrdinal("BA_Code"));
                        obj.BA_Name = reader.GetString(reader.GetOrdinal("BA_Name"));
                        obj.BA_GSTIN = reader.GetString(reader.GetOrdinal("BA_GSTIN"));
                        //obj.Slab1Value1 = reader.GetInt32(reader.GetOrdinal("Slab1Value1")); sunil 2410
                        //obj.Slab1Value2 = reader.GetInt32(reader.GetOrdinal("Slab1Value2"));
                        //obj.Slab2Value1 = reader.GetInt32(reader.GetOrdinal("Slab2Value1"));
                        //obj.Slab2Value2 = reader.GetInt32(reader.GetOrdinal("Slab2Value2"));
                        //obj.Slab3Value1 = reader.GetInt32(reader.GetOrdinal("Slab3Value1"));
                        //obj.Slab3Value2 = reader.GetInt32(reader.GetOrdinal("Slab3Value2"));
                        //obj.Slab4Value1 = reader.GetInt32(reader.GetOrdinal("Slab4Value1"));
                        //obj.Slab4Value2 = reader.GetInt32(reader.GetOrdinal("Slab4Value2"));
                        //obj.Slab5Value1 = reader.GetInt32(reader.GetOrdinal("Slab5Value1"));
                        //obj.Slab5Value2 = reader.GetInt32(reader.GetOrdinal("Slab5Value2"));
                        //obj.Slab6Value1 = reader.GetInt32(reader.GetOrdinal("Slab6Value1"));
                        //obj.Slab6Value2 = reader.GetInt32(reader.GetOrdinal("Slab6Value2"));
                        //obj.Slab7Value1 = reader.GetInt32(reader.GetOrdinal("Slab7Value1"));
                        //obj.Slab7Value2 = reader.GetInt32(reader.GetOrdinal("Slab7Value2"));
                        //obj.Slab8Value1 = reader.GetInt32(reader.GetOrdinal("Slab8Value1"));
                        //obj.Slab8Value2 = reader.GetInt32(reader.GetOrdinal("Slab8Value2"));
                        //obj.Slab9Value1 = reader.GetInt32(reader.GetOrdinal("Slab9Value1"));
                        //obj.Slab9Value2 = reader.GetInt32(reader.GetOrdinal("Slab9Value2"));
                        //obj.Slab10Value1 = reader.GetInt32(reader.GetOrdinal("Slab10Value1"));
                        //obj.Slab10Value2 = reader.GetInt32(reader.GetOrdinal("Slab10Value2"));
                        //obj.Slab11Value1 = reader.GetInt32(reader.GetOrdinal("Slab11Value1"));
                        //obj.Slab11Value2 = reader.GetInt32(reader.GetOrdinal("Slab11Value2"));
                        //obj.Slab12Value1 = reader.GetInt32(reader.GetOrdinal("Slab12Value1"));
                        //obj.Slab12Value2 = reader.GetInt32(reader.GetOrdinal("Slab12Value2"));
                        //obj.Slab13Value1 = reader.GetInt32(reader.GetOrdinal("Slab13Value1"));
                        //obj.Slab13Value2 = reader.GetInt32(reader.GetOrdinal("Slab13Value2"));
                        //obj.Slab14Value1 = reader.GetInt32(reader.GetOrdinal("Slab14Value1"));
                        //obj.Slab14Value2 = reader.GetInt32(reader.GetOrdinal("Slab14Value2"));
                        //obj.Slab15Value1 = reader.GetInt32(reader.GetOrdinal("Slab15Value1"));
                        //obj.Slab15Value2 = reader.GetInt32(reader.GetOrdinal("Slab15Value2")); sunil2410
                        obj.Target_Achieved_After_State_Check = reader.GetString(reader.GetOrdinal("Target_Achieved_After_State_Check"));
                        obj.FOC_Qty = reader.GetString(reader.GetOrdinal("FOC_Qty"));
                        obj.Total_Sale_Qty = reader.GetString(reader.GetOrdinal("Tot_Sale_Qty"));
                        obj.Return_QTY = reader.GetString(reader.GetOrdinal("Returns_QTY"));
                        obj.Net_QTY = reader.GetString(reader.GetOrdinal("Sale_Qty"));
                        obj.Total_Sale_Amount = reader.GetString(reader.GetOrdinal("Sales_Amount"));
                        obj.Total_Return_Amount = reader.GetString(reader.GetOrdinal("Return_Amount"));
                        obj.Net_Amount = reader.GetString(reader.GetOrdinal("Amount"));
                        obj.Discount_Amount = reader.GetString(reader.GetOrdinal("Discount_Amount"));
                        obj.AmountAfterDiscount = reader.GetString(reader.GetOrdinal("Amount_After_Discount"));
                        //obj.Basic_Rate = reader.GetDouble(reader.GetOrdinal("Basic_Rate"));
                        obj.Target_Achieved = reader.GetString(reader.GetOrdinal("Target_Achieved"));
                        obj.Slab_Achieved = reader.GetString(reader.GetOrdinal("Slab_Achieved"));
                        obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));

                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                //throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }
        public async Task<List<SAPAPIResponseWithDetails>> GetSAPAPIResponseWithDetails()
        {
            List<SAPAPIResponseWithDetails> list = new List<SAPAPIResponseWithDetails>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetAPIResponse";
                cmd.CommandType = CommandType.StoredProcedure;

                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SAPAPIResponseWithDetails obj = new SAPAPIResponseWithDetails();

                        if (!reader.IsDBNull("RequestedId"))
                        {
                            obj.RequestedId = reader.GetString(reader.GetOrdinal("RequestedId"));
                        }
                        if (!reader.IsDBNull("PayoutId"))
                        {
                            obj.PayoutId = reader.GetString(reader.GetOrdinal("PayoutId"));
                        }
                        if (!reader.IsDBNull("Customer"))
                        {
                            obj.Customer = reader.GetString(reader.GetOrdinal("Customer"));

                            var CustomerName = obj.Customer.Split(',')
                                 .Distinct();
                            string commaCustomerName = String.Join(", ", CustomerName).Replace(", T...", "");
                            obj.Customer = "";
                            obj.Customer = commaCustomerName;


                        }
                        if (!reader.IsDBNull("ConditionAmount"))
                        {
                            obj.ConditionAmount = reader.GetString(reader.GetOrdinal("ConditionAmount"));
                        }
                        if (!reader.IsDBNull("BA_GSTIN"))
                        {
                            obj.BA_GSTIN = reader.GetString(reader.GetOrdinal("BA_GSTIN"));
                        }
                        if (!reader.IsDBNull("CNUniqueId"))
                        {
                            obj.CNUniqueId = reader.GetString(reader.GetOrdinal("CNUniqueId"));
                        }
                        if (!reader.IsDBNull("CreditMemo"))
                        {
                            obj.CreditMemo = reader.GetString(reader.GetOrdinal("CreditMemo"));
                        }
                        if (!reader.IsDBNull("CreditMemoInvoice"))
                        {
                            obj.CreditMemoInvoice = reader.GetString(reader.GetOrdinal("CreditMemoInvoice"));
                        }
                        if (!reader.IsDBNull("Distributor_name"))
                        {
                            obj.Distributor_name = reader.GetString(reader.GetOrdinal("Distributor_name"));



                            var Distributor_name = obj.Distributor_name.Split(',')
                                 .Distinct();
                            string commaDistributor_name = String.Join(", ", Distributor_name).Replace(", T...", "");
                            obj.Distributor_name = "";
                            obj.Distributor_name = commaDistributor_name;


                        }
                        if (!reader.IsDBNull("Distributor_City"))
                        {
                            obj.Distributor_City = reader.GetString(reader.GetOrdinal("Distributor_City"));

                            var Distributor_City = obj.Distributor_City.Split(',')
                               .Distinct();
                            string commaDistributor_City = String.Join(", ", Distributor_City).Replace(", T...", "");
                            obj.Distributor_City = "";
                            obj.Distributor_City = commaDistributor_City;

                        }
                        if (!reader.IsDBNull("BaName"))
                        {
                            obj.BA_Name = reader.GetString(reader.GetOrdinal("BaName"));

                            var BA_Name = obj.BA_Name.Split(',')
                                 .Distinct();
                            string commaBA_Name = String.Join(", ", BA_Name).Replace(", T...", "");
                            obj.BA_Name = "";
                            obj.BA_Name = commaBA_Name;


                        }
                        if (!reader.IsDBNull("BA_City"))
                        {
                            obj.BA_City = reader.GetString(reader.GetOrdinal("BA_City"));

                            

                            var BA_City = obj.BA_City.Split(',')
                                 .Distinct();
                            string commaBA_City = String.Join(", ", BA_City).Replace(", T...", "");
                            obj.BA_City = "";
                            obj.BA_City = commaBA_City;


                        }
                        if (!reader.IsDBNull("SchemeId"))
                        {
                            obj.SchemeId = reader.GetString(reader.GetOrdinal("SchemeId"));
                        }
                        if (!reader.IsDBNull("schemeName"))
                        {
                            obj.SchemeName = reader.GetString(reader.GetOrdinal("schemeName"));
                        }
                        if (!reader.IsDBNull("ErrorType"))
                        {
                            obj.SAPErrorType = reader.GetString(reader.GetOrdinal("ErrorType"));
                        }
                        if (!reader.IsDBNull("ErrorMessage"))
                        {
                            obj.SAPErrorMessage = reader.GetString(reader.GetOrdinal("ErrorMessage"));
                        }
                        if (!reader.IsDBNull("CreatedDate"))
                        {
                            obj.CreatedON = reader.GetString(reader.GetOrdinal("CreatedDate"));
                        }


                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }

        public async Task<List<RequestedData>> GetRequestedDataToAPI()
        {
            List<RequestedData> list = new List<RequestedData>();
            try
            {
                //SqlParameter param = null;
                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetRequestedData";
                cmd.CommandType = CommandType.StoredProcedure;

                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        RequestedData obj = new RequestedData();

                        if (!reader.IsDBNull("RequestedId"))
                        {

                            obj.RequestID = reader.GetString(reader.GetOrdinal("RequestedId"));
                        }
                        if (!reader.IsDBNull("ImpData"))
                        {

                            obj.ImpData = reader.GetString(reader.GetOrdinal("ImpData"));
                        }
                        

                        if (!reader.IsDBNull("SchemeId"))
                        {
                            obj.SchemeId = reader.GetString(reader.GetOrdinal("SchemeId"));
                        }
                        if (!reader.IsDBNull("schemeName"))
                        {
                            obj.SchemeName = reader.GetString(reader.GetOrdinal("schemeName"));
                        }
                        if (!reader.IsDBNull("BA_Code"))
                        {
                            obj.bacode = reader.GetString(reader.GetOrdinal("BA_Code"));
                        }
                        if (!reader.IsDBNull("BaName"))
                        {
                            obj.baname = reader.GetString(reader.GetOrdinal("BaName"));
                        }
                        if (!reader.IsDBNull("PayoutId"))
                        {
                            obj.PayoutID = reader.GetString(reader.GetOrdinal("PayoutId"));
                        }
                        if (!reader.IsDBNull("DistributionChannel"))
                        {
                            obj.DistributionChannel = reader.GetString(reader.GetOrdinal("DistributionChannel"));
                        }
                        if (!reader.IsDBNull("DivisionCustomer"))
                        {
                            obj.DivisionCustomer = reader.GetString(reader.GetOrdinal("DivisionCustomer"));
                        }
                        if (!reader.IsDBNull("Customer"))
                        {
                            obj.Customer = reader.GetString(reader.GetOrdinal("Customer"));
                            var vCustomer = obj.Customer.Split(',')
                                 .Distinct();
                            string commaCustomer = String.Join(", ", vCustomer).Replace(", T...", "");
                            obj.Customer = "";
                            obj.Customer = commaCustomer;



                        }
                        if (!reader.IsDBNull("Plant"))
                        {
                            obj.Plant = reader.GetString(reader.GetOrdinal("Plant"));
                        }
                        if (!reader.IsDBNull("Line_Item"))
                        {
                            obj.LineItem = reader.GetString(reader.GetOrdinal("Line_Item"));
                        }
                        if (!reader.IsDBNull("Material"))
                        {
                            obj.Material = reader.GetString(reader.GetOrdinal("Material"));
                        }
                        obj.Quantity = reader.GetString(reader.GetOrdinal("Quantity"));
                        obj.UOM = reader.GetString(reader.GetOrdinal("UOM"));
                        obj.PayoutAmount = reader.GetString(reader.GetOrdinal("PayoutAmount"));
                        //obj.SchemeId = reader.GetString(reader.GetOrdinal("SchemeId"));
                        //obj.BACode = reader.GetString(reader.GetOrdinal("BA_Code"));
                        obj.RequestDate = reader.GetString(reader.GetOrdinal("RequestedON"));


                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                //throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }
        public async Task<List<SalesPayout>> GetCalculatedPayoutForFinanceCustomerWise(SqlCommand cmd)
        {
            List<SalesPayout> list = new List<SalesPayout>();
            try
            {
                OpenConnection();
                // SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "GetCalculatedPayoutData_ByFilter";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SalesPayout obj = new SalesPayout();
                        if (!reader.IsDBNull("SecSaleInvID"))
                        {
                            obj.SecSaleInvID = reader.GetString(reader.GetOrdinal("SecSaleInvID"));
                        }

                        if (!reader.IsDBNull("Voucher_Date"))
                        {
                            obj.VoucherDate = reader.GetString(reader.GetOrdinal("Voucher_Date"));
                        }
                        if (!reader.IsDBNull("CreatedON"))
                        {
                            obj.CreatedOn = reader.GetString(reader.GetOrdinal("CreatedON"));
                        }

                        if (!reader.IsDBNull("SchSummaryId"))
                        {
                            obj.SchSummaryId = reader.GetString(reader.GetOrdinal("SchSummaryId"));
                        }
                        if (!reader.IsDBNull("Region"))
                        {
                            obj.Region = reader.GetString(reader.GetOrdinal("Region"));
                        }
                        if (!reader.IsDBNull("PayOutCalculationId"))
                        {
                            obj.PayOutCalculationId = reader.GetString(reader.GetOrdinal("PayOutCalculationId"));
                        }
                        if (!reader.IsDBNull("Branch_Code"))
                        {
                            obj.Branch_Code = reader.GetString(reader.GetOrdinal("Branch_Code"));
                        }
                        //if (!reader.IsDBNull("Transaction_Type"))
                        //{
                        //    obj.TransactionType = reader.GetString(reader.GetOrdinal("Transaction_Type"));
                        //}

                        //obj.SecSaleInvID = reader.GetInt32(reader.GetOrdinal("SecSaleInvID"));
                        obj.SchemeName = reader.GetString(reader.GetOrdinal("SchemeName"));
                        obj.SchemeId = reader.GetString(reader.GetOrdinal("SchemeId"));
                        obj.Point = reader.GetDecimal(reader.GetOrdinal("Point"));
                        obj.Unit = reader.GetString(reader.GetOrdinal("Unit"));
                        obj.Type = reader.GetString(reader.GetOrdinal("Type"));
                        obj.Category = reader.GetString(reader.GetOrdinal("Category"));
                        obj.SubCategory = reader.GetString(reader.GetOrdinal("SubCategory"));
                        obj.Distributor_code = reader.GetString(reader.GetOrdinal("Distributor_code"));
                        obj.Distributor_name = reader.GetString(reader.GetOrdinal("Distributor_name"));
                        obj.Distributor_Code_SAP = reader.GetString(reader.GetOrdinal("Distributor_Code_SAP"));
                        obj.Distributor_gst = reader.GetString(reader.GetOrdinal("Distributor_gst"));
                        obj.BA_Code = reader.GetString(reader.GetOrdinal("BA_Code"));
                        obj.BA_Name = reader.GetString(reader.GetOrdinal("BA_Name"));
                        obj.BA_GSTIN = reader.GetString(reader.GetOrdinal("BA_GSTIN"));
                        // obj.Invoice_Created_Date = reader.GetString(reader.GetOrdinal("Invoice_Created_Date"));
                        // obj.Created_Date = reader.GetString(reader.GetOrdinal("Created_Date"));
                        obj.BA_Code = reader.GetString(reader.GetOrdinal("BA_Code"));
                        obj.BA_Name = reader.GetString(reader.GetOrdinal("BA_Name"));
                        obj.BA_GSTIN = reader.GetString(reader.GetOrdinal("BA_GSTIN"));
                        //obj.Slab1Value1 = reader.GetInt32(reader.GetOrdinal("Slab1Value1"));
                        //obj.Slab1Value2 = reader.GetInt32(reader.GetOrdinal("Slab1Value2"));
                        //obj.Slab2Value1 = reader.GetInt32(reader.GetOrdinal("Slab2Value1"));
                        //obj.Slab2Value2 = reader.GetInt32(reader.GetOrdinal("Slab2Value2"));
                        //obj.Slab3Value1 = reader.GetInt32(reader.GetOrdinal("Slab3Value1"));
                        //obj.Slab3Value2 = reader.GetInt32(reader.GetOrdinal("Slab3Value2"));
                        //obj.Slab4Value1 = reader.GetInt32(reader.GetOrdinal("Slab4Value1"));
                        //obj.Slab4Value2 = reader.GetInt32(reader.GetOrdinal("Slab4Value2"));
                        //obj.Slab5Value1 = reader.GetInt32(reader.GetOrdinal("Slab5Value1"));
                        //obj.Slab5Value2 = reader.GetInt32(reader.GetOrdinal("Slab5Value2"));
                        //obj.Slab6Value1 = reader.GetInt32(reader.GetOrdinal("Slab6Value1"));
                        //obj.Slab6Value2 = reader.GetInt32(reader.GetOrdinal("Slab6Value2"));
                        //obj.Slab7Value1 = reader.GetInt32(reader.GetOrdinal("Slab7Value1"));
                        //obj.Slab7Value2 = reader.GetInt32(reader.GetOrdinal("Slab7Value2"));
                        //obj.Slab8Value1 = reader.GetInt32(reader.GetOrdinal("Slab8Value1"));
                        //obj.Slab8Value2 = reader.GetInt32(reader.GetOrdinal("Slab8Value2"));
                        //obj.Slab9Value1 = reader.GetInt32(reader.GetOrdinal("Slab9Value1"));
                        //obj.Slab9Value2 = reader.GetInt32(reader.GetOrdinal("Slab9Value2"));
                        //obj.Slab10Value1 = reader.GetInt32(reader.GetOrdinal("Slab10Value1"));
                        //obj.Slab10Value2 = reader.GetInt32(reader.GetOrdinal("Slab10Value2"));
                        //obj.Slab11Value1 = reader.GetInt32(reader.GetOrdinal("Slab11Value1"));
                        //obj.Slab11Value2 = reader.GetInt32(reader.GetOrdinal("Slab11Value2"));
                        //obj.Slab12Value1 = reader.GetInt32(reader.GetOrdinal("Slab12Value1"));
                        //obj.Slab12Value2 = reader.GetInt32(reader.GetOrdinal("Slab12Value2"));
                        //obj.Slab13Value1 = reader.GetInt32(reader.GetOrdinal("Slab13Value1"));
                        //obj.Slab13Value2 = reader.GetInt32(reader.GetOrdinal("Slab13Value2"));
                        //obj.Slab14Value1 = reader.GetInt32(reader.GetOrdinal("Slab14Value1"));
                        //obj.Slab14Value2 = reader.GetInt32(reader.GetOrdinal("Slab14Value2"));
                        //obj.Slab15Value1 = reader.GetInt32(reader.GetOrdinal("Slab15Value1"));
                        //obj.Slab15Value2 = reader.GetInt32(reader.GetOrdinal("Slab15Value2"));
                        obj.Target_Achieved_After_State_Check = reader.GetString(reader.GetOrdinal("Target_Achieved_After_State_Check"));
                        obj.FOC_Qty = reader.GetString(reader.GetOrdinal("FOC_Qty"));
                        obj.Total_Sale_Qty = reader.GetString(reader.GetOrdinal("Tot_Sale_Qty"));
                        //obj.Return_QTY = reader.GetString(reader.GetOrdinal("Returns_QTY"));
                        //obj.Net_QTY = reader.GetString(reader.GetOrdinal("Sale_Qty"));
                        obj.Total_Sale_Amount = reader.GetString(reader.GetOrdinal("Sales_Amount"));
                        //obj.Total_Return_Amount = reader.GetString(reader.GetOrdinal("Return_Amount"));
                        //obj.Net_Amount = reader.GetString(reader.GetOrdinal("Amount"));
                        obj.Discount_Amount = reader.GetString(reader.GetOrdinal("Discount_Amount"));
                        obj.AmountAfterDiscount = reader.GetString(reader.GetOrdinal("Amount_After_Discount"));
                        obj.Basic_Rate = reader.GetString(reader.GetOrdinal("Basic_Rate"));
                        //obj.Target_Achieved = reader.GetString(reader.GetOrdinal("Target_Achieved"));
                        //obj.Slab_Achieved = reader.GetString(reader.GetOrdinal("Slab_Achieved"));
                        //obj.Amount_For_Payout = reader.GetString(reader.GetOrdinal("Amount_For_Payout"));
                        obj.Finish = reader.GetString(reader.GetOrdinal("Finish"));
                        obj.Material = reader.GetString(reader.GetOrdinal("MaterialCode"));

                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                //throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }
        public async Task<List<DistributorList>> GetDistributor(int chunkNumber, int chunkSize)
       // public async Task<(List<DistributorList>, int)> GetDistributor(int chunkNumber, int chunkSize)
        {
            List<DistributorList> list = new List<DistributorList>();
           // int totalCount = 0;


            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                cmd.CommandText = "usp_GetDistributorList";
                int skipCount = (chunkNumber - 1) * chunkSize; // Calculate how many records to skip
                cmd.Parameters.AddWithValue("@Skip", skipCount);
                cmd.Parameters.AddWithValue("@ChunkSize", chunkSize);
                cmd.CommandType = CommandType.StoredProcedure;
               

                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {

                        DistributorList obj = new DistributorList();
                        if (!reader.IsDBNull("Customer"))
                        {
                            obj.Customer = reader.GetString(reader.GetOrdinal("Customer"));
                        }
                        if (!reader.IsDBNull("Name1"))
                        {
                            obj.Name1 = reader.GetString(reader.GetOrdinal("Name1"));
                        }
                        if (!reader.IsDBNull("SalesOffice"))
                        {
                            obj.SalesOffice = reader.GetString(reader.GetOrdinal("SalesOffice"));
                        }

                        obj.Status = reader.GetBoolean(reader.GetOrdinal("Status"));

                        list.Add(obj);
                    }

                }
                //return list;



            }
            
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            //var totalcount = (list);
            //return totalcount;
            return list;
        }
        public async Task<int> ExecuteDistributorNonQuery(SqlCommand cmd)
        {
            int iInsert = 0;
            try
            {
                OpenConnection();
                cmd.Connection = conn;
                iInsert = cmd.ExecuteNonQuery();
                //msg = "Payout has been freez successfully.";
            }
            catch (Exception ex)
            {
                iInsert = -1;
                ErrorLog("", ex.Message, ex.StackTrace);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            // msg = (string)cmd.Parameters["@RequestedId"].Value;

            return iInsert;
        }
        public async Task<List<ParentChildMappingList>> GetParentChildMapping(int chunkNumber, int chunkSize)
        {
            List<ParentChildMappingList> list = new List<ParentChildMappingList>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetParentChildMapping";
                int skipCount = (chunkNumber - 1) * chunkSize; // Calculate how many records to skip
                cmd.Parameters.AddWithValue("@Skip", skipCount);
                cmd.Parameters.AddWithValue("@ChunkSize", chunkSize);
                cmd.CommandType = CommandType.StoredProcedure;

                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ParentChildMappingList obj = new ParentChildMappingList();
                        if (!reader.IsDBNull("DealerName"))
                        {
                            obj.DealerName = reader.GetString(reader.GetOrdinal("DealerName"));
                        }
                        if (!reader.IsDBNull("GSTNo"))
                        {
                            obj.GSTNo = reader.GetString(reader.GetOrdinal("GSTNo"));
                        }
                        if (!reader.IsDBNull("TYPE"))
                        {
                            obj.TYPE = reader.GetString(reader.GetOrdinal("TYPE"));
                        }
                        if (!reader.IsDBNull("ParentId"))
                        {
                            obj.ParentId = reader.GetString(reader.GetOrdinal("ParentId"));
                        }
                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }
        public async Task<List<ApprovalMatrixNameWithUserList>> GetApprovalMatrixNameWithUser()
        {
            List<ApprovalMatrixNameWithUserList> list = new List<ApprovalMatrixNameWithUserList>();
            try
            {

                OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "usp_GetApprovalMatrixNameWithUser";
                cmd.CommandType = CommandType.StoredProcedure;

                await using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ApprovalMatrixNameWithUserList obj = new ApprovalMatrixNameWithUserList();
                        if (!reader.IsDBNull("MatrixId"))
                        {
                            obj.MatrixId = reader.GetString(reader.GetOrdinal("MatrixId"));
                        }
                        if (!reader.IsDBNull("MatrixName"))
                        {
                            obj.MatrixName = reader.GetString(reader.GetOrdinal("MatrixName"));
                        }
                        if (!reader.IsDBNull("Type"))
                        {
                            obj.Type = reader.GetString(reader.GetOrdinal("Type"));
                        }
                        if (!reader.IsDBNull("Level1"))
                        {
                            obj.Level1 = reader.GetString(reader.GetOrdinal("Level1"));
                        }
                        if (!reader.IsDBNull("Level2"))
                        {
                            obj.Level2 = reader.GetString(reader.GetOrdinal("Level2"));
                        }
                        if (!reader.IsDBNull("Level3"))
                        {
                            obj.Level3 = reader.GetString(reader.GetOrdinal("Level3"));
                        }
                        if (!reader.IsDBNull("Level4"))
                        {
                            obj.Level4 = reader.GetString(reader.GetOrdinal("Level4"));
                        }
                        if (!reader.IsDBNull("Level5"))
                        {
                            obj.Level5 = reader.GetString(reader.GetOrdinal("Level5"));
                        }
                        if (!reader.IsDBNull("Level6"))
                        {
                            obj.Level6 = reader.GetString(reader.GetOrdinal("Level6"));
                        }
                        if (!reader.IsDBNull("Level7"))
                        {
                            obj.Level7 = reader.GetString(reader.GetOrdinal("Level7"));
                        }
                        if (!reader.IsDBNull("Level8"))
                        {
                            obj.Level8 = reader.GetString(reader.GetOrdinal("Level8"));
                        }
                        if (!reader.IsDBNull("Level9"))
                        {
                            obj.Level9 = reader.GetString(reader.GetOrdinal("Level9"));
                        }
                        if (!reader.IsDBNull("Level10"))
                        {
                            obj.Level10 = reader.GetString(reader.GetOrdinal("Level10"));
                        }
                        list.Add(obj);
                    }

                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return list;
        }
        public async Task<int> UpdateApproverLevel(SqlCommand cmd)
        {
            int i = 0;
            string msg = string.Empty;
            try
            {
                OpenConnection();
                cmd.Connection = conn;
                i = Convert.ToInt16(cmd.ExecuteScalar());
                //msg = "Payout has been freez successfully.";
            }
            catch (Exception ex)
            {
                msg = "Error occured";
                ErrorLog("", ex.Message, ex.StackTrace);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return i;
        }
        public async Task<DataTable> FillPlantDataTable(SqlCommand cmd)
        {
            DataTable dt = new DataTable();
            try
            {
                OpenConnection();

                cmd.Connection = conn;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                CloseConnection();

            }
            catch (Exception ex)
            {
                ErrorLog("", ex.Message, ex.StackTrace.ToString());
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return dt;
        }
    }
}

