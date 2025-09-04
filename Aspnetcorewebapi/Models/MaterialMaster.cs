using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class MaterialMaster
    {
        public int Id { get; set; }
        public int? MaterialCode { get; set; }
        public string? MaterialName { get; set; }
    }
}
