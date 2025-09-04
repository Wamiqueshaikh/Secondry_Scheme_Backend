using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Distributor
    {
        public int Id { get; set; }
        public int? DistributorCode { get; set; }
        public string? DistributorName { get; set; }
    }
}
