using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class PartnerMaster
    {
        public string Code { get; set; } = null!;
        public string? PartnerName { get; set; }
        public string? ClientBy { get; set; }
        public string? ClientType { get; set; }
        public decimal? Tds { get; set; }
    }
}
