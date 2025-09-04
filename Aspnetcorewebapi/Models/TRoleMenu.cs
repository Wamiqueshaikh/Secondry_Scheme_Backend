using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TRoleMenu
    {
        public int? MenuRoleId { get; set; }
        public int? RoleId { get; set; }
        public int? MenuId { get; set; }
        public bool? Active { get; set; }
    }
}
