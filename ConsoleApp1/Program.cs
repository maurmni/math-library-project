using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _1234;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы библиотеки ====\n");
            double x = 10, y = 4;

            TestBasicOperations(x, y);

            TestPrimeNumbers();

            TestFactorial();

            TestPowerOperations(x, y);

            TestQuadraticEquations(x, y);

            TestEdgeCases();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void TestBasicOperations(double x, double y)
        {
            Console.WriteLine("1. БАЗОВЫЕ АРИФМЕТИЧЕСКИЕ ОПЕРАЦИИ:");

            Console.WriteLine($"Сложение: {x} + {y} = {Calculator.Add(x, y)}");
            Console.WriteLine($"Вычитание: {x} - {y} = {Calculator.Subtract(x, y)}");
            Console.WriteLine($"Умножение: {x} * {y} = {Calculator.Multiply(x, y)}");

            try
            {
                Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, y)}");
                Calculator.Divide(x, 0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка деления: {ex.Message}");
            }
            Console.WriteLine();
        }

        static void TestPrimeNumbers()
        {
            Console.WriteLine("2. ПРОВЕРКА ЧИСЕЛ НА ПРОСТОТУ:");
            int[] numberToCheck = { 1, 2, 3, 4, 17, 25, 97 };
            foreach (int number in numberToCheck)
            {
                bool isPrime = Calculator.IsPrime(number);
                Console.WriteLine($"Число {number} является простым? -> {isPrime}");
            }

            try
            {
                Calculator.IsPrime(-5);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка для -5: {ex.Message}");
            }
            Console.WriteLine();
        }

        static void TestFactorial()
        {
            Console.WriteLine("3. ВЫЧИСЛЕНИЕ ФАКТОРИАЛА:");
            for (int i = 0; i <= 10; i++)
            {
                try
                {
                    Console.WriteLine($"{i}! = {Calculator.Factorial(i)}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка для {i}: {ex.Message}");
                }
            }

            try
            {
                Calculator.Factorial(-5);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка для -5: {ex.Message}");
            }

            try
            {
                Calculator.Factorial(25);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка для 25: {ex.Message}");
            }
            Console.WriteLine();
        }

        static void TestPowerOperations(double x, double y)
        {
            Console.WriteLine("4. ВОЗВЕДЕНИЕ В СТЕПЕНЬ:");
            Console.WriteLine($"{x} ^ {y} = {Calculator.Power(x, y)}");

            try
            {
                Calculator.Power(0, -1);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка возведения в степень: {ex.Message}");
            }
            Console.WriteLine();
        }

        static void TestQuadraticEquations(double x, double y)
        {
            Console.WriteLine("5. РЕШЕНИЕ КВАДРАТНЫХ УРАВНЕНИЙ:");

            Console.WriteLine("Уравнение с двумя корнями:");
            double? root1, root2;
            bool hasRoots = Calculator.SolveQuadratic(1, -3, 2, out root1, out root2);
            Console.WriteLine($"x^2 - 3x + 2 = 0 -> Корни: x1 = {root1}, x2 = {root2}");

            Console.WriteLine("\nУравнение с одним корнем:");
            hasRoots = Calculator.SolveQuadratic(1, -4, 4, out root1, out root2);
            Console.WriteLine($"x^2 - 4x + 4 = 0 -> Корень: x = {root1}");

            Console.WriteLine("\nУравнение без действительных корней:");
            hasRoots = Calculator.SolveQuadratic(1, 0, 1, out root1, out root2);
            Console.WriteLine($"x^2 + 1 = 0 -> Действительных корней: {hasRoots}");

            Console.WriteLine("\nУравнение с использованием переменных x и y:");
            hasRoots = Calculator.SolveQuadratic(1, -(x + y), x * y, out root1, out root2);
            Console.WriteLine($"x^2 - ({x}+{y})x + ({x}*{y}) = 0 -> Корни: x1 = {root1}, x2 = {root2}");
            Console.WriteLine();
        }

        static void TestEdgeCases()
        {
            Console.WriteLine("6. ТЕСТИРОВАНИЕ ГРАНИЧНЫХ СЛУЧАЕВ:");

            try
            {
                Calculator.SolveQuadratic(0, 2, 3, out var r1, out var r2);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка нулевого коэффициента: {ex.Message}");
            }

            try
            {
                Calculator.SolveQuadratic(1e-150, 1, 1, out var r1, out var r2);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка с маленьким коэффициентом: {ex.Message}");
            }

            try
            {
                Calculator.Add(double.NaN, 5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка с NaN: {ex.Message}");
            }
        }
    }
}