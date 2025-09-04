using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class RegionMaster
    {
        public string Id { get; set; } = null!;
        public string? RegionCode { get; set; }
        public string? RegionName { get; set; }
    }
}
