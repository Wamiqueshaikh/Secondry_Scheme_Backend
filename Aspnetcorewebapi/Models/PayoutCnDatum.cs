using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class PayoutCnDatum
    {
        public string Payoutid { get; set; } = null!;
        public string? Schemeid { get; set; }
        public string? SchemeName { get; set; }
        public string? PayoutType { get; set; }
        public string SalesOrg { get; set; } = null!;
        public string DistChannel { get; set; } = null!;
        public string Division { get; set; } = null!;
        public string? Customer { get; set; }
        public string Plant { get; set; } = null!;
        public string? ItemGroup { get; set; }
        public string DistributorCodeSap { get; set; } = null!;
        public decimal? TotalSaleQty { get; set; }
        public decimal? Payoutamt { get; set; }
        public string? ItemCodeSap { get; set; }
        public string? BaGstin { get; set; }
        public string? HeaderText { get; set; }
        public int? LineItem { get; set; }
        public decimal? ConditionAmount { get; set; }
        public int Sno { get; set; }
    }
}
