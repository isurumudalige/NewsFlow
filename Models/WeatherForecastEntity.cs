using Azure;
using Azure.Data.Tables;

namespace NewsFlow.Models
{
    public class WeatherForecastEntity : ITableEntity
    {
        // Required by Azure Table Storage
        public string PartitionKey { get; set; } = string.Empty;   // City
        public string RowKey { get; set; } = string.Empty;         // Unique timestamp
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        // Weather data fields
        public string Summary { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Lang { get; set; } = string.Empty;

        public int TemperatureC { get; set; }
        public int TemperatureF { get; set; }
        public int Humidity { get; set; }
        public int WindSpeed { get; set; }

        public DateTime Date { get; set; }
        public int UnixTime { get; set; }

        public string Description { get; set; } = string.Empty;

        // Flattened Icon object (Azure Tables cannot store nested objects)
        public string IconUrl { get; set; } = string.Empty;
        public string IconCode { get; set; } = string.Empty;
    }
}
