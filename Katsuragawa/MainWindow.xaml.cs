using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Speech.Synthesis;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Katsuragawa
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // The collection view source of the language selector.
            CollectionViewSource collectionViewSource = (CollectionViewSource)FindResource("SuperCollection");
            // The culture list.
            CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
            // The language names.
            ObservableCollection<string> langs = [];
            // The culture information.
            foreach (CultureInfo culture in cultures)
                langs.Add(culture.Name);
            collectionViewSource.Source = langs;

            HyperBtn.Click += HyperBtn_Click;
            LangBox.Loaded += LangBox_Loaded;
        }

        private void LangBox_Loaded(object sender, RoutedEventArgs e)
        {
            LangBox.SelectedItem = CultureInfo.CurrentCulture.Name;
        }

        private void HyperBtn_Click(object sender, RoutedEventArgs e)
        {
            // OS default speech synthesiser.
            SpeechSynthesizer synthesizer = new();

            // The culture information.
            CultureInfo cultureInfo = CultureInfo.GetCultureInfo((string)LangBox.SelectedItem);

            synthesizer.SelectVoiceByHints(
                VoiceGender.Female,
                VoiceAge.Teen,
                0,
                cultureInfo);

            if (Editor.Text is string text)
            {

                // The folder path
                string folder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);

                // The "Save File" dialog.
                SaveFileDialog saveFileDialog = new()
                {
                    Filter = "WAVE file|*.wav",
                    DefaultExt = ".wav",
                    DefaultDirectory = folder,
                    FileName = "tts.wav"
                };

                // Makes user select file.
                bool? result = saveFileDialog.ShowDialog();
                if (result == true)
                    using (Stream stream = saveFileDialog.OpenFile())
                    {
                        synthesizer.SetOutputToWaveStream(stream);

                        synthesizer.SpeakSsml(text);
                    }
                else
                    synthesizer.SpeakSsml(text);
            }
        }
    }
}