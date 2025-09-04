namespace Aspnetcorewebapi.Models
{
    public class SalesPayoutForApproval
    {
        public long? SalesPayoutCalculationId { get; set; }

        public string? SchSummaryId { get; set; }

        public string? Region { get; set; }

        public string? Branch_Code { get; set; }

        public string? SchemeId { get; set; }

        public string? SchemeName { get; set; }

        public string?   Unit { get; set; }

        public decimal? Point { get; set; }

        public string? Type { get; set; }

        public string? Category { get; set; }

        public string? SubCategory { get; set; }

        public string? Finish { get; set; }

        public string? MaterialCode { get; set; }

        public string? Distributor_code { get; set; }

        public string? Distributor_name { get; set; }

        public string? Distributor_Code_SAP { get; set; }

        public string? Distributor_gst { get; set; }

        public string? BA_Code { get; set; }

        public string? BA_Name { get; set; }

        public string? BA_GSTIN { get; set; }

        public bool? GeneratePayout { get; set; }

        public string? PayOutCalculationId { get; set; }

        public DateTime?  CreatedOn { get; set; }

        public bool? CreateRequest { get; set; }

        public string? Distributor_Exception { get; set; }

        public int? ComparisonQty { get; set; }

        public int? MatchBranchCode { get; set; }

        public string? Qty { get; set; }

        public string? Net_Amounts { get; set; }

        public string? ItemBrandGrp { get; set; }

        public DateTime? LockedOn { get; set; }

        public string? Created_By { get; set; }

        public DateTime? Created_Date { get; set; }

        public string? Approver_Id { get; set; }

        public string? Approver_Level { get; set; }

        public string? Approver_Status { get; set; }

        public DateTime? Approver_Date { get; set; }

        // Slabs information
        public int?  Slab1Value1 { get; set; }
        public int? Slab1Value2 { get; set; }
        public string? Slab1GrowthPercentage { get; set; }
        public int? Slab2Value1 { get; set; }
        public int? Slab2Value2 { get; set; }
        public string? Slab2GrowthPercentage { get; set; }
        public int? Slab3Value1 { get; set; }
        public int? Slab3Value2 { get; set; }
        public string? Slab3GrowthPercentage { get; set; }
        public int? Slab4Value1 { get; set; }
        public int? Slab4Value2 { get; set; }
        public string? Slab4GrowthPercentage { get; set; }
        public int? Slab5Value1 { get; set; }
        public int? Slab5Value2 { get; set; }
        public string? Slab5GrowthPercentage { get; set; }
        public int? Slab6Value1 { get; set; }
        public int? Slab6Value2 { get; set; }
        public string? Slab6GrowthPercentage { get; set; }
        public int? Slab7Value1 { get; set; }
        public int? Slab7Value2 { get; set; }
        public string? Slab7GrowthPercentage { get; set; }
        public int? Slab8Value1 { get; set; }
        public int? Slab8Value2 { get; set; }
        public string? Slab8GrowthPercentage { get; set; }
        public int? Slab9Value1 { get; set; }
        public int? Slab9Value2 { get; set; }
        public string? Slab9GrowthPercentage { get; set; }
        public int? Slab10Value1 { get; set; }
        public int? Slab10Value2 { get; set; }
        public string? Slab10GrowthPercentage { get; set; }
        public int? Slab11Value1 { get; set; }
        public int? Slab11Value2 { get; set; }
        public string? Slab11GrowthPercentage { get; set; }
        public int? Slab12Value1 { get; set; }
        public int? Slab12Value2 { get; set; }
        public string? Slab12GrowthPercentage { get; set; }
        public int? Slab13Value1 { get; set; }
        public int? Slab13Value2 { get; set; }
        public string? Slab13GrowthPercentage { get; set; }
        public int? Slab14Value1 { get; set; }
        public int? Slab14Value2 { get; set; }
        public string? Slab14GrowthPercentage { get; set; }
        public int? Slab15Value1 { get; set; }
        public int? Slab15Value2 { get; set; }
        public string? Slab15GrowthPercentage { get; set; }

        // Additional sales and returns information
        public string? Tot_Sale_Qty { get; set; }
        public string? Sale_Qty { get; set; }
        public string? Sales_Amount { get; set; }
        public string? Returns_QTY { get; set; }
        public string? Return_Amount { get; set; }
        public string? FOC_Qty { get; set; }
        public string? Amount { get; set; }
        public string? Discount_Amount { get; set; }
        public string? Amount_After_Discount { get; set; }
        public string? Target_Achieved { get; set; }
        public string? Slab_Achieved { get; set; }
        public string? Amount_For_Payout { get; set; }
    }
}
