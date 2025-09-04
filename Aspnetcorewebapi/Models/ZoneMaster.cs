using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class ZoneMaster
    {
        public int Id { get; set; }
        public int? Zone { get; set; }
        public string? ZoneName { get; set; }
    }
}
