using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Aplicacion_3_3.Models
{
    internal class SensorModel
    {
        [JsonPropertyName("distancia")] // <--- Esto es el traductor
        public float Distancia { get; set; }

        [JsonPropertyName("alertaCaida")] // <--- Esto es el traductor
        public bool AlertaCaida { get; set; }
    }
}
