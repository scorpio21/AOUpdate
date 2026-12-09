using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Security.Principal;

namespace AOUpdate
{
    public class ConfigGit
    {
        public string TokenCifrado { get; set; }
        public bool RecordarToken { get; set; }
        public string Salt { get; set; }

        private static string RutaConfigGit => AOUpdate.Core.RutasConfiguracion.Archivo("configGIT.json");

        public static ConfigGit Cargar()
        {
            try
            {
                var directorioJson = Path.GetDirectoryName(RutaConfigGit);
                if (!Directory.Exists(directorioJson))
                {
                    Directory.CreateDirectory(directorioJson);
                }

                if (!File.Exists(RutaConfigGit))
                    return new ConfigGit { RecordarToken = false, Salt = GenerarSalt() };

                var json = File.ReadAllText(RutaConfigGit);
                var config = JsonSerializer.Deserialize<ConfigGit>(json) ?? new ConfigGit { RecordarToken = false, Salt = GenerarSalt() };
                if (config.RecordarToken && !string.IsNullOrEmpty(config.TokenCifrado) && !config.TokenCifrado.StartsWith("dpapi:", StringComparison.Ordinal))
                {
                    var token = Descifrar(config.TokenCifrado, config.Salt);
                    if (!string.IsNullOrEmpty(token)) { config.TokenCifrado = Cifrar(token, config.Salt); config.Guardar(); }
                }
                return config;
            }
            catch
            {
                return new ConfigGit { RecordarToken = false, Salt = GenerarSalt() };
            }
        }

        // Origen común de la credencial principal, sin recurrir al token separado.
        public string ObtenerTokenHabitual() => RecordarToken ? Descifrar(TokenCifrado, Salt) : null;

        public static string CargarTokenHabitual() => Cargar().ObtenerTokenHabitual();

        // Sustitución explícita desde Configuración. El archivo previo se conserva si falla la escritura.
        public static void GuardarTokenHabitual(string token, string nombre)
        {
            token = Core.GitHubMaintenanceCredentialStore.Validar(token);
            nombre = Core.GitHubCredentialMetadataStore.ValidarNombre(nombre, token);
            var cfg = Cargar();
            var almacen = Core.GitHubCredentialMetadataStore.Habitual();
            bool mismo = string.Equals(cfg.ObtenerTokenHabitual(), token, StringComparison.Ordinal);
            var fecha = mismo ? almacen.Cargar(token)?.GuardadoUtc : DateTimeOffset.UtcNow;
            if (!mismo)
            {
                cfg.RecordarToken = true;
                if (string.IsNullOrWhiteSpace(cfg.Salt)) cfg.Salt = GenerarSalt();
                cfg.TokenCifrado = Cifrar(token, cfg.Salt);
                string ruta = RutaConfigGit;
                Directory.CreateDirectory(Path.GetDirectoryName(ruta));
                string temporal = ruta + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    File.WriteAllText(temporal, JsonSerializer.Serialize(cfg, new JsonSerializerOptions { WriteIndented = true }));
                    File.Move(temporal, ruta, true);
                }
                finally { if (File.Exists(temporal)) File.Delete(temporal); }
                if (!string.Equals(CargarTokenHabitual(), token, StringComparison.Ordinal)) throw new IOException();
            }
            almacen.Guardar(token, nombre, fecha);
        }

        public void Guardar()
        {
            try
            {
                var directorioJson = Path.GetDirectoryName(RutaConfigGit);
                if (!Directory.Exists(directorioJson))
                {
                    Directory.CreateDirectory(directorioJson);
                }

                if (string.IsNullOrWhiteSpace(Salt))
                    Salt = GenerarSalt();

                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(RutaConfigGit, json);
            }
            catch
            {
                // Silencioso: si no se puede guardar, no se recordará el token
            }
        }

        private static string GenerarSalt()
        {
            byte[] salt = new byte[16];
            RandomNumberGenerator.Fill(salt);
            return Convert.ToBase64String(salt);
        }

        private static byte[] DerivarClave(string saltBase64)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password: ObtenerClaveBase(),
                salt: Convert.FromBase64String(saltBase64),
                iterations: 100_000,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: 32); // 256 bits
        }

        private static string ObtenerClaveBase()
        {
            // Usa el SID del usuario de Windows como base para que no se pueda descifrar en otra máquina/usuario
            var sid = WindowsIdentity.GetCurrent().User?.Value ?? Environment.UserName;
            return "AOUpdate2025Scorpio21-" + sid;
        }

        // DPAPI liga el secreto a las credenciales de Windows, no al SID público.
        public static string Cifrar(string textoPlano, string saltBase64)
        {
            if (string.IsNullOrWhiteSpace(textoPlano)) return string.Empty;
            var bytes = ProtectedData.Protect(Encoding.UTF8.GetBytes(textoPlano), null, DataProtectionScope.CurrentUser);
            return "dpapi:" + Convert.ToBase64String(bytes);
        }

        public static string Descifrar(string textoCifrado, string saltBase64)
        {
            if (string.IsNullOrWhiteSpace(textoCifrado)) return string.Empty;

            try
            {
                if (textoCifrado.StartsWith("dpapi:", StringComparison.Ordinal))
                {
                    var clear = ProtectedData.Unprotect(Convert.FromBase64String(textoCifrado.Substring(6)), null, DataProtectionScope.CurrentUser);
                    return Encoding.UTF8.GetString(clear);
                }
                // Formato histórico AES: lectura para migrar tokens existentes.
                byte[] cipherBytes = Convert.FromBase64String(textoCifrado);
                byte[] iv = new byte[16];
                Array.Copy(cipherBytes, 0, iv, 0, iv.Length);

                byte[] cipherText = new byte[cipherBytes.Length - iv.Length];
                Array.Copy(cipherBytes, iv.Length, cipherText, 0, cipherText.Length);

                byte[] key = DerivarClave(saltBase64);

                using (var aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                    using (var ms = new MemoryStream(cipherText))
                    {
                        using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (var sr = new StreamReader(cs))
                            {
                                return sr.ReadToEnd();
                            }
                        }
                    }
                }
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
