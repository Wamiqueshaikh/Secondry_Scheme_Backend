namespace Aspnetcorewebapi.Models
{
    public class GeneratedPayout
    {
        public string PayOutCalculationId { get; set; }
        public string Region { get; set; }
        //public string  Branch_Office_Name { get; set; }
        public string Branch_Code { get; set; }
        //  public int  SecSaleInvID { get; set; }
        public string SchemeName { get; set; }
        public string SchemeId { get; set; }
        public decimal Point { get; set; }
        public string Unit { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Distributor_code { get; set; }
        public string Distributor_name { get; set; }
        public string Distributor_Code_SAP { get; set; }
        public string Distributor_gst { get; set; }
        public string BA_Code { get; set; }
        public string BA_Name { get; set; }
        public string BA_GSTIN { get; set; }
        //  public string Invoice_Created_Date { get; set; }
        // public string Created_Date { get; set; }
        
        // public string TransactionType { get; set; }
        public string Target_Achieved_After_State_Check { get; set; }
        public string Total_Sale_Qty { get; set; }
        public string Return_QTY { get; set; }
        public string Net_QTY { get; set; }

        public string Total_Sale_Amount { get; set; }
        public string Total_Return_Amount { get; set; }
        public string Net_Amount { get; set; }
        //public double Basic_Rate { get; set; }
        public string FOC_Qty { get; set; }
        public string Discount_Amount { get; set; }
        public string AmountAfterDiscount { get; set; }
        public string Target_Achieved { get; set; }
        public string Slab_Achieved { get; set; }
        public string Amount_For_Payout { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

    }
}
