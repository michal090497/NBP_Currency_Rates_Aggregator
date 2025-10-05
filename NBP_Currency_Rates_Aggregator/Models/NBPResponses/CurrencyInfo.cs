namespace NBP_Currency_Rates_Aggregator.Models.NBPResponses
{
    public class CurrencyInfo
    {
        public string currency { get; set; } = string.Empty;
        public string code { get; set; } = string.Empty;
        public double mid { get; set; }
    }
}
