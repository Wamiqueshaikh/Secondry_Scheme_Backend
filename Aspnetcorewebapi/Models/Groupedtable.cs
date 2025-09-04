using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Groupedtable
    {
        internal int? Status;

        public string? SchemeId { get; set; }
        public string? Customer { get; set; }
        public double? NetQty { get; set; }
        public double? NetAmount { get; set; }
        public decimal? PointsSamebranch { get; set; }
        public decimal? PointsAllbranch { get; set; }
        public decimal? QtnQty { get; set; }
        public decimal? QtnPoints { get; set; }
        public string? SlabachievedSb { get; set; }
        public string? SlabachievedAb { get; set; }
        public decimal? PayoutachievedSb { get; set; }
        public decimal? PayoutachievedAb { get; set; }
        public decimal? PayoutamountSb { get; set; }
        public decimal? PayoutamountAb { get; set; }
        public string? SchemeName { get; set; }
        public int? SchemeSequence { get; set; }
        public string? BaName { get; set; }
        public string? BranchCode { get; set; }
        public string? BaType { get; set; }
        public string? DealerType { get; set; }
        public string? BaRegion { get; set; }
    }
}
