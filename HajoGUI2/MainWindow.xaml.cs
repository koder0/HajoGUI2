using MySql.Data.MySqlClient;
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
using MySql.Data.MySqlClient;

namespace HajoGUI2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Hajo> adatok = new List<Hajo>();
        private readonly string connectionString = "datasource=127.0.0.1;port=3306;username=root;password=;database=hajok;";
        private readonly MySqlConnection connection;
        
        public MainWindow()
        {
            InitializeComponent();
            connection = new MySqlConnection(connectionString);
            connection.Open();
            Beolvas();
        }

        public void Beolvas()
        {
            string lekerdezes = "SELECT nev, tipus, ev FROM hajo;";
            MySqlCommand command = new MySqlCommand(lekerdezes, connection);
            MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                adatok.Add(new Hajo(reader));
            }
            eredmenyTabla.ItemsSource = adatok;
            reader.Close();
            //connection.Close();
        }

        private void feladat4Button_Click(object sender, RoutedEventArgs e)
        {
            Hajo kivalasztott = eredmenyTabla.SelectedItem as Hajo;
            string lekerdezes = $"SELECT tnev FROM hajo INNER JOIN tulajdonos ON hajo.id = tulajdonos.id WHERE nev='{kivalasztott.Nev}'";
            MySqlCommand command = new MySqlCommand(lekerdezes, connection);
            MySqlDataReader reader = command.ExecuteReader();
            reader.Read();
            feladat4Label.Content = $"Tulajdonos: {reader.GetString(0)}";
            reader.Close();
        }

        private void feladat5Button_Click(object sender, RoutedEventArgs e)
        {
            string lekerdezes = "SELECT COUNT(*) FROM hajo WHERE uzemel='1'";
            MySqlCommand command = new MySqlCommand(lekerdezes, connection);
            MySqlDataReader reader = command.ExecuteReader();
            reader.Read();
            feladat5Label.Content = $"Jelenleg üzemelő hajók száma: {reader.GetInt32(0)}";
            reader.Close();
        }
    }
}