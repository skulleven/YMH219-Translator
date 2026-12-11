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
            /*
            Almanca
            Fransızca
            İngilizce
            İtalyanca
            Lehçe
            Türkçe
            */
            switch (sourceLang.SelectedIndex)
            {
                case 0:
                    sourceLangString = "de";
                    break;
                case 1:
                    sourceLangString = "fr";
                    break;
                case 2:
                    sourceLangString = "en";
                    break;
                case 3:
                    sourceLangString = "it";
                    break;
                case 4:
                    sourceLangString = "pl";
                    break;
                case 5:
                    sourceLangString = "tr";
                    break;
            }
            switch (translateLang.SelectedIndex)
            {
                case 0:
                    translateLangString = "de";
                    break;
                case 1:
                    translateLangString = "fr";
                    break;
                case 2:
                    translateLangString = "en";
                    break;
                case 3:
                    translateLangString = "it";
                    break;
                case 4:
                    translateLangString = "pl";
                    break;
                case 5:
                    translateLangString = "tr";
                    break;
            }
            if (sourceLangString == null || translateLangString == null)
            {
                MessageBox.Show("An error occurred while processing the languages.");
                return;
            }
            string translatedText = await service.Translate(client, sourceTextBox.Text, sourceLangString, translateLangString);
            translatedTextBox.Text = translatedText;

        }
    }
}
