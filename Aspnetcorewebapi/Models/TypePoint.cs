using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TypePoint
    {
        public DateTime? ValidFromDate { get; set; }
        public DateTime? ValidToDate { get; set; }
        public string? Region { get; set; }
        public string? Branch { get; set; }
        public long? CustomerNumber { get; set; }
        public string? Category { get; set; }
        public string? SubCategory { get; set; }
        public string? Finish { get; set; }
        public string? MaterialNumber { get; set; }
        public int? Points { get; set; }
    }
}
