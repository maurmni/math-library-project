using System;
using System.Diagnostics;
using MathLibrary;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== РАСШИРЕННАЯ МАТЕМАТИЧЕСКАЯ БИБЛИОТЕКА ===\n");

            MeasurePerformance("Геометрические вычисления", TestGeometryFunctions);
            MeasurePerformance("Конвертация температур", TestTemperatureConversions);
            MeasurePerformance("Базовые операции", TestBasicOperations);
            MeasurePerformance("Проверка простых чисел", TestPrimeNumbers);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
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

        static void TestGeometryFunctions()
        {
            Console.WriteLine("ГЕОМЕТРИЧЕСКИЕ ВЫЧИСЛЕНИЯ\n");

            // тестирование площади круга
            double[] radii = { 0, 1, 5, 10, 2.5 };
            foreach (double radius in radii)
            {
                double area = Calculator.CircleArea(radius);
                double circumference = Calculator.CircleCircumference(radius);
                Console.WriteLine($"Круг r={radius}: Площадь = {area:F2}, Длина окружности = {circumference:F2}");
            }

            Console.WriteLine();

            // тестирование гипотенузы и площади треугольников
            var triangles = new (double a, double b)[]
            {
                (3, 4),     // Классический треугольник 3-4-5
                (6, 8),     // Увеличенный 3-4-5
                (1, 1),     // Равнобедренный
                (5, 12)     // Треугольник 5-12-13
            };

            foreach (var (a, b) in triangles)
            {
                double hypotenuse = Calculator.Hypotenuse(a, b);
                double area = Calculator.RightTriangleArea(a, b);
                Console.WriteLine($"Треугольник {a}*{b}: Гипотенуза = {hypotenuse:F2}, Площадь = {area:F2}");
            }

            // Тест обработки ошибок
            try
            {
                Calculator.CircleArea(-5);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
            }
        }

        static void TestTemperatureConversions()
        {
            Console.WriteLine("КОНВЕРТАЦИЯ ТЕМПЕРАТУР\n");

            // тестирование конвертации Цельсий ↔ Фаренгейт
            double[] celsiusTemps = { -40, -20, 0, 20, 37, 100 };
            Console.WriteLine("Цельсий в Фаренгейт:");
            foreach (double celsius in celsiusTemps)
            {
                double fahrenheit = Calculator.CelsiusToFahrenheit(celsius);
                Console.WriteLine($"  {celsius,6:##0.0}°C = {fahrenheit,6:##0.0}°F");
            }

            Console.WriteLine("\nФаренгейт в Цельсий:");
            double[] fahrenheitTemps = { -40, 0, 32, 68, 98.6, 212 };
            foreach (double fahrenheit in fahrenheitTemps)
            {
                double celsius = Calculator.FahrenheitToCelsius(fahrenheit);
                Console.WriteLine($"  {fahrenheit,6:##0.0}°F = {celsius,6:##0.0}°C");
            }

            Console.WriteLine("\nЦельсий в Кельвин:");
            double[] kelvinTests = { -273.15, -100, 0, 25, 100 };
            foreach (double celsius in kelvinTests)
            {
                try
                {
                    double kelvin = Calculator.CelsiusToKelvin(celsius);
                    Console.WriteLine($"  {celsius,8:##0.00}°C = {kelvin,8:##0.00}K");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"  {celsius,8:##0.00}°C = {ex.Message}");
                }
            }

            // демонстрация полного цикла конвертации
            Console.WriteLine("\nПолный цикл конвертации:");
            double originalCelsius = 25.0;
            double toFahrenheit = Calculator.CelsiusToFahrenheit(originalCelsius);
            double toKelvin = Calculator.CelsiusToKelvin(originalCelsius);
            double backToCelsius = Calculator.FahrenheitToCelsius(toFahrenheit);

            Console.WriteLine($"{originalCelsius}°C → {toFahrenheit:##0.0}°F → {backToCelsius:##0.0}°C");
            Console.WriteLine($"{originalCelsius}°C → {toKelvin:##0.2}K");
        }

        static void TestBasicOperations()
        {
            Console.WriteLine("БАЗОВЫЕ МАТЕМАТИЧЕСКИЕ ОПЕРАЦИИ\n");

            double x = 15, y = 3;
            Console.WriteLine($"{x} + {y} = {Calculator.Add(x, y)}");
            Console.WriteLine($"{x} - {y} = {Calculator.Subtract(x, y)}");
            Console.WriteLine($"{x} × {y} = {Calculator.Multiply(x, y)}");
            Console.WriteLine($"{x} ÷ {y} = {Calculator.Divide(x, y)}");
            Console.WriteLine($"{x} ^ {y} = {Calculator.Power(x, y)}");
        }

        static void TestPrimeNumbers()
        {
            Console.WriteLine("ПРОВЕРКА ПРОСТЫХ ЧИСЕЛ\n");

            int[] numbers = { 2, 3, 4, 17, 25, 97, 100, 101 };
            foreach (int number in numbers)
            {
                bool isPrime = Calculator.IsPrime(number);
                Console.WriteLine($"{number,4} → {(isPrime ? "Простое" : "Составное")}");
            }
        }
    }
}