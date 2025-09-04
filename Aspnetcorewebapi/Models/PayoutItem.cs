using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class PayoutItem
    {
        public string? SchemeId { get; set; }
        public string? Customer { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Category { get; set; }
        public decimal? Point { get; set; }
        public int SecSaleInvId { get; set; }
        public string? SalesBranch { get; set; }
        public string? VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string DistributorCode { get; set; } = null!;
        public string? DistributorCodeSap { get; set; }
        public string? DistributorName { get; set; }
        public string? ItemCodeSap { get; set; }
        public double SaleQty { get; set; }
        public double? Amount { get; set; }
        public string? TransactionType { get; set; }
        public DateTime? CreatedOn { get; set; }
        public decimal? PointsSamebranch { get; set; }
        public decimal? PointsAllbranch { get; set; }
        public string? DealerBranch { get; set; }
        public decimal? QtnQty { get; set; }
        public decimal? QtnPoints { get; set; }
        public string? ItemGroup { get; set; }
        public decimal? PayoutSb { get; set; }
        public decimal? PayoutAb { get; set; }
        public decimal? PayoutamtSb { get; set; }
        public decimal? PayoutamtAb { get; set; }
        public string? SlabSb { get; set; }
        public string? SlabAb { get; set; }
        public string? BaGstin { get; set; }
        public string? Payoutid { get; set; }
        public int Sno { get; set; }
    }
}
