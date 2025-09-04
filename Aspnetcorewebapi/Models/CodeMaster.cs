using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class CodeMaster
    {
        public string Code { get; set; } = null!;
        public string? WbsCode { get; set; }
        public string? Name { get; set; }
        public string? City { get; set; }
        public string? TaxId { get; set; }
        public string? CountryCode { get; set; }
        public string? ClientBy { get; set; }
        public string? ResourceBy { get; set; }
        public string? ParentAccount { get; set; }
        public string? ProjectBy { get; set; }
        public string? ReportGroup { get; set; }
        public string? BankId { get; set; }
        public decimal? DefaultTdsPercent { get; set; }
        public string? Country { get; set; }
        public int? StplExecutiveInternal { get; set; }
        public int? StplExecutiveExternal { get; set; }
        public string? Bank { get; set; }
        public int? BusinessPartner { get; set; }
        public int? Project { get; set; }
        public string? Resource { get; set; }
        public string? Transaction { get; set; }
        public string? Head1 { get; set; }
        public string? Head2 { get; set; }
        public string? Head3 { get; set; }
        public string? Head4 { get; set; }
        public string? Account { get; set; }
        public string? Plhead1 { get; set; }
        public string? Plhead2 { get; set; }
        public string? Plhead3 { get; set; }
        public string? Plhead4 { get; set; }
        public string? Bshead1 { get; set; }
        public string? Bshead2 { get; set; }
        public string? Bshead3 { get; set; }
        public string? Bshead4 { get; set; }
        public string? Report { get; set; }
        public string? ContactPerson { get; set; }
        public string? DocumentStatus { get; set; }
        public string? BudgetId { get; set; }
        public string? RemitToAccountNumber { get; set; }
        public string? RemitToIfscCode { get; set; }
        public string? RemitToName { get; set; }
        public string? Employee { get; set; }
        public string? Freelancer { get; set; }
        public string? Currency { get; set; }
        public string? PaymentTransaction { get; set; }
        public string? ErpCode { get; set; }
        public string? PayrollId { get; set; }
        public int? CvSourcer { get; set; }
        public string? Category1 { get; set; }
        public int? Active { get; set; }
        public string? EnteredBy { get; set; }
        public bool Asset { get; set; }
        public bool Vendor { get; set; }
        public string? Opsid { get; set; }
        public DateTime? EnteredDateTime { get; set; }
    }
}
