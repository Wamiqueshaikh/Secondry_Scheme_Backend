using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Age { get; set; }
        public int IsActive { get; set; }
    }
}
