using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TUserRoleMapping
    {
        public int UserRoleId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}
