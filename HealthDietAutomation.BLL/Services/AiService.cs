using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace HealthDietAutomation.BLL.Services
{
    /// <summary>
    /// AI Service for diet and exercise recommendations
    /// Uses external API (OpenAI or similar)
    /// </summary>
    public class AiService
    {
        private readonly HttpClient _httpClient;
        private const string API_URL = "https://api.openai.com/v1/chat/completions";
        private string _apiKey;

        public AiService(string apiKey = "")
        {
            _httpClient = new HttpClient();
            _apiKey = apiKey;
            
            if (!string.IsNullOrEmpty(_apiKey))
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            }
        }

        /// <summary>
        /// Get diet recommendations based on user profile and meal history
        /// </summary>
        public async Task<string> GetDietRecommendation(string userProfile, string mealHistory)
        {
            try
            {
                var systemPrompt = "Sen bir beslenme uzmanýsýn. Kullanýcýlarýn saðlýklý beslenme alýþkanlýklarý geliþtirmesine yardýmcý oluyorsun.";
                var userPrompt = $"Kullanýcý Profili:\n{userProfile}\n\nSon Yemekler:\n{mealHistory}\n\nLütfen bu kullanýcý için diyet önerileri sun.";

                var response = await CallAiApi(systemPrompt, userPrompt);
                return response;
            }
            catch (Exception ex)
            {
                return $"AI önerisi alýnamadý: {ex.Message}\n\n[DEMO MODE]\nÖnerilen günlük kalori: 2000 kcal\n- Kahvaltý: Yulaf ezmesi + meyve\n- Öðle: Izgara tavuk + salata\n- Akþam: Balýk + sebze";
            }
        }

        /// <summary>
        /// Get exercise recommendations
        /// </summary>
        public async Task<string> GetExerciseRecommendation(string userProfile, string exerciseHistory)
        {
            try
            {
                var systemPrompt = "Sen bir fitness koçusun. Kullanýcýlarýn egzersiz programlarý oluþturmasýna yardýmcý oluyorsun.";
                var userPrompt = $"Kullanýcý Profili:\n{userProfile}\n\nSon Egzersizler:\n{exerciseHistory}\n\nLütfen bu kullanýcý için egzersiz önerileri sun.";

                var response = await CallAiApi(systemPrompt, userPrompt);
                return response;
            }
            catch (Exception ex)
            {
                return $"AI önerisi alýnamadý: {ex.Message}\n\n[DEMO MODE]\nHaftalýk Egzersiz Planý:\n- Pazartesi: 30 dk koþu\n- Çarþamba: 45 dk aðýrlýk\n- Cuma: 30 dk yüzme\n- Pazar: 60 dk yürüyüþ";
            }
        }

        /// <summary>
        /// Get personalized meal plan
        /// </summary>
        public async Task<string> GetMealPlan(string userProfile, int dailyCalories)
        {
            try
            {
                var systemPrompt = "Sen bir diyetisyensin. Kullanýcýlar için kiþiselleþtirilmiþ yemek planlarý oluþturuyorsun.";
                var userPrompt = $"Kullanýcý Profili:\n{userProfile}\n\nGünlük Hedef Kalori: {dailyCalories}\n\nLütfen 7 günlük detaylý yemek planý hazýrla.";

                var response = await CallAiApi(systemPrompt, userPrompt);
                return response;
            }
            catch (Exception ex)
            {
                return $"AI önerisi alýnamadý: {ex.Message}\n\n[DEMO MODE]\n7 Günlük Plan:\nGün 1:\n  Kahvaltý: Omlet + tam buðday ekmeði (350 kcal)\n  Öðle: Izgara tavuk + kinoa (500 kcal)\n  Akþam: Somon + brokoli (450 kcal)";
            }
        }

        /// <summary>
        /// Generic AI API call
        /// </summary>
        private async Task<string> CallAiApi(string systemMessage, string userMessage)
        {
            // If no API key, return demo response
            if (string.IsNullOrEmpty(_apiKey))
            {
                await Task.Delay(500); // Simulate API delay
                return "[DEMO MODE] AI API anahtarý yapýlandýrýlmadý. Gerçek öneriler için API anahtarý ekleyin.";
            }

            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new { role = "system", content = systemMessage },
                    new { role = "user", content = userMessage }
                },
                temperature = 0.7,
                max_tokens = 500
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(API_URL, content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(responseJson);
            
            return result.choices[0].message.content.ToString();
        }

        /// <summary>
        /// Set API key
        /// </summary>
        public void SetApiKey(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
        }
    }
}
