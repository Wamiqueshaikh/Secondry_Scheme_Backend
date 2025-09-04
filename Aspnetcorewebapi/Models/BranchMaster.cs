using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Branchmaster
    {
        public byte Id { get; set; }
        public string? BranchCode { get; set; }
        public string BranchName { get; set; } = null!;
        public byte? RegionId { get; set; }
        public string RegionCode { get; set; } = null!;
        public string RegionName { get; set; } = null!;
        public short SalesOffice { get; set; }
        public short Plant { get; set; }
    }
}
