using System.ComponentModel.DataAnnotations;

namespace Aspnetcorewebapi.Models
{
    public class DealerUpdateBranchDealerType
    {
        [Key]
        public string? BA_GSTIN {  get; set; }
        public string? Dealer_Type { get; set; }
        public string? Branch_Code { get; set; }
    }
}
