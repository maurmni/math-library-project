using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1234
{
    public class Calculator
    {
        public static double Add(double a, double b) //сложение 
        {
            // проверка на не числа
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Один или оба аргумента не являются числами (NaN)");

            if (double.IsInfinity(a) || double.IsInfinity(b))
                throw new ArgumentException("Один или оба аргумента являются бесконечностью");

            return a + b;
        }

        public static double Subtract(double a, double b) //вычитание 
        {
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Один или оба аргумента не являются числами (NaN)");

            if (double.IsInfinity(a) || double.IsInfinity(b))
                throw new ArgumentException("Один или оба аргумента являются бесконечностью");

            return a - b;
        }

        public static double Multiply(double a, double b) // умножение 
        {
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Один или оба аргумента не являются числами (NaN)");

            if (double.IsInfinity(a) || double.IsInfinity(b))
                throw new ArgumentException("Один или оба аргумента являются бесконечностью");

            // проверка на переполнение при умножении
            if (a != 0 && b != 0 && Math.Abs(a) > double.MaxValue / Math.Abs(b))
                throw new OverflowException("Результат умножения превышает допустимый диапазон");

            return a * b;
        }

        public static double Divide(double a, double b) //деление 
        {
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Один или оба аргумента не являются числами (NaN)");

            if (double.IsInfinity(a) || double.IsInfinity(b))
                throw new ArgumentException("Один или оба аргумента являются бесконечностью");

            if (b == 0)
            {
                if (a == 0)
                    throw new InvalidOperationException("Результат деления 0/0 неопределен");
                else if (a > 0)
                    throw new DivideByZeroException("Попытка деления положительного числа на ноль");
                else
                    throw new DivideByZeroException("Попытка деления отрицательного числа на ноль");
            }

            return a / b;
        }

        public static bool IsPrime(int n) //вычисление простое число или нет 
        {
            // проверка на минимальное значение
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), "Число для проверки на простоту не может быть отрицательным");

            if (n <= 1)
                return false;

            if (n == 2 || n == 3)
                return true;

            if (n % 2 == 0 || n % 3 == 0)
                return false;

            for (int i = 5; i * i <= n; i += 6)
            {
                if (n % i == 0 || n % (i + 2) == 0)
                    return false;
            }

            return true;
        }

        public static double Power(double number, double power) //возведение в степень 
        {
            if (double.IsNaN(number) || double.IsNaN(power))
                throw new ArgumentException("Один или оба аргумента не являются числами (NaN)");

            if (double.IsInfinity(number) || double.IsInfinity(power))
                throw new ArgumentException("Один или оба аргумента являются бесконечностью");

            if (number == 0 && power <= 0)
                throw new ArgumentException("Ноль нельзя возводить в неположительную степень. Результат неопределен.");

            if (number < 0 && Math.Abs(power - (int)power) > 1e-10)
                throw new ArgumentException("Отрицательное число нельзя возводить в дробную степень");

            try
            {
                return Math.Pow(number, power);
            }
            catch (OverflowException)
            {
                throw new OverflowException($"Результат возведения {number} в степень {power} превышает допустимый диапазон");
            }
        }

        public static long Factorial(int n) // вычисление факториала 
        {
            if (n < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n), n,
                    "Факториал определен только для неотрицательных целых чисел. " +
                    $"Получено значение: {n}");
            }

            if (n > 20)
            {
                throw new ArgumentOutOfRangeException(nameof(n), n,
                    $"Факториал для n > 20 может вызвать переполнение типа long. " +
                    $"Максимальное допустимое значение: 20, получено: {n}");
            }

            long result = 1;
            try
            {
                for (int i = 2; i <= n; i++)
                {
                    result = checked(result * i); // проверка на переполнение
                }
            }
            catch (OverflowException)
            {
                throw new OverflowException(
                    $"Произошло переполнение при вычислении факториала для n = {n}. " +
                    "Результат превышает максимальное значение типа long.");
            }

            return result;
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2) // решение квадратных уравнений 
        {
            x1 = null;
            x2 = null;

            if (double.IsNaN(a) || double.IsNaN(b) || double.IsNaN(c))
                throw new ArgumentException("Коэффициенты уравнения не могут быть NaN");

            if (double.IsInfinity(a) || double.IsInfinity(b) || double.IsInfinity(c))
                throw new ArgumentException("Коэффициенты уравнения не могут быть бесконечностью");

            if (a == 0)
            {
                throw new ArgumentException(
                    "Коэффициент 'a' не может быть равен нулю для квадратного уравнения. " +
                    "Это линейное уравнение, а не квадратное. " +
                    $"Полученные коэффициенты: a={a}, b={b}, c={c}");
            }

            if (Math.Abs(a) < 1e-100 || Math.Abs(b) > 1e+100 || Math.Abs(c) > 1e+100)
            {
                throw new ArgumentException(
                    "Коэффициенты уравнения выходят за пределы разумного диапазона для численного решения. " +
                    $"a={a}, b={b}, c={c}");
            }

            try
            {
                double discriminant = b * b - 4 * a * c; // вычисление дискриминанта 

                // учет ошибок округления для дискриминанта
                if (discriminant < -1e-10) 
                {
                    return false; 
                }
                else if (Math.Abs(discriminant) < 1e-10) 
                {
                    x1 = -b / (2 * a);
                    x2 = x1;

                    if (double.IsInfinity((double)x1) || double.IsNaN((double)x1))
                        throw new ArithmeticException("Вычисленный корень уравнения некорректен");

                    return true;
                }
                else
                {
                    double sqrtDiscriminant = Math.Sqrt(discriminant);
                    x1 = (-b + sqrtDiscriminant) / (2 * a);
                    x2 = (-b - sqrtDiscriminant) / (2 * a);

                    if (double.IsInfinity((double)x1) || double.IsNaN((double)x1) ||
                        double.IsInfinity((double)x2) || double.IsNaN((double)x2))
                        throw new ArithmeticException("Вычисленные корни уравнения некорректны");

                    return true;
                }
            }
            catch (OverflowException)
            {
                throw new ArithmeticException(
                    "Произошло переполнение при вычислении корней квадратного уравнения. " +
                    "Коэффициенты слишком большие.");
            }
        }
    }
}