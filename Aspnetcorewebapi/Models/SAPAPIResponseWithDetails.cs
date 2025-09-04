using static System.Net.Mime.MediaTypeNames;

namespace Aspnetcorewebapi.Models
{
    public class SAPAPIResponseWithDetails
    {

         public string RequestedId { get; set;}
      
        public string PayoutId { get; set; }
       
        public string Customer { get; set; }
        public string ConditionAmount { get; set; }
       
        public string CNUniqueId { get; set; }
        public string CreditMemo { get; set; }
        public string CreditMemoInvoice { get; set; }
        public string Distributor_name { get; set; }
        public string Distributor_City { get; set; }
        public string BA_Code { get; set; }
        public string BA_Name { get; set; }
        public string SchemeId { get; set; }
        public string SchemeName { get; set; }
        public string BA_City { get; set; }
        public string BA_GSTIN { get; set; }
        public string SAPErrorType { get; set; }
        public string SAPErrorMessage { get; set; }
        public string CreatedON { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
       
        
    }
}
