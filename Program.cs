// Запуск программы.
// Этот файл НЕ МЕНЯТЬ.

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // История своего форка: dotnet run -- log.txt
        if (args.Length > 0)
        {
            Report.Print(args[0]);
            return;
        }

        Checks.Run();
        Console.WriteLine();
        Report.Print(Path.Combine(AppContext.BaseDirectory, "data", "sample-log.txt"));
    }
}
