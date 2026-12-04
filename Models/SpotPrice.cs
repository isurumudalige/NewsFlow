namespace NewsFlow.Models
{
    public class SpotPrice
    {



        public string? Date { get; set; }

        public PriceEntry[]? SE1 { get; set; }

        public PriceEntry[]? SE2 { get; set; }

        public PriceEntry[]? SE3 { get; set; }

        public PriceEntry[]? SE4 { get; set; }

    }

    public class PriceEntry
    {

        public int hour { get; set; }

        public float price_eur { get; set; }

        public float price_sek { get; set; }

        public int kmeans { get; set; }

    }
}

//        public class SE2
//        {

//            public int hour { get; set; }

//            public float price_eur { get; set; }

//            public float price_sek { get; set; }

//            public int kmeans { get; set; }

//        }

//        public class SE3
//        {

//            public int hour { get; set; }

//            public float price_eur { get; set; }

//            public float price_sek { get; set; }

//            public int kmeans { get; set; }

//        }

//        public class SE4
//        {

//            public int hour { get; set; }

//            public float price_eur { get; set; }

//            public float price_sek { get; set; }

//            public int kmeans { get; set; }

//        }
    
//}
