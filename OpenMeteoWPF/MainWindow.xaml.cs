using OpenMeteoWPF.Models;
using OpenMeteoWPF.Services;
using System.ComponentModel.DataAnnotations.Schema;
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
        Hetnapos hetnapos;
        HttpClient client = new HttpClient();
        Mostani mostani;
        string mostaniurl = "https://api.open-meteo.com/v1/forecast?latitude=47.9333&longitude=20.8167&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,wind_direction_10m&timezone=auto";
        string hetnaposurl = "https://api.open-meteo.com/v1/forecast?latitude=47.9333&longitude=20.8167&hourly=temperature_2m,visibility,wind_gusts_10m,wind_speed_10m,soil_temperature_0cm,soil_temperature_6cm,soil_temperature_18cm,soil_temperature_54cm,rain";
        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
            LoadMostani();
        }

        private async void LoadMostani()
        {
            mostani = await MostaniService.GetMostani(mostaniurl);
            getMost();
        }

        private void getMost()
        {
            if (mostani == null) return;

            most_ho.Content = "Hőmérséklet: " + mostani.temperature_2m + " °C";
            most_erzet.Content = "Hőérzet: " + mostani.apparent_temperature + " °C";
            most_para.Content = "Páratartalom: " + mostani.relative_humidity_2m + " %";
            most_szel.Content = "Szél: " + mostani.wind_speed_10m + " km/h, " + mostani.wind_direction_10m + "°";
        }
        private async void LoadOpenMeteo()
        {
            hetnapos = await HetnaposService.GetHetnapos(hetnaposurl);
            if (hetnapos != null)
            {
                List<String> napok = new List<String>();
                foreach (var d in hetnapos.Hourly.time)
                {
                    napok.Add(d.Split("T")[0]);
                    ora.Items.Add(d.Split("T")[1]);
                }
                nap.ItemsSource = napok.Distinct().ToList();
                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
            }
        }
        private void getHo()
        {
            if (hetnapos != null)
            {
                try
                {
                    int index = nap.SelectedIndex * 24 + ora.SelectedIndex;
                    fok.Content = hetnapos.Hourly.temperature_2m[index] + " °C";
                    csap.Content = hetnapos.Hourly.rain[index] + " mm";
                    lato.Content = "Látóhatár: " + hetnapos.Hourly.visibility[index] + " m";
                    szel.Content = "Szélsebesség: " + hetnapos.Hourly.wind_speed_10m[index] + " km/h";
                    szellokes.Content = "Széllökések: " + hetnapos.Hourly.wind_gusts_10m[index] + " km/h";
                    foldho1.Content = "0 cm: " + hetnapos.Hourly.soil_temperature_0cm[index] + " °C";
                    foldho2.Content = "6 cm: " + hetnapos.Hourly.soil_temperature_6cm[index] + " °C";
                    foldho3.Content = "18 cm: " + hetnapos.Hourly.soil_temperature_18cm[index] + " °C";
                    foldho4.Content = "54 cm: " + hetnapos.Hourly.soil_temperature_54cm[index] + " °C";
                }
                catch(ArgumentOutOfRangeException e)
                {

                }
            }
        }

        private void napChanged(object sender, SelectionChangedEventArgs e)
        {
            getHo();
        }

        private void oraChanged(object sender, SelectionChangedEventArgs e)
        {
            getHo();
        }
    }
}