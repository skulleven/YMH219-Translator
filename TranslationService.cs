using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Translator
{
    public class TranslationService
    {
        public async Task<string> Translate(HttpClient client, string text, string sourceLang, string targetLang)
        {
            var response = await client.GetAsync($"/get?q={Uri.EscapeDataString(text)}&langpair={sourceLang}|{targetLang}");
            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(jsonResponse);
                JsonElement root = doc.RootElement;
                return root.GetProperty("responseData").GetProperty("translatedText").GetString();
            }
            else
            {
                return response.StatusCode.ToString();
            }
        }
    }
}
