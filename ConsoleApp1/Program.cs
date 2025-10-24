using System;
using System.Diagnostics;
using System.Text;
using MathLibrary;

namespace ConsoleApp1
{
    internal class Program
    {
        private const int ITERATIONS = 100000;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== МАТЕМАТИЧЕСКАЯ БИБЛИОТЕКА ===\n");

            RunBenchmark("Геометрия", BenchmarkGeometry);
            RunBenchmark("Температуры", BenchmarkTemperatures);
            RunBenchmark("Простые числа", BenchmarkPrimes);
            RunBenchmark("Факториалы", BenchmarkFactorials);
            RunBenchmark("Квадратные уравнения", BenchmarkQuadratic);

            Console.WriteLine("\nВсе тесты завершены!");
            Console.ReadKey();
        }

        static void RunBenchmark(string name, Action benchmark)
        {
            var sw = Stopwatch.StartNew();
            Console.WriteLine($"\n{name}:");
            Console.WriteLine(new string('─', 40));

            benchmark();

            sw.Stop();
            Console.WriteLine($"Время: {sw.Elapsed.TotalMilliseconds:F2}мс");
        }

        static void BenchmarkGeometry()
        {
            double total = 0;

            for (int i = 0; i < ITERATIONS; i++)
            {
                total += Calculator.CircleArea(i % 10 + 1);
                total += Calculator.Hypotenuse(i % 5 + 1, i % 3 + 1);
                total += Calculator.RightTriangleArea(i % 4 + 1, i % 6 + 1);
            }

            Console.WriteLine($"Обработано {ITERATIONS * 3} операций");
            Console.WriteLine($"Контрольная сумма: {total:F2}");
        }

        static void BenchmarkTemperatures()
        {
            double total = 0;

            for (int i = 0; i < ITERATIONS; i++)
            {
                double temp = i % 50 - 25;
                total += Calculator.CelsiusToFahrenheit(temp);
                total += Calculator.FahrenheitToCelsius(temp + 32);
                total += Calculator.CelsiusToKelvin(temp);
            }

            Console.WriteLine($"Обработано {ITERATIONS * 3} конвертаций");
            Console.WriteLine($"Контрольная сумма: {total:F2}");
        }

        static void BenchmarkPrimes()
        {
            int primeCount = 0;

            for (int i = 0; i < ITERATIONS; i++)
            {
                if (Calculator.IsPrime(i % 1000 + 2))
                    primeCount++;
            }

            Console.WriteLine($"Проверено {ITERATIONS} чисел");
            Console.WriteLine($"Найдено простых: {primeCount}");
        }

        static void BenchmarkFactorials()
        {
            long total = 0;

            for (int i = 0; i < ITERATIONS; i++)
            {
                total += Calculator.Factorial(i % 11); // 0-10 для избежания переполнения
            }

            Console.WriteLine($"Вычислено {ITERATIONS} факториалов");
            Console.WriteLine($"Контрольная сумма: {total}");
        }

        static void BenchmarkQuadratic()
        {
            int solutionsFound = 0;

            for (int i = 1; i < ITERATIONS / 10; i++)
            {
                if (Calculator.SolveQuadratic(1, i % 10 - 5, i % 8 - 4, out double x1, out double x2))
                    solutionsFound++;
            }

            Console.WriteLine($"Решено {ITERATIONS / 10} уравнений");
            Console.WriteLine($"Найдено решений: {solutionsFound}");
        }
    }
}