using System.IO.Packaging;
using System.Text;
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
using System.IO;
using System.Text.Encodings.Web;

namespace json2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public class Konyvtar
    {
        public List<Konyv> konyvtar { get; set; }
    }
    public class Kiado
    {
        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }

        public override string ToString()
        {
            return nev + " " + kiadas_ev + " " + orszag;
        }
        public Kiado() { }
        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }
    }

    public class Konyv
    {
        public string cim { get; set; }
        public List<string> szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public List<string> kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }
        public Konyv() { }
        public Konyv(string cim, List<string> szerzok, Kiado kiado, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }
    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        List<Konyv> konyvek = new List<Konyv>();

        private void frissites()
        {
            dataGrid.ItemsSource = konyvek.Select(k => new
            {
                k.cim,
                szerzok = string.Join(", ", k.szerzok),
                kiado = k.kiado.nev,
                kiadas_ev = k.kiado.kiadas_ev,
                orszag = k.kiado.orszag,
                k.oldalszam,
                kategoriak = string.Join(", ", k.kategoriak),
                k.ar,
                k.elkeszult
            }).ToList();
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("C:\\Users\\bartaadi\\Desktop\\json2\\json2\\konyvek.json");
            konyvek = JsonSerializer.Deserialize<Konyvtar>(jsonfile).konyvtar;
            frissites();
        }
        private void jsonkiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            Konyvtar k = new Konyvtar();
            k.konyvtar = konyvek;
            string fajlba = JsonSerializer.Serialize<Konyvtar>(k, options);
            File.WriteAllText("konyvek.json", fajlba);
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Kiado kiado = new Kiado(kiadonev.Text, int.Parse(kiadasve.Text), orszag.Text);
                List<string> szerzoLista = szerzok.Text.Split(',').Select(x => x.Trim()).ToList();
                List<string> kategoriaLista = kategoriak.Text.Split(',').Select(x => x.Trim()).ToList();
                Konyv ujkonyv = new Konyv(cim.Text, szerzoLista, kiado, int.Parse(oldalszam.Text), kategoriaLista, int.Parse(ar.Text), elkeszult.IsChecked == true);
                konyvek.Add(ujkonyv);
                frissites();
                jsonkiiras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedIndex >= 0)
            {
                konyvek.RemoveAt(dataGrid.SelectedIndex);
                frissites();
                jsonkiiras();
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedIndex >= 0)
            {
                try
                {
                    Konyv k = konyvek[dataGrid.SelectedIndex];
                    k.cim = cim.Text;
                    k.szerzok = szerzok.Text.Split(',').Select(x => x.Trim()).ToList();
                    k.kiado.nev = kiadonev.Text;
                    k.kiado.kiadas_ev = int.Parse(kiadasve.Text);
                    k.kiado.orszag = orszag.Text;
                    k.oldalszam = int.Parse(oldalszam.Text);
                    k.kategoriak = kategoriak.Text.Split(',').Select(x => x.Trim()).ToList();
                    k.ar = int.Parse(ar.Text);
                    k.elkeszult = elkeszult.IsChecked == true;

                    frissites();
                    jsonkiiras();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedIndex >= 0)
            {
                Konyv k = konyvek[dataGrid.SelectedIndex];
                cim.Text = k.cim;
                szerzok.Text = string.Join(", ", k.szerzok);
                kiadonev.Text = k.kiado.nev;
                kiadasve.Text = k.kiado.kiadas_ev.ToString();
                orszag.Text = k.kiado.orszag;
                oldalszam.Text = k.oldalszam.ToString();
                kategoriak.Text = string.Join(", ", k.kategoriak);
                ar.Text = k.ar.ToString();
                elkeszult.IsChecked = k.elkeszult;
            }
        }
    }
}