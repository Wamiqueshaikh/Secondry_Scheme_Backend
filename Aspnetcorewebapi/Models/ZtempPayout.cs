using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class ZtempPayout
    {
        public string? Pytempid { get; set; }
        public string? SchemeId { get; set; }
        public string? SchemeName { get; set; }
        public string? SchemeType { get; set; }
        public string? Unit { get; set; }
        public decimal? Point { get; set; }
        public string? Region { get; set; }
        public string? BranchCode { get; set; }
        public string? BaCode { get; set; }
        public string? BaState { get; set; }
        public string? ItemCodeSap { get; set; }
        public string? ItemGroup { get; set; }
        public string? ItemCatg { get; set; }
        public string? Finish { get; set; }
        public string? BrandGroup { get; set; }
        public string? DistributorGst { get; set; }
        public string? DistributorState { get; set; }
        public double? SaleQty { get; set; }
        public double? AmountAfterDiscount { get; set; }
        public double? TargetAchievedBeforeStateCheck { get; set; }
        public double? TargetAchievedAfterStateCheck { get; set; }
        public int? StateCheckIndicator { get; set; }
        public string? SlabAchievedBeforeStateCheck { get; set; }
        public int? SlabPayoutAchieved1 { get; set; }
        public string? SlabAchievedAfterStateCheck { get; set; }
        public int? SlabPayoutAchieved2 { get; set; }
        public double? CalculatedPayout1 { get; set; }
        public double? CalculatedPayout2 { get; set; }
    }
}
