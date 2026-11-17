using System;
using System.IO;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class GitRepositoryCacheTests
    {
        private static string NewDir() => Path.Combine(Path.GetTempPath(), "AOUpdateCacheTests", Guid.NewGuid().ToString("N"));

        [Fact]
        public void Miss_Sin_Entrada()
        {
            var cache = new GitRepositoryCache(NewDir());
            Assert.False(cache.TryGet(NewDir(), "status", "porcelain-all", out _));
        }

        [Fact]
        public void Reutiliza_Entrada_Valida()
        {
            var cache = new GitRepositoryCache(NewDir());
            var repo = NewDir();
            cache.Set(repo, "status", "porcelain-all", " M file.cs", TimeSpan.FromSeconds(2));
            Assert.True(cache.TryGet(repo, "status", "porcelain-all", out var value));
            Assert.Equal(" M file.cs", value);
        }

        [Fact]
        public void Fingerprint_Diferente_No_Reutiliza()
        {
            var cache = new GitRepositoryCache(NewDir());
            var repo = NewDir();
            cache.Set(repo, "history", "head1", "commit viejo", TimeSpan.FromMinutes(5));
            Assert.False(cache.TryGet(repo, "history", "head2", out _));
        }

        [Fact]
        public void Caducidad_Evita_Datos_Obsoletos()
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            var cache = new GitRepositoryCache(NewDir(), () => now);
            var repo = NewDir();
            cache.Set(repo, "status", "fp", "dato", TimeSpan.FromSeconds(2));
            now = now.AddSeconds(2);
            Assert.False(cache.TryGet(repo, "status", "fp", out _));
        }

        [Fact]
        public void Cache_Aislada_Por_Repositorio()
        {
            var cache = new GitRepositoryCache(NewDir());
            var repo1 = NewDir();
            var repo2 = NewDir();
            cache.Set(repo1, "history", "head", "uno", TimeSpan.FromHours(1));
            Assert.False(cache.TryGet(repo2, "history", "head", out _));
        }

        [Fact]
        public void Cache_Aislada_Por_Tipo()
        {
            var cache = new GitRepositoryCache(NewDir());
            var repo = NewDir();
            cache.Set(repo, "history", "fp", "uno", TimeSpan.FromHours(1));
            Assert.False(cache.TryGet(repo, "status", "fp", out _));
        }

        [Fact]
        public void Invalidate_Borra_Entradas_En_Memoria()
        {
            var cache = new GitRepositoryCache(NewDir());
            var repo = NewDir();
            cache.Set(repo, "status", "fp", "uno", TimeSpan.FromHours(1));
            cache.Invalidate(repo);
            Assert.False(cache.TryGet(repo, "status", "fp", out _));
        }

        [Fact]
        public void Historial_Persiste_Entre_Instancias()
        {
            string dir = NewDir();
            try
            {
                var repo = NewDir();
                new GitRepositoryCache(dir).Set(repo, "history", "abc", "historial", TimeSpan.FromHours(1), true);
                Assert.True(new GitRepositoryCache(dir).TryGet(repo, "history", "abc", out var saved, true));
                Assert.Equal("historial", saved);
            }
            finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
        }

        [Fact]
        public void Invalidate_Elimina_Historial_Persistido()
        {
            string dir = NewDir();
            try
            {
                var repo = NewDir();
                var cache = new GitRepositoryCache(dir);
                cache.Set(repo, "history", "abc", "historial", TimeSpan.FromHours(1), true);
                cache.Invalidate(repo);
                Assert.False(new GitRepositoryCache(dir).TryGet(repo, "history", "abc", out _, true));
            }
            finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
        }

        [Fact]
        public void Archivo_Corrupto_Se_Ignora()
        {
            string dir = NewDir();
            try
            {
                var repo = NewDir();
                var cache = new GitRepositoryCache(dir);
                cache.Set(repo, "history", "abc", "value", TimeSpan.FromHours(1), true);
                foreach (string file in Directory.GetFiles(dir, "*.json")) File.WriteAllText(file, "{bad json");
                Assert.False(new GitRepositoryCache(dir).TryGet(repo, "history", "abc", out _, true));
            }
            finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
        }

        [Fact]
        public void No_Persiste_Estado_Si_No_Se_Solicita()
        {
            string dir = NewDir();
            var repo = NewDir();
            new GitRepositoryCache(dir).Set(repo, "status", "fp", "datos", TimeSpan.FromMinutes(1));
            Assert.False(Directory.Exists(dir));
        }

        [Fact]
        public void Rechaza_Valores_Excesivos()
        {
            var cache = new GitRepositoryCache(NewDir());
            var repo = NewDir();
            cache.Set(repo, "history", "fp", new string('X', 200001), TimeSpan.FromHours(1));
            Assert.False(cache.TryGet(repo, "history", "fp", out _));
        }
    }
}
