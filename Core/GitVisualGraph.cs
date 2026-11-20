#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Linq;

namespace AOUpdate.Core
{
    public sealed class GitVisualCommit
    {
        public string Sha { get; }
        public IReadOnlyList<string> Parents { get; }
        public string Fecha { get; }
        public string Autor { get; }
        public string Asunto { get; }
        public string Referencias { get; }
        public int Lane { get; internal set; }
        public GitVisualCommit(string sha, string[] parents, string fecha, string autor, string asunto, string referencias)
        { Sha = sha; Parents = parents; Fecha = fecha; Autor = autor; Asunto = asunto; Referencias = referencias; }
    }

    /// <summary>Modelo de historial Git para representar gráficamente nodos y relaciones padre-hijo.</summary>
    public static class GitVisualGraph
    {
        // git log --date=short --pretty=format:%H%x1f%P%x1f%ad%x1f%an%x1f%s%x1f%d
        public static List<GitVisualCommit> Parsear(string? salida)
        {
            var resultado = new List<GitVisualCommit>();
            foreach (var linea in (salida ?? "").Split('\n'))
            {
                var campos = linea.TrimEnd('\r').Split('\x1f');
                if (campos.Length < 6 || !EsSha(campos[0])) continue;
                var padres = campos[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                resultado.Add(new GitVisualCommit(campos[0], padres, campos[2], campos[3], campos[4], campos[5].Trim()));
            }
            AsignarCarriles(resultado);
            return resultado;
        }

        public static bool EsSha(string? sha) => sha != null && sha.Length == 40 && sha.All(c =>
            c >= '0' && c <= '9' || c >= 'a' && c <= 'f' || c >= 'A' && c <= 'F');

        /// <summary>Prioriza la continuidad de la primera línea de cada commit; los demás padres abren carriles.</summary>
        public static void AsignarCarriles(IList<GitVisualCommit> commits)
        {
            var activos = new List<string?>();
            foreach (var commit in commits)
            {
                int carril = activos.FindIndex(sha => sha == commit.Sha);
                if (carril < 0)
                {
                    carril = activos.FindIndex(sha => sha == null);
                    if (carril < 0) { carril = activos.Count; activos.Add(null); }
                }
                commit.Lane = carril;
                activos[carril] = null;
                for (int i = 0; i < commit.Parents.Count; i++)
                {
                    string padre = commit.Parents[i];
                    if (activos.Contains(padre)) continue;
                    int destino = i == 0 ? carril : activos.FindIndex(carril + 1, sha => sha == null);
                    if (destino < 0) { destino = activos.Count; activos.Add(null); }
                    activos[destino] = padre;
                }
            }
        }
    }
}
