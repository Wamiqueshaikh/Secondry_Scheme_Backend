using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class CategoryMapping
    {
        public string Category { get; set; } = null!;
        public string SubCategory { get; set; } = null!;
        public string? CategoryStatus { get; set; }
        public int Sno { get; set; }
    }
}
