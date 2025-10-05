namespace NBP_Currency_Rates_Aggregator.Models.NBPResponses
{
    public class TableInfo
    {
        public string table { get; set; } = string.Empty;
        public string no { get; set; } = string.Empty;
        public string effectiveDate { get; set; } = string.Empty;
        public List<CurrencyInfo> rates { get; set; } = new();
    }
}
