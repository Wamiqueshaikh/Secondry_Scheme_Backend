namespace Aspnetcorewebapi.Models
{
    public class ExcelSalesPayout
    {
        public string? SchSummaryId { get; set; }
        public string? SchemeId { get; set; }
        public string? SchemeName { get; set; }
        public string? BA_Name { get; set; }
        public string? BA_GSTIN { get; set; }
        public string? Distributor_name { get; set; }
        public string? Distributor_Code_SAP { get; set; }
        public string? Slab_Achieved { get; set; }
        public string? Target_Achieved { get; set; }
        public string? Amount_For_Payout { get; set; }
    }
}
