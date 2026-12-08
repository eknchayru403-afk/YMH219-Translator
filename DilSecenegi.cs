namespace YMH219_Translator
{
    public class DilSecenegi
    {
        public string Ad { get; set; } = string.Empty;
        public string Kod { get; set; } = string.Empty;

        public override string ToString() => $"{Ad} ({Kod})";

        public static List<DilSecenegi> VarsayilanDiller() => new()
        {
            new DilSecenegi { Ad = "Türkçe", Kod = "tr" },
            new DilSecenegi { Ad = "İngilizce", Kod = "en" },
            new DilSecenegi { Ad = "Almanca", Kod = "de" },
            new DilSecenegi { Ad = "Fransızca", Kod = "fr" },
            new DilSecenegi { Ad = "İspanyolca", Kod = "es" },
            new DilSecenegi { Ad = "İtalyanca", Kod = "it" },
            new DilSecenegi { Ad = "Rusça", Kod = "ru" },
            new DilSecenegi { Ad = "Arapça", Kod = "ar" }
        };
    }
}