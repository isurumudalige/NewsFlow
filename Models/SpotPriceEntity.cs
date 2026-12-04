
using Azure;
using Azure.Data.Tables;

namespace NewsFlow.Models
{
    public class SpotPriceEntity: ITableEntity
    {
        public string PartitionKey { get; set; } = string.Empty;
        public string RowKey { get; set; } = string.Empty;
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public int hour {  get; set; }
        public double PriceEur {  get; set; }
        public double PriceSek {  get; set; }
        public int Kmeans { get; set; }
    }
}
