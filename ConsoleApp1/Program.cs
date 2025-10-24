using System;
using System.Diagnostics;
using MathLibrary;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ОПТИМИЗИРОВАННАЯ МАТЕМАТИЧЕСКАЯ БИБЛИОТЕКА ===\n");

            // демонстрация производительности с замерами времени
            MeasurePerformance("Базовые операции", TestBasicOperations);
            MeasurePerformance("Проверка простых чисел", TestPrimeNumbers);
            MeasurePerformance("Вычисление факториалов", TestFactorial);
            MeasurePerformance("Возведение в степень", TestPowerOperations);
            MeasurePerformance("Квадратные уравнения", TestQuadraticEquations);
            MeasurePerformance("Граничные случаи", TestEdgeCases);

            Console.WriteLine("\nНажмите любую клавишу для выхода");
            Console.ReadKey();
        }

        static void MeasurePerformance(string testName, Action action)
        {
            var timer = Stopwatch.StartNew();
            Console.WriteLine($"\n{testName}:");
            Console.WriteLine(new string('─', 50));

            action();

            timer.Stop();
            Console.WriteLine($"Выполнено за {timer.Elapsed.TotalMilliseconds:F3} мс\n");
        }

        static void TestBasicOperations()
        {
            double x = 10, y = 4;

            Console.WriteLine($"Сложение: {x} + {y} = {Calculator.Add(x, y)}");
            Console.WriteLine($"Вычитание: {x} - {y} = {Calculator.Subtract(x, y)}");
            Console.WriteLine($"Умножение: {x} × {y} = {Calculator.Multiply(x, y)}");
            Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, y)}");

            // тест обработки ошибок
            try
            {
                Calculator.Divide(5, 0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Обработка ошибки: {ex.Message}");
            }
        }

        static void TestPrimeNumbers()
        {
            int[] numbers = { 1, 2, 3, 4, 17, 25, 97, 100, 101, 9973 };

            foreach (int number in numbers)
            {
                bool isPrime = Calculator.IsPrime(number);
                Console.WriteLine($"Число {number,4} → {(isPrime ? "Простое" : "Составное")}");
            }
        }

        static void TestFactorial()
        {
            // демонстрация быстрого доступа через кэш
            for (int i = 0; i <= 10; i += 2)
            {
                long result = Calculator.Factorial(i);
                Console.WriteLine($"{i,2}! = {result,19}");
            }

            // тест граничных значений
            try
            {
                Calculator.Factorial(25);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Граничное значение: {ex.Message}");
            }
        }

        static void TestPowerOperations()
        {
            var tests = new (double num, double pow)[]
            {
                (2, 3), // обычное возведение
                (5, 0), // нулевая степень
                (16, 0.5), // квадратный корень
                (10, -2), // отрицательная степень
                (2, 10) // степень 10
            };

            foreach (var (num, pow) in tests)
            {
                double result = Calculator.Power(num, pow);
                Console.WriteLine($"{num,4} ^ {pow,5} = {result,15:F6}");
            }
        }

        static void TestQuadraticEquations()
        {
            var equations = new (double a, double b, double c, string desc)[]
            {
                (1, -3, 2, "x² - 3x + 2 = 0"), // два корня
                (1, -4, 4, "x² - 4x + 4 = 0"), // один корень
                (1, 0, 1, "x² + 1 = 0"), // нет корней
                (2, -11, 12, "2x² - 11x + 12 = 0") // два корня
            };

            foreach (var (a, b, c, desc) in equations)
            {
                bool hasRoots = Calculator.SolveQuadratic(a, b, c, out double? x1, out double? x2);
                Console.WriteLine($"{desc,-25} → {FormatQuadraticResult(hasRoots, x1, x2)}");
            }
        }

        static string FormatQuadraticResult(bool hasRoots, double? x1, double? x2)
        {
            if (!hasRoots) return "Нет действительных корней";
            if (Math.Abs(x1.Value - x2.Value) < 1e-10)
                return $"x = {x1:F4}";
            return $"x₁ = {x1:F4}, x₂ = {x2:F4}";
        }

        static void TestEdgeCases()
        {
            Console.WriteLine("Тестирование граничных случаев:");

            // тест большого простого числа
            int largePrime = 999983;
            bool isPrime = Calculator.IsPrime(largePrime);
            Console.WriteLine($"Большое простое число {largePrime}: {isPrime}");

            try
            {
                Calculator.Power(0, -1);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Специальный случай: {ex.Message}");
            }

            // проверка квадратного корня
            try
            {
                Calculator.SquareRoot(-1);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Корень из отрицательного: {ex.Message}");
            }
        }
    }
}