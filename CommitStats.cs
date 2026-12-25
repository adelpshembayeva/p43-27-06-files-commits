static class CommitStats
{
    // Условие: README.md, пункт 3.
    public static Dictionary<string, int> ByAuthor(List<Commit> commits)
    {
        Dictionary<string, int> result = new Dictionary<string, int>();

        foreach (Commit commit in commits)
        {
            if (result.ContainsKey(commit.Author))
                result[commit.Author]++;
            else
                result[commit.Author] = 1;
        }

        return result;
    }

    // Условие: README.md, пункт 4.
    public static int BusiestHour(List<Commit> commits)
    {
        int[] hours = new int[24];

        foreach (Commit commit in commits)
        {
            hours[commit.Hour]++;
        }

        int max = 0;
        int bestHour = -1;

        for (int i = 0; i < 24; i++)
        {
            if (hours[i] > max)
            {
                max = hours[i];
                bestHour = i;
            }
        }

        return bestHour;
    }
}