using OpenMeteoWPF.Models;
using OpenMeteoWPF.Services;
using System.Net.Http;
using System.Net.Http.Json;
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

namespace OpenMeteoWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        HttpClient client = new HttpClient();
        string hetnaposurl = "https://api.open-meteo.com/v1/forecast?latitude=47.9333&longitude=20.8167&hourly=temperature_2m";
        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
        }

        private async void LoadOpenMeteo()
        {
            Hetnapos data = await HetnaposService.GetHetnapos(hetnaposurl);
            if (data != null)
            {
                List<String> napok = new List<String>();
                foreach (var d in data.Hourly.time)
                {
                    napok.Add(d.Split("T")[0]);
                    ora.Items.Add(d.Split("T")[1]);
                }
                nap.ItemsSource = napok.Distinct().ToList();
                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
            }
        }
        //MessageBox.Show("Hajnali hő: " + data.hourly.temperature_2m[0]);
    }
}