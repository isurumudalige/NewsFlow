using System.Security.Cryptography.Xml;

namespace NewsFlow.Models
{
    public class NameDay
    {
        public List<DayInfo> dagar { get; set; } = new();
    }

    public class DayInfo
    {
        public List<string> namnsdag { get; set; } = new();
    }
}
