#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace AOUpdate.Core
{
    public sealed class GitHubReleaseAsset
    {
        public long Id { get; init; }
        public string Nombre { get; init; } = "";
        public string UrlDescarga { get; init; } = "";
        public string Sha256 { get; init; } = "";
        public long Tamano { get; init; }
    }

    public sealed class GitHubReleaseInfo
    {
        public string Version { get; init; } = "";
        public string UrlWeb { get; init; } = "";
        public string Notas { get; init; } = "";
        public IReadOnlyList<GitHubReleaseAsset> Archivos { get; init; } = Array.Empty<GitHubReleaseAsset>();
    }

    // Modelo independiente de la UI para pruebas unitarias.
    public static class GitHubReleaseUpdate
    {
        public const string Repositorio = "scorpio21/AOUpdate";
        public const string ApiLatest = "https://api.github.com/repos/scorpio21/AOUpdate/releases/latest";
        public const string PaginaReleases = "https://github.com/scorpio21/AOUpdate/releases";

        public static bool EsPosterior(string instalada, string publicada)
        {
            return TryParseVersion(publicada, out var ultima) &&
                   TryParseVersion(instalada, out var actual) && ultima > actual;
        }

        // «Omitir esta versión»: solo silencia exactamente esa versión; una posterior vuelve a avisar.
        public static bool EsVersionOmitida(string publicada, string? omitida)
        {
            if (string.IsNullOrWhiteSpace(publicada) || string.IsNullOrWhiteSpace(omitida)) return false;
            static string Normalizar(string v) => v.Trim().TrimStart('v', 'V');
            return string.Equals(Normalizar(publicada), Normalizar(omitida), StringComparison.OrdinalIgnoreCase);
        }

        public static bool TryParseVersion(string texto, out Version version)
        {
            version = new Version(0, 0);
            if (string.IsNullOrWhiteSpace(texto)) return false;
            var normalizada = texto.Trim().TrimStart('v', 'V').Split('-', '+')[0];
            if (!Version.TryParse(normalizada, out var parsed) || parsed is null) return false;
            if (parsed.Major < 0 || parsed.Minor < 0) return false;
            version = parsed;
            return true;
        }

        public static GitHubReleaseInfo Parsear(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new FormatException("Respuesta de GitHub incorrecta.");
            string tag = Leer(root, "tag_name");
            if (!TryParseVersion(tag, out _)) throw new FormatException("La versión de la Release no es válida.");
            string url = Leer(root, "html_url");
            if (!Uri.TryCreate(url, UriKind.Absolute, out var web) || web.Scheme != Uri.UriSchemeHttps || web.Host != "github.com")
                throw new FormatException("La dirección de la Release no es válida.");
            var files = new List<GitHubReleaseAsset>();
            if (root.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
            {
                foreach (var asset in assets.EnumerateArray())
                {
                    string name = Leer(asset, "name");
                    string download = Leer(asset, "browser_download_url");
                    string digest = Leer(asset, "digest");
                    if (string.IsNullOrWhiteSpace(name) || !Uri.TryCreate(download, UriKind.Absolute, out var uri) ||
                        uri.Scheme != Uri.UriSchemeHttps || uri.Host != "github.com" ||
                        !uri.AbsolutePath.StartsWith("/scorpio21/AOUpdate/releases/download/", StringComparison.OrdinalIgnoreCase)) continue;
                    long bytes = asset.TryGetProperty("size", out var size) && size.ValueKind == JsonValueKind.Number ? size.GetInt64() : 0;
                    long id = asset.TryGetProperty("id", out var idJson) && idJson.ValueKind == JsonValueKind.Number && idJson.TryGetInt64(out var assetId) ? assetId : 0;
                    files.Add(new GitHubReleaseAsset { Id = id, Nombre = name, UrlDescarga = download, Sha256 = digest, Tamano = bytes });
                }
            }
            return new GitHubReleaseInfo { Version = tag.TrimStart('v', 'V'), UrlWeb = url, Notas = Leer(root, "body"), Archivos = files };
        }

        // Solo ofrece instalación directa si la API publica un digest SHA-256 verificable.
        public static GitHubReleaseAsset? BuscarInstaladorSeguro(GitHubReleaseInfo release)
        {
            return release.Archivos.FirstOrDefault(a => a.Nombre.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
                a.Nombre.Contains("AOUpdate", StringComparison.OrdinalIgnoreCase) && ExtraerSha256(a.Sha256) != null);
        }

        public static string? ExtraerSha256(string digest)
        {
            if (string.IsNullOrEmpty(digest) || !digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)) return null;
            string hash = digest.Substring(7);
            return hash.Length == 64 && hash.All(Uri.IsHexDigit) ? hash.ToLowerInvariant() : null;
        }

        private static string Leer(JsonElement elemento, string campo)
        {
            return elemento.TryGetProperty(campo, out var valor) && valor.ValueKind == JsonValueKind.String ? valor.GetString() ?? "" : "";
        }
    }
}
