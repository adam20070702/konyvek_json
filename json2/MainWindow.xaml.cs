using System.IO.Packaging;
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

namespace json2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public class Konyv { 
    public string cim { get; set; }
        public string szerzok { get; set; }
        public Kiado kiado { get; set; }

    }
    public class Kiado { 
    public string nev { get; set; }
        public string kiadas_ev { get; set; }
        public string orszag { get; set; }

        public override string ToString()
        {
            return nev + " " + kiadas_ev + " " + orszag;
        }
    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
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
    }
}