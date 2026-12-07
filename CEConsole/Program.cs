using System;
using System.Text;
using libCompEmp;

namespace CEConsole;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var app = new Menu();
        app.Run();
    }
}