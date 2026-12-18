using System.Text.Json;
using System.Text.Json.Serialization;

namespace AOUpdate
{
    public class Configuracion
    {
        public string RutaRepo { get; set; } = string.Empty;
        public List<string> Repositorios { get; set; } = new();
        public string RamaPorDefecto { get; set; } = "main";
        public bool ModoOscuro { get; set; } = true;
        public bool IconosModernos { get; set; } = true;
        public bool LogsEnTiempoReal { get; set; } = true;
        public bool AutoScroll { get; set; } = true;
        public bool ConfirmarDestructivos { get; set; } = true;
        public bool BuscarActualizacionesAlIniciar { get; set; } = true;
        // Versión que el usuario pidió no volver a anunciar en el aviso automático (vacío: ninguna).
        public string VersionOmitida { get; set; } = "";
        // IA local para el botón Generar de Subir cambios (Ollama en este equipo).
        public bool OllamaActivo { get; set; } = false;
        public string OllamaServidor { get; set; } = "http://127.0.0.1:11434";
        public string OllamaModelo { get; set; } = "";
        // Formato («vinetas» o «titulo») e idioma («es» o «en») del mensaje generado con IA.
        public string OllamaEstilo { get; set; } = "vinetas";
        public string OllamaIdioma { get; set; } = "es";

        // Editar preferencias sin perder otras propiedades ni modificar el original al cancelar.
        internal Configuracion CopiaParaEdicion()
        {
            var copia = (Configuracion)MemberwiseClone();
            copia.Repositorios = new List<string>(Repositorios ?? new());
            return copia;
        }
        public string Tema { get; set; } = "oscuro"; // "claro" | "oscuro"
        public string ColorAcentoPersonalizado { get; set; } = ""; // #RRGGBB o vacio (predeterminado)
        // Issue #21 fase 2: paleta y fondo personalizado, sin alterar los modos base.
        public string ColorFondoPersonalizado { get; set; } = "";
        public string ColorPanelPersonalizado { get; set; } = "";
        public string ColorTextoPersonalizado { get; set; } = "";
        public string ImagenFondoTema { get; set; } = "";

        public int AnchoPanelRepositorios { get; set; } = 187; // Issue #22: disposición guardada
        public int ConsolaFlotanteAncho { get; set; } = 780;
        public int ConsolaFlotanteAlto { get; set; } = 420;
        // Issue #22 (fase 3): disposición completa, sin afectar configuraciones existentes.
        public bool ConsolaFlotantePosicionGuardada { get; set; }
        public int ConsolaFlotanteX { get; set; }
        public int ConsolaFlotanteY { get; set; }
        public bool ConsolaFlotanteDesacoplada { get; set; }
        public bool VentanaPrincipalPosicionGuardada { get; set; }
        public int VentanaPrincipalX { get; set; }
        public int VentanaPrincipalY { get; set; }
        public int VentanaPrincipalAncho { get; set; } = 1040;
        public int VentanaPrincipalAlto { get; set; } = 650;
        public bool VentanaPrincipalMaximizada { get; set; }


        private static string RutaConfigJson => AOUpdate.Core.RutasConfiguracion.Archivo("config.json");

        public static Configuracion Cargar()
        {
            try
            {
                var directorioJson = Path.GetDirectoryName(RutaConfigJson) ?? throw new IOException("No se pudo determinar la carpeta de configuración.");
                if (!Directory.Exists(directorioJson))
                {
                    Directory.CreateDirectory(directorioJson);
                }

                if (File.Exists(RutaConfigJson))
                {
                    var json = File.ReadAllText(RutaConfigJson);
                    return JsonSerializer.Deserialize<Configuracion>(json) ?? new Configuracion();
                }
            }
            catch
            {
                // Si hay error, devolver configuración por defecto
            }

            return new Configuracion();
        }

        public void Guardar()
        {
            try
            {
                var directorioJson = Path.GetDirectoryName(RutaConfigJson) ?? throw new IOException("No se pudo determinar la carpeta de configuración.");
                if (!Directory.Exists(directorioJson))
                {
                    Directory.CreateDirectory(directorioJson);
                }

                var opciones = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };
                var json = JsonSerializer.Serialize(this, opciones);
                File.WriteAllText(RutaConfigJson, json);
            }
            catch
            {
                // Silencioso: si no se puede guardar, no se notifica
            }
        }
    }
}
