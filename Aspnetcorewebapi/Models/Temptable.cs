using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Temptable
    {
        public DateTime? CreatedOn { get; set; }
        public string? SchemeName { get; set; }
        public int? SchemeSequence { get; set; }
    }
}
