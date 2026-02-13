using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AOUpdate
{
    public class ConfigGit
    {
        public string TokenCifrado { get; set; }
        public bool RecordarToken { get; set; }

        private static readonly string RutaConfigGit = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "configGIT.json");

        public static ConfigGit Cargar()
        {
            if (!File.Exists(RutaConfigGit))
                return new ConfigGit { RecordarToken = false };

            try
            {
                var json = File.ReadAllText(RutaConfigGit);
                return JsonSerializer.Deserialize<ConfigGit>(json) ?? new ConfigGit { RecordarToken = false };
            }
            catch
            {
                return new ConfigGit { RecordarToken = false };
            }
        }

        public void Guardar()
        {
            try
            {
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(RutaConfigGit, json);
            }
            catch
            {
                // Silencioso: si no se puede guardar, no se recordará el token
            }
        }

        private static readonly byte[] Key = Encoding.UTF8.GetBytes("AOUpdate2025Scor"); // 16 bytes para AES-128
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("InitVector123456"); // 16 bytes

        public static string Cifrar(string textoPlano)
        {
            if (string.IsNullOrWhiteSpace(textoPlano)) return string.Empty;

            using (var aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (var sw = new StreamWriter(cs))
                        {
                            sw.Write(textoPlano);
                        }
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        public static string Descifrar(string textoCifrado)
        {
            if (string.IsNullOrWhiteSpace(textoCifrado)) return string.Empty;

            try
            {
                using (var aes = Aes.Create())
                {
                    aes.Key = Key;
                    aes.IV = IV;
                    ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                    using (var ms = new MemoryStream(Convert.FromBase64String(textoCifrado)))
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
