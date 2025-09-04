using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Tmppayout
    {
        public string? SchemeId { get; set; }
        public int SaleQty { get; set; }
        public int ReturnQty { get; set; }
        public int SpecialPriceQty { get; set; }
        public int Slab1 { get; set; }
        public int S1rsPerSlab { get; set; }
        public int? Slab2 { get; set; }
        public int? S2rsPerSlab { get; set; }
        public int? Slab3 { get; set; }
        public int? S3rsPerSlab { get; set; }
        public int? Slab4 { get; set; }
        public int? S4rsPerSlab { get; set; }
        public int? Slab5 { get; set; }
        public int? S5rsPerSlab { get; set; }
        public int? Slab6 { get; set; }
        public int? S6rsPerSlab { get; set; }
        public int? NetSheet2 { get; set; }
        public decimal? Point { get; set; }
    }
}
