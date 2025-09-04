using System.Drawing;

namespace Aspnetcorewebapi.Models
{
    public class ConsolidateSalesDataSchemeWise
    {

        public string ConsolidateSummaryId { get; set; }
        public string SchemeId { get; set; }

        public string Finish { get; set; }

        public string Material { get; set; }

        public string Point            { get; set; }
        public string Unit             { get; set; }
        public string Type             { get; set; }
        public string Region { get; set; }
        public string BranchCode { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        
        public string BACode { get; set; }
       
        public string SchStartDate { get; set; }
        public string SchEndDate { get; set; }
        public string TotalSaleQty { get; set; }
        public string ReturnSaleQty { get; set; }
        public string TotalSaleNetQty { get; set; }
        public string TotalSaleAmount { get; set; }
        public string NetSaleAmount { get; set; }
        public string Customer { get; set; }
        public string DiscountAmount { get; set; }
        public string AmountAfterDiscount { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage  { get; set; }
        public string totRecords { get; set; }
    }
    
}
