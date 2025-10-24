using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace MathLibrary
{
    public static class Calculator
    {

        // математические константы для точных сравнений
        private const double eps = 1e-12;
        private const int max_factorial = 20;
        private const double max_reas = 1e+100;

        // кэш факториалов для мгновенного доступа (O(1) вместо O(n))
        private static readonly long[] _factorialCache = PrecomputeFactorials();

        // кэш малых простых чисел для быстрой проверки
        private static readonly HashSet<int> _smallPrimes = new HashSet<int>
        {
            2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37
        };

        public static double Add(double a, double b)
        {
            ValidateNumber(a, nameof(a));
            ValidateNumber(b, nameof(b));

            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            ValidateNumber(a, nameof(a));
            ValidateNumber(b, nameof(b));

            return a - b;
        }
        
        public static double Multiply(double a, double b)
        {
            ValidateNumber(a, nameof(a));
            ValidateNumber(b, nameof(b));

            // быстрая проверка на потенциальное переполнение
            if (a != 0 && b != 0 && Math.Abs(a) > double.MaxValue / Math.Abs(b))
                throw new OverflowException("Результат умножения превышает допустимый диапазон");

            return a * b;
        }

        public static double Divide(double a, double b)
        {
            ValidateNumber(a, nameof(a));
            ValidateNumber(b, nameof(b));

            // использование eps для численно стабильной проверки на ноль
            if (Math.Abs(b) < eps)
            {
                if (Math.Abs(a) < eps)
                    throw new InvalidOperationException("Результат деления 0/0 неопределен");

                throw new DivideByZeroException(
                    a > 0 ? "Деление положительного числа на ноль" : "Деление отрицательного числа на ноль");
            }

            return a / b;
        }

        public static bool IsPrime(int n)
        {
            if (n < 2) return false;

            // проверка четности
            if (n != 2 && (n & 1) == 0) return false;
            if (n <= 37) return _smallPrimes.Contains(n);

            // проверка делителей (только нечетные числа до корень n)
            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
            {
                if (n % i == 0) return false;
            }

            return true;
        }

        public static double Power(double number, double power)
        {
            ValidateNumber(number, nameof(number));
            ValidateNumber(power, nameof(power));

            // обработка частных случаев
            if (Math.Abs(number) < eps)
            {
                if (power <= 0)
                    throw new ArgumentException("Ноль нельзя возводить в неположительную степень");
                return 0;
            }

            if (Math.Abs(power) < eps) return 1; // x^0 = 1
            if (Math.Abs(power - 1) < eps) return number; // x^1 = x
            if (Math.Abs(power - 2) < eps) return number * number; // x^2 

            // проверка для отрицательного основания и дробной степени
            if (number < 0 && Math.Abs(power - Math.Truncate(power)) > eps)
                throw new ArgumentException("Отрицательное число нельзя возводить в дробную степень");

            try
            {
                return Math.Pow(number, power);
            }
            catch (OverflowException)
            {
                throw new OverflowException($"Результат возведения {number} в степень {power} превышает диапазон");
            }
        }

        public static long Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n), n,
                    "Факториал определен только для неотрицательных чисел");

            if (n > max_factorial)
                throw new ArgumentOutOfRangeException(nameof(n), n,
                    $"Факториал для n > {max_factorial} вызывает переполнение");

            return _factorialCache[n];
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            ValidateNumber(a, nameof(a));
            ValidateNumber(b, nameof(b));
            ValidateNumber(c, nameof(c));

            // проверка на линейное уравнение
            if (Math.Abs(a) < eps)
            {
                throw new ArgumentException(
                    "Коэффициент 'a' не может быть нулевым для квадратного уравнения. " +
                    $"Получено: a={a}, b={b}, c={c}");
            }

            // проверка на диапазон коэффициентов
            if (Math.Abs(a) < 1e-100 || Math.Abs(b) > max_reas || Math.Abs(c) > max_reas)
            {
                throw new ArgumentException("Коэффициенты выходят за пределы разумного диапазона для вычислений");
            }

            // вычисление дискриминанта с учетом численной стабильности
            double discriminant = b * b - 4 * a * c;

            // учет погрешности вычислений с помощью eps
            if (discriminant < -eps)
            {
                return false; // действительных корней нет
            }

            if (Math.Abs(discriminant) < eps)
            {
                // один корень (дискриминант ≈ 0)
                double root = -b / (2 * a);
                if (IsValidRoot(root))
                {
                    x1 = root;
                    x2 = root;
                    return true;
                }
                return false;
            }

            // два корня - стабильная формулу
            double sqrtD = Math.Sqrt(discriminant);

            // выбор формулы в зависимости от знака b для улучшения численной стабильности
            if (b >= 0)
            {
                x1 = (-b - sqrtD) / (2 * a);
                x2 = (2 * c) / (-b - sqrtD);
            }
            else
            {
                x1 = (2 * c) / (-b + sqrtD);
                x2 = (-b + sqrtD) / (2 * a);
            }

            // проверка корректности вычисленных корней
            if (IsValidRoot(x1.Value) && IsValidRoot(x2.Value))
            {
                return true;
            }

            x1 = null;
            x2 = null;
            return false;
        }

        // вычисление квадратного корня с улучшенной валидацией
        public static double SquareRoot(double number)
        {
            ValidateNumber(number, nameof(number));

            if (number < 0)
                throw new ArgumentOutOfRangeException(nameof(number), number,
                    "Квадратный корень из отрицательного числа не поддерживается");

            // проверка частных случаев
            if (Math.Abs(number) < eps) return 0;
            if (Math.Abs(number - 1) < eps) return 1;

            return Math.Sqrt(number);
        }

        private static void ValidateNumber(double number, string paramName)
        {
            if (double.IsNaN(number))
                throw new ArgumentException($"{paramName} не является числом", paramName);

            if (double.IsInfinity(number))
                throw new ArgumentException($"{paramName} является бесконечностью", paramName);
        }

        private static bool IsValidRoot(double root)
        {
            return !double.IsInfinity(root) && !double.IsNaN(root);
        }

        private static long[] PrecomputeFactorials()
        {
            var factorials = new long[max_factorial + 1];
            factorials[0] = 1;

            try
            {
                for (int i = 1; i <= max_factorial; i++)
                {
                    factorials[i] = checked(factorials[i - 1] * i);
                }
            }
            catch (OverflowException)
            {
                throw new InvalidOperationException("Ошибка при создании кэша факториалов");
            }

            return factorials;
        }

    }
}