using System.Text.Json.Serialization;

namespace VargasTarea5.Models
{
    public class Planta
    {
        public string Nombre { get; set; }
        public string Origen { get; set; }
        public string Especie { get; set; }
        public string AlturaMaxima { get; set; }
        public string Notas { get; set; }
        public string Imagen { get; set; }
    }
}
