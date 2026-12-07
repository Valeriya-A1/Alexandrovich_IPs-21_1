namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        int result;
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.WriteLine("Введите корректное число.");
            Console.Write(prompt);
        }
        return result;
    }

    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    public static bool Confirm(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine()?.Trim().ToLower();
        return input is "y" or "yes" or "да" or "д";
    }
}
