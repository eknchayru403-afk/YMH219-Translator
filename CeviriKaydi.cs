namespace YMH219_Translator
{
    public class CeviriKaydi
    {
        public DateTime Zaman { get; set; } = DateTime.Now;
        public string KaynakDil { get; set; } = string.Empty;
        public string HedefDil { get; set; } = string.Empty;
        public string KaynakMetin { get; set; } = string.Empty;
        public string CevrilenMetin { get; set; } = string.Empty;

        public string SaatBilgisi => Zaman.ToString("HH:mm:ss");
        public string Yon => $"{KaynakDil} → {HedefDil}";
    }
}