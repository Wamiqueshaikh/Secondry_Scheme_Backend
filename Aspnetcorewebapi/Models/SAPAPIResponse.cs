namespace Aspnetcorewebapi.Models
{
    public class SAPAPIResponse
    {
        public string  PayoutId { get; set; }
        public string CreditMemo { get; set; }
        public string CreditMemoInvoice { get; set; }
        public string ErrorType { get; set; }
        public string ErrorMessage { get; set; }
    }
}
