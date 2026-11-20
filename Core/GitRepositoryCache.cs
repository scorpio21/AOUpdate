#nullable enable annotations
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AOUpdate.Core
{
    /// <summary>
    /// Cache de consultas Git de lectura. El estado de trabajo tiene TTL corto;
    /// el historial se valida con el SHA de HEAD. No almacena credenciales.
    /// </summary>
    public sealed class GitRepositoryCache
    {
        public sealed class Entry
        {
            public string Repository { get; set; } = "";
            public string Kind { get; set; } = "";
            public string Fingerprint { get; set; } = "";
            public string Value { get; set; } = "";
            public DateTimeOffset ExpiresUtc { get; set; }
        }

        private const int MaxValueChars = 200_000;
        private readonly object gate = new object();
        private readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
        private readonly string directory;
        private readonly Func<DateTimeOffset> clock;

        public static GitRepositoryCache Shared { get; } = new GitRepositoryCache(
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "cache"));

        public GitRepositoryCache(string directory, Func<DateTimeOffset>? clock = null)
        {
            this.directory = directory ?? throw new ArgumentNullException(nameof(directory));
            this.clock = clock ?? (() => DateTimeOffset.UtcNow);
        }

        private static string Normalize(string repository)
        {
            string full = Path.GetFullPath(repository);
            string root = Path.GetPathRoot(full) ?? "";
            return full.Length == root.Length ? full :
                full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        private static string Key(string repository, string kind) => repository + "\n" + kind;

        private string DiskPath(string key)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(key.ToUpperInvariant()));
            return Path.Combine(directory, Convert.ToHexString(hash) + ".json");
        }

        public bool TryGet(string repository, string kind, string fingerprint, out string value, bool persistent = false)
        {
            value = "";
            if (string.IsNullOrWhiteSpace(repository) || string.IsNullOrWhiteSpace(kind)) return false;
            string path = Normalize(repository);
            string key = Key(path, kind);
            Entry? entry;
            lock (gate) entries.TryGetValue(key, out entry);
            if (entry == null && persistent)
            {
                try
                {
                    string filename = DiskPath(key);
                    if (new FileInfo(filename).Length <= 250_000)
                        entry = JsonSerializer.Deserialize<Entry>(File.ReadAllText(filename));
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { }
                if (entry != null)
                    lock (gate) entries[key] = entry;
            }
            if (entry == null || !string.Equals(entry.Repository, path, StringComparison.OrdinalIgnoreCase) ||
                entry.Kind != kind || entry.Fingerprint != fingerprint || entry.ExpiresUtc <= clock() ||
                entry.Value.Length > MaxValueChars)
                return false;
            value = entry.Value;
            return true;
        }

        public void Set(string repository, string kind, string fingerprint, string value, TimeSpan ttl, bool persistent = false)
        {
            if (string.IsNullOrWhiteSpace(repository) || string.IsNullOrWhiteSpace(kind) ||
                value == null || value.Length > MaxValueChars || ttl <= TimeSpan.Zero) return;
            string path = Normalize(repository);
            string key = Key(path, kind);
            var entry = new Entry { Repository = path, Kind = kind, Fingerprint = fingerprint,
                Value = value, ExpiresUtc = clock().Add(ttl) };
            lock (gate) entries[key] = entry;
            if (!persistent) return;
            try
            {
                Directory.CreateDirectory(directory);
                string filename = DiskPath(key);
                string temp = filename + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    File.WriteAllText(temp, JsonSerializer.Serialize(entry));
                    File.Move(temp, filename, true);
                }
                finally { if (File.Exists(temp)) File.Delete(temp); }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* cache opcional */ }
        }

        public void Invalidate(string repository)
        {
            if (string.IsNullOrWhiteSpace(repository)) return;
            string path = Normalize(repository);
            lock (gate)
            {
                foreach (string kind in new[] { "status", "history" })
                    entries.Remove(Key(path, kind));
            }
            // Invalidación persistente, incluso si la lectura posterior falla.
            try { File.Delete(DiskPath(Key(path, "history"))); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }
}
