using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TMenuRoleMapping
    {
        public int? MenuRoleId { get; set; }
        public int? MenuId { get; set; }
        public int? RoleId { get; set; }
    }
}
