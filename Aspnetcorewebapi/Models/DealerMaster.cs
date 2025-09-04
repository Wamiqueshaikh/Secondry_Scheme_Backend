using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class DealerMaster
    {
        public int Id { get; set; }
        public int? DealerCode { get; set; }
        public string? DealerName { get; set; }
    }
}
