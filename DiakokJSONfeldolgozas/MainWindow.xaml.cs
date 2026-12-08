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
using System.Text.Encodings.Web;
namespace DiakokJSONfeldolgozas
{

    public class Diak {
      

        public Nev név { get; set; }

          public String telefonszám { get; set; }
          public String emailcím { get; set; }
          public int zsebpénz { get; set; }
          public String telefonTípus { get; set; }


          public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefonTípus;
        }

    };



    public class Nev { 
        public string keresztnév { get; set; }

        public string vezetéknév { get; set; }

      
        public Nev(string keresztnév, string vezetéknév) {
            this.keresztnév = keresztnév;
            this.vezetéknév = vezetéknév;
        }

        public override string ToString()
        {
            return vezetéknév + " " + keresztnév;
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
        List<Diak> diakok;

        private void feldolgozas(object sender, RoutedEventArgs e) {
 
            string jsonfile = File.ReadAllText("diakok.json");
            diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);

            dataGrid.ItemsSource = diakok;

        }

        private void hozzaadas(object sender, RoutedEventArgs e) {

            try
            {
                Nev nev = new Nev(keresztnev.Text, vezeteknev.Text);
                Diak ujDiak = new Diak(nev, telefonszam.Text, email.Text, int.Parse(zsebpenz.Text), telefontipus.SelectedValue.ToString());

                diakok.Add(ujDiak);

                dataGrid.Items.Refresh();


                jsonKiiras();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }


        private void jsonKiiras() {

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok);

            File.WriteAllText("diakok.json", fajlba);
        }


        public void torles(object sender, RoutedEventArgs e) {
            if (dataGrid.SelectedItem is Diak) {
                diakok.Remove((Diak)dataGrid.SelectedItem);
            }
            dataGrid.Items.Refresh();
            jsonKiiras();
        }


        private void valtva(object sender, RoutedEventArgs e) {


            if (dataGrid.SelectedItem is Diak)
            {
                Diak diak = (Diak)dataGrid.SelectedItem;


                keresztnev.Text = diak.név.keresztnév.ToString();
                vezeteknev.Text = diak.név.vezetéknév.ToString();

                telefonszam.Text = diak.telefonszám.ToString();
                email.Text = diak.emailcím.ToString();
                zsebpenz.Text = diak.zsebpénz.ToString();
                telefontipus.Text = diak.telefonTípus.ToString();
            }
        }


        private void modositas(object sender, RoutedEventArgs e) {
            torles(sender, e);
            hozzaadas(sender, e);
            telefontipus.SelectedIndex = -1;
            jsonKiiras();
            }

        }

    }
