using System;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class GitHubReleaseUpdateTests
    {
        private const string Base = "{\"tag_name\":\"v1.0.4\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/releases/tag/v1.0.4\",\"body\":\"Notas\",\"assets\":[]}";

        [Theory]
        [InlineData("1.0.3", "v1.0.4", true)]
        [InlineData("1.0.3", "v1.0.3", false)]
        [InlineData("1.0.4", "v1.0.3", false)]
        [InlineData("1.0.3", "v1.1.0-rc1", true)]
        public void CompararVersiones(string actual, string publicada, bool esNueva)
            => Assert.Equal(esNueva, GitHubReleaseUpdate.EsPosterior(actual, publicada));

        [Theory]
        [InlineData("1.0.18", "1.0.18", true)]
        [InlineData("1.0.18", "v1.0.18", true)]
        [InlineData("V1.0.18", " 1.0.18 ", true)]
        [InlineData("1.0.19", "1.0.18", false)]
        [InlineData("1.0.18", "", false)]
        [InlineData("1.0.18", null, false)]
        [InlineData("", "", false)]
        public void VersionOmitidaSoloCoincideConLaMisma(string publicada, string? omitida, bool omitir)
            => Assert.Equal(omitir, GitHubReleaseUpdate.EsVersionOmitida(publicada, omitida));

        [Fact]
        public void Parsear_LeeDatosDeRelease()
        {
            var r = GitHubReleaseUpdate.Parsear(Base);
            Assert.Equal("1.0.4", r.Version);
            Assert.Equal("Notas", r.Notas);
            Assert.Empty(r.Archivos);
        }

        [Fact]
        public void Parsear_DescartaUrlMaliciosa()
        {
            var input = Base.Replace("https://github.com/scorpio21/AOUpdate/releases/tag/v1.0.4", "https://not-github.example/descarga");
            Assert.Throws<FormatException>(() => GitHubReleaseUpdate.Parsear(input));
        }

        [Fact]
        public void Parsear_DescartaTagInvalido()
        {
            Assert.Throws<FormatException>(() => GitHubReleaseUpdate.Parsear(Base.Replace("v1.0.4", "invalid-tag")));
        }

        [Fact]
        public void ExtraerSha256_RechazaDigestIncorrecto()
        {
            Assert.Null(GitHubReleaseUpdate.ExtraerSha256("sha256:123"));
            Assert.Null(GitHubReleaseUpdate.ExtraerSha256("md5:" + new string('a', 64)));
        }

        [Fact]
        public void ExtraerSha256_AdmiteDigestValido()
        {
            Assert.Equal(new string('a', 64), GitHubReleaseUpdate.ExtraerSha256("sha256:" + new string('A', 64)));
        }

        [Fact]
        public void Parsear_IgnoraActivoExterno()
        {
            var json = Base.Replace("\"assets\":[]", "\"assets\":[{\"name\":\"AOUpdate_setup.exe\",\"browser_download_url\":\"https://example.com/virus.exe\",\"digest\":\"sha256:" + new string('a', 64) + "\"}]");
            Assert.Empty(GitHubReleaseUpdate.Parsear(json).Archivos);
        }

        [Fact]
        public void BuscarInstalador_ExigeSha256()
        {
            var r = new GitHubReleaseInfo { Archivos = new[] { new GitHubReleaseAsset { Nombre = "AOUpdate_Setup.exe", Sha256 = "" } } };
            Assert.Null(GitHubReleaseUpdate.BuscarInstaladorSeguro(r));
        }

        [Fact]
        public void BuscarInstalador_AceptaEjecutableConDigest()
        {
            var a = new GitHubReleaseAsset { Nombre = "AOUpdate_Setup.exe", Sha256 = "sha256:" + new string('f', 64) };
            Assert.Same(a, GitHubReleaseUpdate.BuscarInstaladorSeguro(new GitHubReleaseInfo { Archivos = new[] { a } }));
        }
    }
}
