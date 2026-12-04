namespace NewsFlow.Models
{
    public class WeatherForecast
    {
        public int Id { get; set; }
        public string Summary { get; set; } =string.Empty;
        public string City { get; set; } = string.Empty;
        public string Lang { get; set; } = string.Empty;
        public int TemperatureC { get; set; }
        public int TemperatureF { get; set; }
        public int Humidity { get; set; }
        public int WindSpeed { get; set; }
        public DateTime Date { get; set; }
        public int UnixTime { get; set; }

        public string Description { get; set; } = string.Empty;
        public Icon? Icon { get; set; }
       



    }

    public class Icon
    {
        public string Url { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
