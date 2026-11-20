#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AOUpdate.Core
{
    /// <summary>Estadísticas de commits locales, sin modificar el repositorio.</summary>
    public static class GitRepositoryStatistics
    {
        public sealed class Commit
        {
            public string Sha { get; }
            public string Author { get; }
            public string Email { get; }
            public DateTime Date { get; }
            public int ParentCount { get; }
            public Commit(string sha, string author, string email, DateTime date, int parentCount)
            { Sha = sha; Author = author; Email = email; Date = date; ParentCount = parentCount; }
        }

        public sealed class AuthorCount
        {
            public string Name { get; }
            public string Email { get; }
            public int Count { get; }
            public AuthorCount(string name, string email, int count)
            { Name = name; Email = email; Count = count; }
        }

        public sealed class MonthCount
        {
            public DateTime Month { get; }
            public int Count { get; }
            public MonthCount(DateTime month, int count) { Month = month; Count = count; }
        }

        public sealed class Summary
        {
            public int Total { get; }
            public int MergeCount { get; }
            public int ActiveDays { get; }
            public int AuthorsCount => Authors.Count;
            public IReadOnlyList<AuthorCount> Authors { get; }
            public IReadOnlyList<MonthCount> Months { get; }
            public Summary(int total, int mergeCount, int activeDays,
                IReadOnlyList<AuthorCount> authors, IReadOnlyList<MonthCount> months)
            { Total = total; MergeCount = mergeCount; ActiveDays = activeDays; Authors = authors; Months = months; }
        }

        // git log --all --date=short --pretty=format:%H%x1f%an%x1f%ae%x1f%ad%x1f%P%x1e
        // Delimitadores de control para tolerar espacios, tabulaciones y comas en nombres.
        public static IReadOnlyList<Commit> Parse(string? output)
        {
            var result = new List<Commit>();
            if (string.IsNullOrEmpty(output)) return result;
            var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var record in output.Split('\u001e'))
            {
                var fields = record.Trim('\r', '\n', ' ').Split('\u001f');
                if (fields.Length != 5 || fields[0].Length != 40 || !fields[0].All(Uri.IsHexDigit)) continue;
                if (!DateTime.TryParseExact(fields[3], "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var date)) continue;
                if (!unique.Add(fields[0])) continue;
                int parents = fields[4].Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                result.Add(new Commit(fields[0], fields[1], fields[2], date, parents));
            }
            return result;
        }

        public static Summary Calculate(IEnumerable<Commit> commits, DateTime today)
        {
            var data = commits.ToList();
            var authors = data.GroupBy(c => string.IsNullOrWhiteSpace(c.Email) ? c.Author.Trim() : c.Email.Trim(),
                StringComparer.OrdinalIgnoreCase)
                .Select(g => new AuthorCount(g.OrderByDescending(c => c.Date).First().Author.Trim(),
                    g.First().Email.Trim(), g.Count()))
                .OrderByDescending(a => a.Count).ThenBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            var firstMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-11);
            var countByMonth = data.Where(c => c.Date >= firstMonth && c.Date < firstMonth.AddMonths(12))
                .GroupBy(c => new DateTime(c.Date.Year, c.Date.Month, 1))
                .ToDictionary(g => g.Key, g => g.Count());
            var months = Enumerable.Range(0, 12).Select(i => firstMonth.AddMonths(i))
                .Select(m => new MonthCount(m, countByMonth.TryGetValue(m, out var n) ? n : 0))
                .ToArray();
            return new Summary(data.Count, data.Count(c => c.ParentCount >= 2),
                data.Select(c => c.Date.Date).Distinct().Count(), authors, months);
        }
    }
}
