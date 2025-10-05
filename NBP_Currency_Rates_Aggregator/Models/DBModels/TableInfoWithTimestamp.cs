using NBP_Currency_Rates_Aggregator.Models.NBPResponses;

namespace NBP_Currency_Rates_Aggregator.Models.DBModels
{
    public class TableInfoWithTimestamp : TableInfo
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
