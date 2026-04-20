using Aplicacion_3_3.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Aplicacion_3_3.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        // HttpClient debe ser estático o único para evitar agotar recursos del sistema
        private static readonly HttpClient _client = new HttpClient();

        [ObservableProperty]
        private string _distanciaDisplay = "0 cm";

        [ObservableProperty]
        private string _estadoMensaje = "Presiona para actualizar";

        [RelayCommand]
        public async Task ObtenerDatosDeApi()
        {
            try
            {
                EstadoMensaje = "Conectando...";

                // 1. La petición GET
                var response = await _client.GetAsync("https://apis-y-backend.onrender.com/api/alertas");
                if (response.IsSuccessStatusCode)
                {
                    // 2. Leer el contenido
                    var contenido = await response.Content.ReadAsStringAsync();

                    // 3. Deserializar (Convertir texto JSON a objeto C#)
                    var datos = JsonSerializer.Deserialize<SensorModel>(contenido);

                    // 4. Actualizar la pantalla
                    DistanciaDisplay = $"{datos.Distancia} cm";
                    EstadoMensaje = datos.AlertaCaida ? "⚠️ CAÍDA DETECTADA" : "✅ Todo normal";
                }
            }
            catch (Exception ex)
            {
                // 5. Manejo de errores (Si no hay internet, por ejemplo)
                EstadoMensaje = "Error de conexión";
                await App.Current.MainPage.DisplayAlert("Error", "No se pudo conectar a la nube: " + ex.Message, "OK");
            }
        }
    }
}
