// ГОТОВЫЙ КЛАСС: один коммит из истории.
// Этот файл НЕ МЕНЯТЬ.

public class Commit
{
    public string Author { get; }
    public string Date { get; }      // "28.11.2026"
    public int Hour { get; }         // 0–23
    public string Message { get; }

    public Commit(string author, string date, int hour, string message)
    {
        Author = author;
        Date = date;
        Hour = hour;
        Message = message;
    }

    public override string ToString() => $"{Author}, {Date}, {Hour} ч: {Message}";
}
