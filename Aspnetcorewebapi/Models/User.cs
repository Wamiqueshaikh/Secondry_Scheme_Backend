using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string? Password { get; set; }
        public string? Role { get; set; }
        public string? EmployeeType { get; set; }
        public string? EmailId { get; set; }
        public string? Active { get; set; }
    }
}
