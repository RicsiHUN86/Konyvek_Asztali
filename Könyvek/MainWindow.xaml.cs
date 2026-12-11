using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Könyvek
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        {
            var konyvekstring = File.ReadAllText("konyvek.json");
            konyvek = JsonSerializer.Deserialize<List<Konyv>>(konyvekstring);
            dataGrid.ItemsSource = konyvek;
        }
        private void kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            File.WriteAllText("konyvek.json", JsonSerializer.Serialize(konyvek, options));
        }
        private void Hozzáadás_Click(object sender, RoutedEventArgs e)
        {
            Konyv uj = new Konyv(cimTextBox.Text, szerzokTextBox.Text.Split(", ").ToList(),
                new Kiado(kiadoTextBox.Text, int.Parse(evTextBox.Text), orszagTextBox.Text),
                int.Parse(oldalszamTextBox.Text), kategoriakTextBox.Text.Split(", ").ToList(),
                int.Parse(arTextBox.Text), elkeszultCheckBox.IsChecked == true);
            konyvek.Add(uj);
            kiiras();
        }
        private void Törlés_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv k)
            {
                konyvek.Remove(k);
                kiiras();
            }
        }
    }
}
              