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
        string hetnaposurl = "https://api.open-meteo.com/v1/forecast?latitude=47.9333&longitude=20.8167&hourly=temperature_2m,rain";
        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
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