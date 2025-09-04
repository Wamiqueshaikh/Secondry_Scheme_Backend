namespace Aspnetcorewebapi.Models
{
    public class SalesPayout
    {

        public string SchSummaryId { get; set; }
        public string SecSaleInvID { get; set; }
        public string  PayOutCalculationId { get; set; }
        public string Region { get; set; }
        //public string  Branch_Office_Name { get; set; }
        public string Branch_Code { get; set; }
      //  public int  SecSaleInvID { get; set; }
        public string  SchemeName     { get; set; }
        public string SchemeId { get; set; }
        public decimal Point { get; set; }
        public string Unit { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }

        public string Finish { get; set; }
        public string Material { get; set; }


        public string Distributor_code { get; set; }
        public string Distributor_name { get; set; }
        public string Distributor_Code_SAP { get; set; } 
        public string Distributor_gst { get; set; }
        public string BA_Code { get; set; }
        public string BA_Name { get; set; }
        public string BA_GSTIN { get; set; }
        //  public string Invoice_Created_Date { get; set; }
        // public string Created_Date { get; set; }
        //public Int32   Slab1Value1    { get; set; }
        //public Int32 Slab1Value2    { get; set; }
        //public Int32 Slab2Value1    { get; set; }
        //public Int32 Slab2Value2    { get; set; }
        //public Int32 Slab3Value1 { get; set; }
        //public Int32 Slab3Value2    { get; set; }

        //public Int32 Slab4Value2    { get; set; }
        //public Int32 Slab5Value1    { get; set; }
        //public Int32 Slab5Value2    { get; set; }
        //public Int32 Slab6Value1    { get; set; }
        //public Int32 Slab6Value2    { get; set; }
        //public Int32 Slab7Value1    { get; set; }
        //public Int32 Slab7Value2    { get; set; }
        //public Int32 Slab8Value1    { get; set; }
        //public Int32 Slab4Value1    { get; set; }
        //public Int32 Slab8Value2    { get; set; }
        //public Int32 Slab9Value1    { get; set; }
        //public Int32 Slab9Value2    { get; set; }
        //public Int32 Slab10Value1   { get; set; }
        //public Int32 Slab10Value2   { get; set; }
        //public Int32 Slab11Value1   { get; set; }
        //public Int32 Slab11Value2   { get; set; }
        //public Int32 Slab12Value1   { get; set; }
        //public Int32 Slab12Value2   { get; set; }
        //public Int32 Slab13Value1   { get; set; }
        //public Int32 Slab13Value2   { get; set; }
        //public Int32 Slab14Value1   { get; set; }
        //public Int32 Slab14Value2   { get; set; }
        //public Int32 Slab15Value1   { get; set; }
        //public Int32 Slab15Value2 { get; set; }  sunil 2410
        // public string TransactionType { get; set; } 
        public string Target_Achieved_After_State_Check { get; set; }
        public string Payout_Amount_Same_Branch { get; set; }
        public string Total_Sale_Qty  { get; set; }
        public string Return_QTY { get; set; }
        public string Net_QTY { get; set; }
        public string NetComparisonQty { get; set; }
        public string NetComparisonAmount { get; set; }
        public string GrowthSalePercentage { get; set; }
        public string  SlabAchievedPercentage { get; set; }
        public string Total_Sale_Amount                  { get; set; }
        public string Total_Return_Amount { get; set; }
        public string Net_Amount { get; set; }
        public string Basic_Rate { get; set; }
        public string FOC_Qty { get; set; }
        public string Discount_Amount         { get; set; }
        public string AmountAfterDiscount { get; set; }
        public string Target_Achieved         { get; set; }
        public string Slab_Achieved           { get; set; }
        public string Amount_For_Payout       { get; set; }
        public string CreatedOn { get; set; }
        public string VoucherDate { get; set; }
        public string Slab1GrowthPercentage { get; set; }
        public string Slab2GrowthPercentage { get; set; }
        public string Slab3GrowthPercentage { get; set; }
        public string Slab4GrowthPercentage { get; set; }
        public string Slab5GrowthPercentage { get; set; }
        public string Slab6GrowthPercentage { get; set; }
        public string Slab7GrowthPercentage { get; set; }
        public string Slab8GrowthPercentage { get; set; }
        public string Slab9GrowthPercentage { get; set; }
        public string Slab10GrowthPercentage { get; set; }
        public string Slab11GrowthPercentage { get; set; }
        public string Slab12GrowthPercentage { get; set; }
        public string Slab13GrowthPercentage { get; set; }
        public string Slab14GrowthPercentage { get; set; }
        public string Slab15GrowthPercentage { get; set; }


        public string Qty { get; set; }
        public string Net_Amounts { get; set; }
        public string ItemBrndGrp { get; set; }
        public string TotalSalesPoints { get; set; }

        public string Amount_For_Payout_Qty_Wise { get; set; }
        public string Sale_Qty_Discounted { get; set; }

        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
       public string totRecords { get; set; }


    }
    
}
