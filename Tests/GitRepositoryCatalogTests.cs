using System;
using System.IO;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class GitRepositoryCatalogTests
    {
        [Fact] public void Normalizar_DescartaDuplicadosSinImportarMayusculas()
        {
            var rutas = GitRepositoryCatalog.Normalizar(new[] { @"C:\Codigo\Repo", @"c:\codigo\repo\", @"C:\Otro" });
            // En Windows ambas variantes de ruta representan el mismo repositorio.
            Assert.Equal(2, rutas.Count);
        }
        [Fact] public void Normalizar_IgnoraEntradasVacias()
        {
            Assert.Empty(GitRepositoryCatalog.Normalizar(new[] { "", " ", null! }));
        }
        [Fact] public void Normalizar_SoportaListaNula()
        {
            Assert.Empty(GitRepositoryCatalog.Normalizar(null));
        }
        [Fact] public void EsRepositorioLocal_FalsoSiNoExiste()
        {
            Assert.False(GitRepositoryCatalog.EsRepositorioLocal(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))));
        }
        [Fact] public void EsRepositorioLocal_ReconoceDirectorioGit()
        {
            string ruta = Path.Combine(Path.GetTempPath(), "aoupdate_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(ruta, ".git"));
            try { Assert.True(GitRepositoryCatalog.EsRepositorioLocal(ruta)); }
            finally { Directory.Delete(ruta, true); }
        }
        [Fact] public void EsRepositorioLocal_ReconoceArchivoGitEnWorktree()
        {
            string ruta = Path.Combine(Path.GetTempPath(), "aoupdate_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(ruta);
            File.WriteAllText(Path.Combine(ruta, ".git"), "gitdir: ../git/worktrees/x");
            try { Assert.True(GitRepositoryCatalog.EsRepositorioLocal(ruta)); }
            finally { Directory.Delete(ruta, true); }
        }
        [Fact] public void CarpetaAusente_DetectaRutaBorrada()
        {
            Assert.True(GitRepositoryCatalog.CarpetaAusenteEnUnidadDisponible(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))));
        }
        [Fact] public void CarpetaAusente_NoEliminaCarpetaExistente()
        {
            Assert.False(GitRepositoryCatalog.CarpetaAusenteEnUnidadDisponible(Path.GetTempPath()));
        }
        [Fact] public void CarpetaAusente_NoAceptaRutaVacia()
        {
            Assert.False(GitRepositoryCatalog.CarpetaAusenteEnUnidadDisponible(""));
        }
        [Fact] public void Nombre_DevuelveUltimoDirectorio()
        {
            Assert.Equal("proyecto", GitRepositoryCatalog.Nombre(Path.Combine(Path.GetTempPath(), "proyecto")));
        }
        [Fact] public void Nombre_VacioDevuelveAlternativa()
        {
            Assert.Equal("Sin repositorio", GitRepositoryCatalog.Nombre(""));
        }
    }
}
