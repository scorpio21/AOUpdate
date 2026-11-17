using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class GitRecentHistoryParserTests
    {
        [Fact]
        public void Parsear_AdmiteCommitsConTabuladoresEnMensaje()
        {
            var commits = GitRecentHistoryParser.Parsear("ab12345\t2026-11-17\tMejora\tcon tabs\n");
            Assert.Single(commits);
            Assert.Equal("ab12345", commits[0].Sha);
            Assert.Equal("Mejora\tcon tabs", commits[0].Mensaje);
        }
        [Fact]
        public void Parsear_OmiteLineasIncompletas()
        {
            var commits = GitRecentHistoryParser.Parsear("incompleto\nabc\t2026-11-17\tCorrecto\n");
            Assert.Single(commits);
            Assert.Equal("Correcto", commits[0].Mensaje);
        }
        [Fact]
        public void Parsear_SoportaSalidaVacia()
        {
            Assert.Empty(GitRecentHistoryParser.Parsear(null));
            Assert.Empty(GitRecentHistoryParser.Parsear("  "));
        }
        [Fact]
        public void Parsear_AceptaFinalDeLineaWindows()
        {
            var commits = GitRecentHistoryParser.Parsear("def\t2026-11-16\tCommit\r\n");
            Assert.Equal("2026-11-16", Assert.Single(commits).Fecha);
        }
    }
}
