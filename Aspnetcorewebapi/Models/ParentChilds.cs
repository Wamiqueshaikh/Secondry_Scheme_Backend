using System.ComponentModel.DataAnnotations;

namespace Aspnetcorewebapi.Models
{
    public class ParentChilds
    {
        public string? DealerName { get; set; }
       
        public string? GSTNo { get; set; }
        public string? Type { get; set; }
        public string? ParentId { get; set; }
    }
}
