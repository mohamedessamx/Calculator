using System;
using System.Globalization;

namespace CalculatorConsole;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "CalculatorConsole (.NET 8)";
        Console.Clear();
        Console.WriteLine("=== CalculatorConsole (.NET 8) ===");
        Console.WriteLine("Supported operations: +  -  *  /");
        Console.WriteLine("Enter expressions like: 12.5 * 3");
        Console.WriteLine("Type 'exit' to quit.");
        Console.WriteLine();

        while (true)
        {
            Console.Write("Input> ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) { continue; }
            if (string.Equals(input.Trim(), "exit", StringComparison.OrdinalIgnoreCase)) break;

            try
            {
                var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 3) throw new Exception("Use format: <number> <op> <number>");

                var a = ParseDecimal(parts[0]);
                var op = parts[1];
                var b = ParseDecimal(parts[2]);

                decimal result = op switch
                {
                    "+" => a + b,
                    "-" => a - b,
                    "*" => a * b,
                    "/" => b == 0 ? throw new DivideByZeroException() : a / b,
                    _   => throw new Exception("Unknown operator. Use one of + - * /")
                };

                Console.WriteLine($"= {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    static decimal ParseDecimal(string s)
    {
        if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
            return v;
        throw new Exception($"Not a valid number: {s}");
    }
}
