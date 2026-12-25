static class LogFile
{
    // Условие: README.md, пункт 2.
    public static List<Commit> Load(string path)
    {
        List<Commit> commits = new List<Commit>();

        if (!File.Exists(path))
            return commits;

        foreach (string line in File.ReadAllLines(path))
        {
            Commit? commit = CommitParser.ParseLine(line);

            if (commit != null)
                commits.Add(commit);
        }

        return commits;
    }
}