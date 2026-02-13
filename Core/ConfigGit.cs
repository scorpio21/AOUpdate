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

        private static readonly string RutaConfigGit = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Json", "configGIT.json");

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
                return JsonSerializer.Deserialize<ConfigGit>(json) ?? new ConfigGit { RecordarToken = false, Salt = GenerarSalt() };
            }
            catch
            {
                return new ConfigGit { RecordarToken = false, Salt = GenerarSalt() };
            }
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
            using (var rfc2898 = new Rfc2898DeriveBytes(
                password: ObtenerClaveBase(),
                salt: Convert.FromBase64String(saltBase64),
                iterations: 100_000,
                hashAlgorithm: HashAlgorithmName.SHA256))
            {
                return rfc2898.GetBytes(32); // 256 bits
            }
        }

        private static string ObtenerClaveBase()
        {
            // Usa el SID del usuario de Windows como base para que no se pueda descifrar en otra máquina/usuario
            var sid = WindowsIdentity.GetCurrent().User?.Value ?? Environment.UserName;
            return "AOUpdate2025Scorpio21-" + sid;
        }

        public static string Cifrar(string textoPlano, string saltBase64)
        {
            if (string.IsNullOrWhiteSpace(textoPlano)) return string.Empty;

            byte[] key = DerivarClave(saltBase64);
            byte[] iv = new byte[16]; // AES necesita 16 bytes de IV
            RandomNumberGenerator.Fill(iv);

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (var ms = new MemoryStream())
                {
                    ms.Write(iv, 0, iv.Length); // Escribir IV al principio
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

        public static string Descifrar(string textoCifrado, string saltBase64)
        {
            if (string.IsNullOrWhiteSpace(textoCifrado)) return string.Empty;

            try
            {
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
