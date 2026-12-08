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

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("C:\\Users\\bartaadi\\Desktop\\json2\\json2\\konyvek.json");
            konyvek = JsonSerializer.Deserialize<Konyvtar>(jsonfile).konyvtar;
            dataGrid.ItemsSource = konyvek;
        }
        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            
        }

        private void torles(object sender, RoutedEventArgs e)
        {

        }

        private void modositas(object sender, RoutedEventArgs e)
        {

        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}