using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class BaType
    {
        public int Id { get; set; }
        public int? BaTypeCode { get; set; }
        public string? BaTypeName { get; set; }
    }
}
