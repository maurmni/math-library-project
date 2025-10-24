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
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("Проверка числе на простоту");
            int[] numberToCheck = { 1, 2, 3, 4, 17, 25, 97 };
            foreach (int number in numberToCheck)
            {
                bool isPrime = Calculator.IsPrime(number);
                Console.WriteLine($"Число {number} является простым? -> {isPrime}");
            }

            Console.WriteLine("Вычисление факториала:");
            for (int i = 0; i <= x; i++)
            {
                try
                {
                    Console.WriteLine($"{i}! = {Calculator.Factorial(i)}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка для {i}: {ex.Message}");
                }
            }
            Console.WriteLine();

            Console.WriteLine($"\nВозведение в степень: {x} ^ {y} = {Calculator.Power(x,y)}"); 
            try
            {
                Calculator.Power(x, y); 
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка возведения в степень: {ex.Message}");
            }
            Console.WriteLine();

            Console.WriteLine("Решение квадратного уравнения"); 
            Console.WriteLine("\nУравнение с двумя корнями:");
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

        }
    }
}
