using System;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    public static class GitErrorDiagnostic
    {
        // Categorías cerradas: no copiar texto arbitrario de Git a la auditoría.
        public static string Clasificar(string salida)
        {
            var t = salida ?? "";
            bool Tiene(string texto) => t.Contains(texto, StringComparison.OrdinalIgnoreCase);
            if (Tiene("non-fast-forward") || Tiene("fetch first")) return "rama desactualizada";
            if (Tiene("no upstream branch")) return "sin rama de seguimiento";
            if (Tiene("authentication failed") || Tiene("could not read username") || Tiene("terminal prompts disabled") || Tiene("permission denied (publickey)")) return "autenticación";
            if (Tiene("403") || Tiene("permission denied") || Tiene("write access") || Tiene("protected branch")) return "posibles permisos";
            if (Tiene("could not resolve host") || Tiene("failed to connect") || Tiene("connection timed out") || Tiene("connection reset")) return "conexión";
            if (Tiene("SSL certificate") || Tiene("certificate verify failed")) return "certificado TLS";
            if (Tiene("remote rejected") || Tiene("pre-receive hook declined")) return "rechazo remoto";
            return "sin clasificar";
        }

        // El visor es local; ocultar patrones comunes, sin prometer detectar cualquier secreto.
        public static string OcultarCredenciales(string texto)
        {
            var t = texto ?? "";
            t = Regex.Replace(t, @"(?i)(https?://)[^\s/]+@", "$1[credenciales ocultas]@");
            t = Regex.Replace(t, @"(?i)\b(?:github_pat_[a-z0-9_]+|gh[pousr]_[a-z0-9_]+|glpat-[a-z0-9_-]+)\b", "[token oculto]");
            t = Regex.Replace(t, @"(?i)(\b(?:authorization|proxy-authorization)\s*:\s*)[^\r\n]+", "$1[credencial oculta]");
            t = Regex.Replace(t, @"(?i)([?&](?:access_token|token|password|api_key)=)[^\s&#]+", "$1[credencial oculta]");
            return t;
        }

        // El token conocido puede ser un valor sin prefijo reconocido (p. ej. credencial de prueba).
        // Primero ocultarlo íntegramente; después aplicar los patrones existentes.
        public static string OcultarCredenciales(string texto, string token)
        {
            var seguro = texto ?? "";
            if (!string.IsNullOrWhiteSpace(token))
                seguro = seguro.Replace(token.Trim(), "[token oculto]", StringComparison.Ordinal);
            return OcultarCredenciales(seguro);
        }

        public static string Formatear(int codigo, string salida, string error)
        {
            var detalle = (string.IsNullOrWhiteSpace(error) ? "" : "Salida de error:\r\n" + error + "\r\n")
                + (string.IsNullOrWhiteSpace(salida) ? "" : "Salida estándar:\r\n" + salida);
            if (detalle.Length == 0) detalle = "Git no proporcionó detalles adicionales.";
            return $"Código de salida: {codigo}\r\nCategoría orientativa: {Clasificar(error + "\n" + salida)}\r\n\r\n" + OcultarCredenciales(detalle);
        }
    }
}
