using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using SmartAgri.Entities;

namespace SmartAgri.Business
{
    public class GeminiAiService
    {
        private readonly string _apiKey;
        private static readonly HttpClient _httpClient = new HttpClient();

        public GeminiAiService()
        {
            _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty;
        }

        public async Task<string> GetGreenhouseAdviceAsync(Greenhouse greenhouse)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return GetOfflineAgronomicFallback(greenhouse, "API anahtarı tanımlı değil");
            }

            string prompt = $"Sen uzman bir akıllı tarım ve ziraat mühendisisin. " +
                            $"Aşağıdaki sera bilgilerine göre kısa, maddeli ve uygulanabilir bakım, iklimlendirme ve bitki yetiştirme önerileri ver:\n" +
                            $"- Sera Adı: {greenhouse.Name}\n" +
                            $"- Konum: {greenhouse.Location}\n" +
                            $"- Hedef Sıcaklık: {greenhouse.TargetTemperature} °C\n" +
                            $"Yanıtı sade bir metin olarak, maksimum 4-5 kısa madde halinde ver.";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt}
                        }
                    }
                }
            };

            string jsonRequest = JsonSerializer.Serialize(requestBody);

            // 1. KATMAN: Çoklu Model Geçişi (Birincil model yoğun ise yedek modellere geçer)
            string[] models = { "gemini-3.8-flash", "gemini-3.8-flash-lite", "gemini-3.8-pro" };

            foreach (var model in models)
            {
                try
                {
                    using var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                    string url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={_apiKey}";

                    HttpResponseMessage response = await _httpClient.PostAsync(url, content);
                    string jsonResponse = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        using JsonDocument doc = JsonDocument.Parse(jsonResponse);
                        string? aiText = doc.RootElement
                                        .GetProperty("candidates")[0]
                                        .GetProperty("content")
                                        .GetProperty("parts")[0]
                                        .GetProperty("text")
                                        .GetString();

                        if (string.IsNullOrWhiteSpace(aiText))
                        {
                            return $"[Kaynak: Google Gemini ({model})]\n\n{aiText}";
                        }
                    }

                    // Sunucu yoğunluğu (503) veya kota (429) varsa sonraki yedek model denenir
                    if (response.StatusCode == HttpStatusCode.ServiceUnavailable ||    
                        response.StatusCode == HttpStatusCode.TooManyRequests) 
                    {
                        continue;
                    }
                }
                catch
                {
                    // Ağ bağlantısı hatası durumunda sonraki modeli veya yerel analizi dener
                    continue;
                }
            }

            // 2. KATMAN: Tüm bulut modelleri geçici olarak erişilemezse yerel kural tabanlı motor devreye girer
            return GetOfflineAgronomicFallback(greenhouse, "Bulut sunucuları geçici olarak yoğun");
        }

        private string GetOfflineAgronomicFallback(Greenhouse greenhouse, string reason)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"[Yerel Ziraat Analiz Motoru - {reason}]");
            sb.AppendLine($"Sera: {greenhouse.Name} ({greenhouse.Location})");
            sb.AppendLine();

            if (greenhouse.TargetTemperature < 18)
            {
                sb.AppendLine("• Düşük Sıcaklık Uyarısı: Hedef sıcaklık 18°C altında. Gece don riskine karşı ısı perdelerini kapalı tutun ve kök bölgesi ısıtmasını kontrol edin.");
                sb.AppendLine("• Sulama: Buharlaşma düşük olacağından sulama sıklığını azaltın, sabah saatlerini tercih edin.");
            }

            else if (greenhouse.TargetTemperature <= 26)
            {
                sb.AppendLine("• İdeal İklim Koşulu: Hedef sıcaklık birçok sera bitkisi (domates, biber, salatalık) için optimum aralıktadır.");
                sb.AppendLine("• Nem ve Havalandırma: Bağıl nemi %65-%75 bandında tutmak için öğle saatlerinde çatı havalandırmasını kademeli açın.");
            }

            else
            {
                sb.AppendLine("• Yüksek Sıcaklık Uyarısı: 26°C üzeri hedef sıcaklıklarda bitkilerde stres ve çiçek dökülmesi görülebilir.");
                sb.AppendLine("• Soğutma: Gölgeleme filelerini devreye alın, sisleme (fogging) sistemini çalıştırın ve damla sulama periyodunu artırın.");
            }

            sb.AppendLine($"• Bölgesel Not: {greenhouse.Location} bölgesi için günlük dış ortam sıcaklık farklarını takip ederek otomasyon eşiklerini güncelleyin.");
            return sb.ToString();
        }
    }
}
