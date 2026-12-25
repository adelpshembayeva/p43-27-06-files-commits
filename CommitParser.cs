static class CommitParser
{
    // Условие: README.md, пункт 1.
    public static Commit? ParseLine(string line)
    {
        string[] parts = line.Split('|', 3);

        if (parts.Length < 3)
            return null;

        string[] dateTime = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (dateTime.Length < 2)
            return null;

        string[] time = dateTime[1].Split(':');

        if (!int.TryParse(time[0], out int hour))
            return null;

        if (hour < 0 || hour > 23)
            return null;

        return new Commit(parts[0], dateTime[0], hour, parts[2]);
    }
}