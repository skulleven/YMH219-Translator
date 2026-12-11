using System.Diagnostics;
using System.Text.Json;

namespace Translator
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient client = new()
        {
            BaseAddress = new Uri("https://api.mymemory.translated.net")
        };
        
        public Form1()
        {
            InitializeComponent();
            client.GetAsync("/get?q=Hello%20World!&langpair=en|it").ContinueWith((task) =>
            {
                var response = task.Result;
                if (response.IsSuccessStatusCode)
                {
                    response.Content.ReadAsStringAsync().ContinueWith((readTask) =>
                    {
                        var jsonResponse = readTask.Result;
                        using JsonDocument doc = JsonDocument.Parse(jsonResponse);
                        JsonElement root = doc.RootElement;
                        Debug.WriteLine(root.GetProperty("responseData").GetProperty("translatedText").GetString());
                    });
                }
            });
        }
    }
}
