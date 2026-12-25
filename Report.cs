// Печать итогов после проверок.
// Этот файл НЕ МЕНЯТЬ.

static class Report
{
    public static void Print(string path)
    {
        List<Commit> commits = LogFile.Load(path);
        Console.WriteLine($"Файл {Path.GetFileName(path)}, коммитов: {commits.Count}");
        foreach (var author in CommitStats.ByAuthor(commits).OrderBy(a => a.Key, StringComparer.Ordinal))
            Console.WriteLine($"{author.Key}: {author.Value}");
        Console.WriteLine($"Чаще всего коммитят в {CommitStats.BusiestHour(commits)} ч");
        Console.WriteLine($"Ночью (с 22 до 6): {commits.Count(c => c.Hour >= 22 || c.Hour < 6)}");
    }
}
