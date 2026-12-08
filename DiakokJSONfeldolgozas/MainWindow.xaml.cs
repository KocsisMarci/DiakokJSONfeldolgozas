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
using System.IO;
using System.Text.Json;
namespace DiakokJSONfeldolgozas
{

    public class Diak {
      

        public Nev név { get; set; }

          public String telefonszám { get; set; }
          public String emailcím { get; set; }
          public int zsebpénz { get; set; }
          public String telefontípus { get; set; }


          public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefontípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefontípus = telefontípus;
        }

    };



    public class Nev { 
        public string keresztnév { get; set; }

        public string vezetéknév { get; set; }

      
        public Nev(string keresztnév, string vezetéknév) {
            this.keresztnév = keresztnév;
            this.vezetéknév = vezetéknév;
        }
    };


    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void feldolgozas(object sender, RoutedEventArgs e) {

            string jsonfile = File.ReadAllText("diakok.json");
            List<Diak> diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);
            dataGrid.ItemsSource = diakok;

        }
    }
}