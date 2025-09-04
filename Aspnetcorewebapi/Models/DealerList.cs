using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class DealerList
    {
        public string? BaGstin { get; set; }
        public string? BaName { get; set; }
        public string? BranchCode { get; set; }
        public string? BaType { get; set; }
        public string? DealerType { get; set; }
        public string? BaRegion { get; set; }
        public int Sno { get; set; }
    }
}
