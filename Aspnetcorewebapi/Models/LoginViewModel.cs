using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class LoginViewModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
