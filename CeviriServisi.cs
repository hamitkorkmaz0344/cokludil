using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CokluDilCeviri
{
    /// <summary>
    /// Çeviri işlemlerini yöneten servis sınıfı.
    /// Bu sınıf, harici çeviri API'leri ile entegrasyon için tasarlanmıştır.
    /// </summary>
    public class CeviriServisi
    {
        private readonly HttpClient httpClient;
        private readonly string apiKey; // API anahtarı buraya eklenebilir

        // Dil kodları eşleştirmesi
        private readonly Dictionary<string, string> dilKodlari = new Dictionary<string, string>
        {
            { "Türkçe", "tr" },
            { "İngilizce", "en" },
            { "Almanca", "de" },
            { "Fransızca", "fr" },
            { "İspanyolca", "es" },
            { "İtalyanca", "it" },
            { "Rusça", "ru" },
            { "Japonca", "ja" },
            { "Çince", "zh" },
            { "Arapça", "ar" }
        };

        public CeviriServisi()
        {
            httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);
            // API anahtarı buraya eklenebilir veya config dosyasından okunabilir
            apiKey = ""; // Kullanılacak API'nin anahtarı buraya eklenmeli
        }

        /// <summary>
        /// Metni belirtilen kaynak dilden hedef dile çevirir.
        /// </summary>
        /// <param name="metin">Çevrilecek metin</param>
        /// <param name="kaynakDil">Kaynak dil adı (örn: "Türkçe")</param>
        /// <param name="hedefDil">Hedef dil adı (örn: "İngilizce")</param>
        /// <returns>Çevrilmiş metin</returns>
        public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new ArgumentException("Çevrilecek metin boş olamaz.");
            }

            if (!dilKodlari.ContainsKey(kaynakDil) || !dilKodlari.ContainsKey(hedefDil))
            {
                throw new ArgumentException("Geçersiz dil seçimi.");
            }

            string kaynakDilKodu = dilKodlari[kaynakDil];
            string hedefDilKodu = dilKodlari[hedefDil];

            // Not: Bu örnekte basit bir simülasyon yapılıyor.
            // Gerçek bir API entegrasyonu için aşağıdaki yöntemlerden biri kullanılabilir:
            // 1. Google Translate API
            // 2. Microsoft Translator API
            // 3. DeepL API
            // 4. LibreTranslate (açık kaynak)

            // Şimdilik demo amaçlı basit bir çeviri simülasyonu
            return await SimuleCeviriAsync(metin, kaynakDil, hedefDil);
        }

        /// <summary>
        /// Demo amaçlı çeviri simülasyonu.
        /// Gerçek bir API entegrasyonu için bu metod değiştirilmelidir.
        /// </summary>
        private async Task<string> SimuleCeviriAsync(string metin, string kaynakDil, string hedefDil)
        {
            // Simülasyon için kısa bir gecikme
            await Task.Delay(500);

            // Basit bir simülasyon - gerçek çeviri yapmaz
            // Gerçek kullanım için aşağıdaki örnek API çağrılarından biri kullanılabilir
            
            return $"[{kaynakDil} -> {hedefDil}] {metin}\n\n" +
                   "Not: Bu bir simülasyon çevirisidir. Gerçek çeviri için bir API anahtarı eklenmelidir.\n" +
                   "Örnek API entegrasyonları için CeviriServisi.cs dosyasındaki yorumları inceleyiniz.";
        }

        /// <summary>
        /// Google Translate API kullanarak çeviri yapar (örnek - API anahtarı gerekli).
        /// </summary>
        private async Task<string> GoogleTranslateAsync(string metin, string kaynakDilKodu, string hedefDilKodu)
        {
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new InvalidOperationException("Google Translate API anahtarı bulunamadı.");
            }

            string url = $"https://translation.googleapis.com/language/translate/v2?key={apiKey}";
            var requestBody = new
            {
                q = metin,
                source = kaynakDilKodu,
                target = hedefDilKodu,
                format = "text"
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JObject.Parse(responseJson);
            
            return result["data"]["translations"][0]["translatedText"].ToString();
        }

        /// <summary>
        /// Microsoft Translator API kullanarak çeviri yapar (örnek - API anahtarı gerekli).
        /// </summary>
        private async Task<string> MicrosoftTranslateAsync(string metin, string kaynakDilKodu, string hedefDilKodu)
        {
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new InvalidOperationException("Microsoft Translator API anahtarı bulunamadı.");
            }

            string endpoint = "https://api.cognitive.microsofttranslator.com/translate";
            string route = $"?api-version=3.0&from={kaynakDilKodu}&to={hedefDilKodu}";
            string url = endpoint + route;

            httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", apiKey);
            httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Region", "your-region");

            var requestBody = new[]
            {
                new { Text = metin }
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JArray.Parse(responseJson);
            
            return result[0]["translations"][0]["text"].ToString();
        }

        /// <summary>
        /// Kaynakları temizler.
        /// </summary>
        public void Dispose()
        {
            httpClient?.Dispose();
        }
    }
}
