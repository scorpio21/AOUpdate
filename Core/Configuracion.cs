using System.Text.Json;
using System.Text.Json.Serialization;

namespace AOUpdate
{
    public class Configuracion
    {
        public string RutaRepo { get; set; } = @"K:\AO_Jonathan\";
        public string RamaPorDefecto { get; set; } = "main";
        public bool ModoOscuro { get; set; } = true;
        public bool IconosModernos { get; set; } = true;
        public bool LogsEnTiempoReal { get; set; } = true;
        public bool AutoScroll { get; set; } = true;
        public bool ConfirmarDestructivos { get; set; } = true;
        public string Tema { get; set; } = "oscuro"; // "claro" | "oscuro"

        private static readonly string RutaConfig = "config.json";

        public static Configuracion Cargar()
        {
            if (!File.Exists(RutaConfig))
                return new Configuracion();

            try
            {
                var json = File.ReadAllText(RutaConfig);
                return JsonSerializer.Deserialize<Configuracion>(json) ?? new Configuracion();
            }
            catch
            {
                return new Configuracion();
            }
        }

        public void Guardar()
        {
            var opciones = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            var json = JsonSerializer.Serialize(this, opciones);
            File.WriteAllText(RutaConfig, json);
        }
    }
}
