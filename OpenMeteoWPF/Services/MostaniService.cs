using OpenMeteoWPF.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace OpenMeteoWPF.Services
{
    public static class MostaniService
    {
        private static HttpClient Client = new HttpClient();

        public static async Task<Mostani?> GetMostani(string url)
        {
            try
            {
                JsonElement root = await Client.GetFromJsonAsync<JsonElement>(url);
                return root.GetProperty("current").Deserialize<Mostani>();
            }
            catch (Exception e) 
            {
                Console.WriteLine(e);
                return null;
            }
        }
    }
}