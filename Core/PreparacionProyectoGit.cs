using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public static class PreparacionProyectoGit
    {
        public static string Plantilla(string lenguaje)
        {
            const string comunes = "# Archivos locales y posibles secretos\n.env\n.env.*\n!.env.example\n*.pem\n*.key\n*.pfx\n*.p12\n*.bak\n.vs/\nbin/\nobj/\n";
            return comunes + (lenguaje switch
            {
                "C#" => "*.user\n*.suo\nTestResults/\n",
                "Visual Basic" => "*.user\n*.suo\n*.vbw\n*.vbp.bak\n",
                "PHP" => "vendor/\nnode_modules/\n",
                "Godot" => ".godot/\n.import/\nexport_credentials.cfg\n",
                "Genérica" => "",
                _ => throw new ArgumentException("Plantilla desconocida.")
            });
        }

        public static async Task<ProyectoLocalGit.Resultado> InicializarAsync(string ruta, string rama, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            var carpeta = ProyectoLocalGit.ValidarCarpeta(ruta);
            if (string.IsNullOrWhiteSpace(rama) || rama.StartsWith("-", StringComparison.Ordinal) || rama == "@{-1}")
                throw new ArgumentException("Nombre de rama no válido.");
            // Validación de referencia completa, sin expansión de ramas anteriores.
            var valido = await GitProcessRunner.RunAsync(carpeta, token, "check-ref-format", "refs/heads/" + rama).ConfigureAwait(false);
            if (valido.ExitCode != 0) throw new ArgumentException("Nombre de rama no válido.");
            var estado = await ProyectoLocalGit.InspeccionarAsync(carpeta, token).ConfigureAwait(false);
            if (estado.Tipo != ProyectoLocalGit.Estado.SinGit) throw new InvalidOperationException("Solo se inicializan carpetas sin Git verificadas.");
            token.ThrowIfCancellationRequested();
            var r = await GitProcessRunner.RunAsync(carpeta, token, "init", "--initial-branch=" + rama).ConfigureAwait(false);
            if (r.ExitCode != 0) throw new InvalidOperationException(GitErrorDiagnostic.OcultarCredenciales(r.Error + "\n" + r.Output));
            var resultado = await ProyectoLocalGit.InspeccionarAsync(carpeta, token).ConfigureAwait(false);
            if (resultado.Tipo != ProyectoLocalGit.Estado.Repositorio || resultado.Rama != rama)
                throw new InvalidOperationException("Git init terminó, pero no se pudo verificar la rama. Inspecciona la carpeta antes de repetir.");
            return resultado;
        }

        public static async Task CrearGitignoreAsync(string ruta, string contenido, CancellationToken token)
        {
            var carpeta = ProyectoLocalGit.ValidarCarpeta(ruta);
            if (string.IsNullOrWhiteSpace(contenido)) throw new ArgumentException("La plantilla está vacía.");
            var estado = await ProyectoLocalGit.InspeccionarAsync(carpeta, token).ConfigureAwait(false);
            if (estado.Tipo != ProyectoLocalGit.Estado.SinGit && estado.Tipo != ProyectoLocalGit.Estado.Repositorio)
                throw new InvalidOperationException("Selecciona una raíz de proyecto válida.");
            token.ThrowIfCancellationRequested();
            var bytes = new UTF8Encoding(false).GetBytes(contenido);
            // CreateNew evita reemplazar un archivo existente, incluso si aparece después de la inspección.
            using var archivo = new FileStream(Path.Combine(carpeta, ".gitignore"), FileMode.CreateNew, FileAccess.Write, FileShare.None);
            archivo.Write(bytes, 0, bytes.Length);
        }
    }
}
