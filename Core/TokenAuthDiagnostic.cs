#nullable enable
using System;
using System.Net;
using System.Net.Http;

namespace AOUpdate.Core
{
    /// <summary>Clasifica respuestas de autenticación sin inferir caducidad a partir de un 403.</summary>
    public static class TokenAuthDiagnostic
    {
        public enum Problema { Ninguno, CredencialRechazada, AccesoDenegado }

        public static Problema Clasificar(HttpStatusCode? estado, bool tieneToken)
        {
            if (!tieneToken) return Problema.Ninguno;
            return estado switch
            {
                HttpStatusCode.Unauthorized => Problema.CredencialRechazada,
                HttpStatusCode.Forbidden => Problema.AccesoDenegado,
                _ => Problema.Ninguno
            };
        }

        public static Problema Clasificar(HttpRequestException error, bool tieneToken)
        {
            if (error is null) throw new ArgumentNullException(nameof(error));
            // No interpretamos el texto libre del error: solo el estado HTTP real.
            return Clasificar(error.StatusCode, tieneToken);
        }

        public static string Mensaje(Problema problema, string proveedor) => problema switch
        {
            Problema.CredencialRechazada => $"{proveedor} rechazó la credencial (HTTP 401). Puede ser incorrecta, revocada o estar caducada. ¿Quieres introducir un token nuevo y volver a consultar?",
            Problema.AccesoDenegado => $"{proveedor} denegó el acceso (HTTP 403). Comprueba los permisos, el repositorio/proyecto y los límites de la API. Cambiar el token no siempre resuelve este error. ¿Quieres revisar la credencial?",
            _ => string.Empty
        };
    }
}
