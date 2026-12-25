// Проверки решения.
// Этот файл НЕ МЕНЯТЬ.

static class Checks
{
    public static void Run()
    {
        Check("ParseLine(обычный коммит)", Text(CommitParser.ParseLine("Анна|28.11.2026 09:05|Решение")), "Анна, 28.11.2026, 9 ч: Решение");
        Check("ParseLine(в сообщении есть |)", Text(CommitParser.ParseLine("Анна|28.11.2026 23:59|a | b|c")), "Анна, 28.11.2026, 23 ч: a | b|c");
        Check("ParseLine(пустое сообщение)", Text(CommitParser.ParseLine("Анна|28.11.2026 00:10|")), "Анна, 28.11.2026, 0 ч: ");
        Check("ParseLine(нет сообщения)", Text(CommitParser.ParseLine("Анна|28.11.2026 09:05")), "null");
        Check("ParseLine(нет времени)", Text(CommitParser.ParseLine("Анна|28.11.2026|Решение")), "null");
        Check("ParseLine(час не число)", Text(CommitParser.ParseLine("Анна|28.11.2026 xx:05|Решение")), "null");
        Check("ParseLine(час 24)", Text(CommitParser.ParseLine("Анна|28.11.2026 24:05|Решение")), "null");
        Check("ParseLine(пустая строка)", Text(CommitParser.ParseLine("")), "null");

        string path = Path.Combine(Path.GetTempPath(), $"p43-{Guid.NewGuid()}.txt");
        File.WriteAllLines(path, new[] { "Анна|28.11.2026 09:05|Два", "мусор", "Олег|27.11.2026 10:00|Один" });
        Check("Load(файл с мусором)", string.Join(" / ", LogFile.Load(path)), "Анна, 28.11.2026, 9 ч: Два / Олег, 27.11.2026, 10 ч: Один");
        File.Delete(path);
        Check("Load(файла нет)", LogFile.Load(path).Count.ToString(), "0");

        List<Commit> commits = new List<Commit> { C("Олег", 13), C("Анна", 9), C("Олег", 9), C("Олег", 13), C("Анна", 20) };
        Check("ByAuthor(Олег 3, Анна 2)", Text(CommitStats.ByAuthor(commits)), "Анна: 2, Олег: 3");
        Check("ByAuthor(пусто)", Text(CommitStats.ByAuthor(new List<Commit>())), "");
        Check("BusiestHour(13, 9, 9, 13, 20)", CommitStats.BusiestHour(commits).ToString(), "9");
        Check("BusiestHour(0, 0, 5)", CommitStats.BusiestHour(new List<Commit> { C("А", 0), C("А", 0), C("А", 5) }).ToString(), "0");
        Check("BusiestHour(23)", CommitStats.BusiestHour(new List<Commit> { C("А", 23) }).ToString(), "23");
        Check("BusiestHour(пусто)", CommitStats.BusiestHour(new List<Commit>()).ToString(), "-1");
    }

    static Commit C(string author, int hour) => new Commit(author, "28.11.2026", hour, "");

    static string Text(Commit? commit) => commit == null ? "null" : commit.ToString();

    // Словарь одной строкой, ключи по алфавиту.
    static string Text(Dictionary<string, int> d) =>
        string.Join(", ", d.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => $"{p.Key}: {p.Value}"));

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}
