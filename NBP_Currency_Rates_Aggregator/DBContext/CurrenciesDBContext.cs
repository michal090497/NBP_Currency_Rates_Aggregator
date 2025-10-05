using LiteDB;
using NBP_Currency_Rates_Aggregator.Models.DBModels;

namespace NBP_Currency_Rates_Aggregator.DBContext
{
    public class CurrenciesDBContext
    {
        private readonly string _dbPath = Path.Combine(AppContext.BaseDirectory, "Currencies.db");
        public void InsertTableBData(TableInfoWithTimestamp tableInfo)
        {
            using var db = new LiteDatabase(_dbPath);
            var col = db.GetCollection<TableInfoWithTimestamp>("TableB");
            col.Insert(tableInfo);
        }

        public List<TableInfoWithTimestamp> GetAllTableBRecords()
        {
            using var db = new LiteDatabase(_dbPath);
            var col = db.GetCollection<TableInfoWithTimestamp>("TableB");
            return col.FindAll().ToList();
        }

        public TableInfoWithTimestamp? GetTableBDataByDate(string effectiveDate)
        {
            using var db = new LiteDatabase(_dbPath);
            var col = db.GetCollection<TableInfoWithTimestamp>("TableB");
            return col.Find(x => x.effectiveDate == effectiveDate).FirstOrDefault();
        }
    }
}
