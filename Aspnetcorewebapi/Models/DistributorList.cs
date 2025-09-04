using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class DistributorList
    {
        public string Customer { get; set; } = null!;
        public string Name1 { get; set; } = null!;
        public bool? Status { get; set; }
        //public int? Status { get; set; }
        public string? SalesOffice { get; set; }

       // public int? TotalCount { get; set; }
    }
}
