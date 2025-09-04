namespace Aspnetcorewebapi.Models
{
    public class SchemeMasterUpdateDto
    {
        public int Id { get; set; }
        public string? SchemeName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Type { get; set; }
        public int? Region { get; set; }
        public int? Branch { get; set; }
        public string? Customer { get; set; }
        public int? Category { get; set; }
        public int? SubCategory { get; set; }
        public int? Finish { get; set; }
        public int? MaterialCode { get; set; }
        public string? Unit { get; set; }
        public int? Slab1Value1 { get; set; }
        public int? Slab1Value2 { get; set; }
        // ... add all other fields as needed

        public int? Status { get; set; }
        public string? ChangedBy { get; set; }
        public DateTime? ClosedOn { get; internal set; }
        public DateTime? CreatedOn { get; internal set; }
        public string? CreatedBy { get; internal set; }
        public DateTime? ChangedOn { get; internal set; }
        public string? ApprovedBy { get; internal set; }
        public DateTime? ApprovedOn { get; internal set; }
        public DateTime? RejectedOn { get; internal set; }
        public string? ClosedBy { get; internal set; }
        public string? RejectedBy { get; internal set; }
    }
}
