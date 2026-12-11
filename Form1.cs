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

        TranslationService service = new TranslationService();
        public Form1()
        {
            InitializeComponent();

        }
        private string GetLanguageCode(int index)
        {
            string returnValue = null;
            switch (index)
            {
                case 0:
                    returnValue = "de";
                    break;
                case 1:
                    returnValue = "fr";
                    break;
                case 2:
                    returnValue = "en";
                    break;
                case 3:
                    returnValue = "it";
                    break;
                case 4:
                    returnValue = "pl";
                    break;
                case 5:
                    returnValue = "tr";
                    break;
            }
            return returnValue;
        }

        private async void translateButton_Click(object sender, EventArgs e)
        {
            string sourceLangString = null;
            string translateLangString = null;
            if(sourceLang.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a source language.");
                return;
            }
            if (translateLang.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a target language.");
                return;
            }
            if(string.IsNullOrWhiteSpace(sourceTextBox.Text))
            {
                MessageBox.Show("Please enter text to translate.");
                return;
            }
            sourceLangString = GetLanguageCode(sourceLang.SelectedIndex);
            translateLangString = GetLanguageCode(translateLang.SelectedIndex);

            if (sourceLangString == null || translateLangString == null)
            {
                MessageBox.Show("An error occurred while processing the languages.");
                return;
            }
            
            string translatedText = await service.Translate(client, sourceTextBox.Text, sourceLangString, translateLangString);
            if (service.isSuccesful)
            {
                translatedTextBox.Text = translatedText;
                service.isSuccesful = false;
            }
            else
            {
                MessageBox.Show("Bağlantıda sorun yaşandı. Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
