using System.Net.Http;
using System.Text.Json;

namespace YMH219_Translator
{
    public class CeviriServisi : IDisposable
    {
        private readonly HttpClient _httpClient;

        public CeviriServisi()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
        }

        public async Task<string> CevirAsync(string metin, string kaynakKod, string hedefKod)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen çevrilecek bir metin girin.");

            if (string.Equals(kaynakKod, hedefKod, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Kaynak dil ile hedef dil aynı olamaz. Lütfen farklı bir hedef dil seçin.");

            string encodedText = Uri.EscapeDataString(metin.Trim());
            string url = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={kaynakKod}|{hedefKod}";

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync(url);
            }
            catch (HttpRequestException)
            {
                throw new InvalidOperationException(
                    "İnternet bağlantısı kurulamadı veya çeviri sunucusuna erişilemiyor. Lütfen ağ bağlantınızı kontrol edin.");
            }
            catch (TaskCanceledException)
            {
                throw new TimeoutException(
                    "Çeviri servisi zaman aşımına uğradı. Lütfen bağlantınızı kontrol edip tekrar deneyin.");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Çeviri API hatası oluştu (HTTP {(int)response.StatusCode}).");
            }

            string jsonIcerik = await response.Content.ReadAsStringAsync();

            using JsonDocument doc = JsonDocument.Parse(jsonIcerik);
            JsonElement root = doc.RootElement;

            if (root.TryGetProperty("responseStatus", out JsonElement statusProp))
            {
                int status = statusProp.ValueKind == JsonValueKind.Number
                    ? statusProp.GetInt32()
                    : int.TryParse(statusProp.GetString(), out int parsed) ? parsed : 200;

                if (status != 200)
                {
                    string detay = root.TryGetProperty("responseDetails", out JsonElement detProp)
                        ? detProp.GetString() ?? "Bilinmeyen servis hatası"
                        : "Çeviri servisi isteği reddetti.";
                    throw new InvalidOperationException($"API Uyarısı: {detay}");
                }
            }

            if (root.TryGetProperty("responseData", out JsonElement responseData) &&
                responseData.TryGetProperty("translatedText", out JsonElement translatedProp))
            {
                string? sonuc = translatedProp.GetString();
                if (!string.IsNullOrWhiteSpace(sonuc))
                    return Uri.UnescapeDataString(sonuc);
            }

            throw new JsonException("API yanıtından çeviri metni çözümlenemedi.");
        }

        public void GecmisiDosyayaKaydet(IEnumerable<CeviriKaydi> kayitlar, string dosyaYolu)
        {
            var liste = kayitlar.ToList();
            if (liste.Count == 0)
                throw new InvalidOperationException("Kaydedilecek çeviri geçmişi bulunmuyor.");

            var satirlar = new List<string>
            {
                "=================================================================",
                "YMH 219 - ÇOK DİLLİ SÖZLÜK VE ÇEVİRİ UYGULAMASI GEÇMİŞ RAPORU",
                $"Oluşturulma Tarihi : {DateTime.Now:dd.MM.yyyy HH:mm:ss}",
                $"Toplam Çeviri      : {liste.Count}",
                "=================================================================",
                ""
            };

            foreach (var k in liste)
            {
                satirlar.Add($"[{k.SaatBilgisi}] {k.Yon}");
                satirlar.Add($"  Kaynak  : {k.KaynakMetin}");
                satirlar.Add($"  Çeviri  : {k.CevrilenMetin}");
                satirlar.Add("-----------------------------------------------------------------");
            }

            File.WriteAllLines(dosyaYolu, satirlar);
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}