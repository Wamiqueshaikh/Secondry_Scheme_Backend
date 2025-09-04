using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class ProResMapping
    {
        public string ProjectCode { get; set; } = null!;
        public string? ProjectName { get; set; }
        public string Resource { get; set; } = null!;
        public int? Active { get; set; }
        public decimal? PerDayCost { get; set; }
        public decimal? PerDayBillableAmount { get; set; }
        public string? Vendor { get; set; }
        public string? StplYesNo { get; set; }
        public string? CaYesNo { get; set; }
        public string? EnteredBy { get; set; }
    }
}
