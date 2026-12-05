using System;
using CalculationLib; 

namespace CalculationApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            double a = 10;
            double b = 5;

            Console.WriteLine("=== Проверка библиотеки CalculationLib ===");
            Console.WriteLine($"{a} + {b} = {calc.Plus(a, b)}");
            Console.WriteLine($"{a} - {b} = {calc.Minus(a, b)}");
            Console.WriteLine($"{a} * {b} = {calc.Multiply(a, b)}");
            Console.WriteLine($"{a} / {b} = {calc.Divide(a, b)}");

            Console.WriteLine("\n=== Проверка деления на ноль ===");
            try
            {
                Console.WriteLine(calc.Divide(a, 0));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.ReadLine(); 
        }
    }
}
