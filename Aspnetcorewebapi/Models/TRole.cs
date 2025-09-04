using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TRole
    {
        public int? RoleId { get; set; }
        public string? Role { get; set; }
        public bool? Active { get; set; }
    }
}
