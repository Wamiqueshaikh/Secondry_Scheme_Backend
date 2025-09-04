namespace Aspnetcorewebapi.Models
{
    public class SalesInvoice
    {
        public int SecSaleInvID { get; set; }
        public string Voucher_Date { get; set; }
        public double Sale_Qty { get; set; }
        public double FOC_Qty { get; set; }
        public double Basic_Rate { get; set; }
        public double Amount { get; set; }
        public double Discount_Amount { get; set; }
        public double Amount_After_Discount { get; set; }
        public string Distributor_code { get; set; }
        
        public string Distributor_Code_SAP { get; set; }
        public string Distributor_name { get; set; }
        public string Distributor_gst { get; set; }
        public string BA_Code { get; set; }
        public string BA_Name { get; set; }
        public string BA_GSTIN { get; set; }
        public string Region { get; set; }
        public string Branch_Code { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Finish { get; set; }
        public string Item_Code { get; set; }

        public string Transaction_Type { get; set; }
        
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }



    }
}
