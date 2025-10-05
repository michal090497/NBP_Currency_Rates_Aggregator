using NBP_Currency_Rates_Aggregator.APIClients;
using NBP_Currency_Rates_Aggregator.DBContext;
using NBP_Currency_Rates_Aggregator.Models.DBModels;
using NBP_Currency_Rates_Aggregator.Models.NBPResponses;

namespace NBP_Currency_Rates_Aggregator.Services
{
    public class NBPCurrencyTableService
    {
        private readonly NBPAPIClient client;
        private readonly CurrenciesDBContext DBContext;
        public NBPCurrencyTableService(NBPAPIClient client, CurrenciesDBContext DBContext)
        {
            this.client = client;
            this.DBContext = DBContext;
        }

        public async Task<TableInfoWithTimestamp> TryGetLatestTableBData()
        {
            try
            {
                var record = DBContext.GetAllTableBRecords().OrderByDescending(x => x.CreatedAt).FirstOrDefault();
                if (record == null)
                {
                    await FetchAndSaveTableBDataAsync();
                    return DBContext.GetAllTableBRecords().OrderByDescending(x => x.CreatedAt).FirstOrDefault() ?? throw new NullReferenceException();
                }
                return record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public TableInfoWithTimestamp TryGetTableBDataForSpecificDate(string effectiveDate)
        {
            try
            {
                var record = DBContext.GetTableBDataByDate(effectiveDate);
                return record ?? throw new NullReferenceException();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<string> TryGetAvailableTableBDates()
        {
            try
            {
                var records = DBContext.GetAllTableBRecords().OrderByDescending(x => x.CreatedAt);
                var dates = records.Select(x => x.effectiveDate).ToList();
                return dates ?? throw new NullReferenceException();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task FetchAndSaveTableBDataAsync()
        {
            try
            {
                var tableInfo = await TryFetchTableBDataAsync() ?? throw new NullReferenceException();
                var currentData = DBContext.GetAllTableBRecords();
                
                if(!currentData.Any(x => x.effectiveDate == tableInfo.effectiveDate))
                {
                    var tableInfoWithTimestamp = new TableInfoWithTimestamp 
                    { 
                        CreatedAt = DateTime.UtcNow,
                        effectiveDate = tableInfo.effectiveDate,
                        no = tableInfo.no,
                        rates = tableInfo.rates,
                        table = tableInfo.table
                    };
                    DBContext.InsertTableBData(tableInfoWithTimestamp);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Błąd pobierania danych");
            }
        }
        private async Task<TableInfo> TryFetchTableBDataAsync()
        {
            var receivedData = await client.FetchTableBDataAsync<List<TableInfo>>();
            return receivedData.FirstOrDefault() ?? throw new NullReferenceException();
        }
    }
}
