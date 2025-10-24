using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace MathLibrary
{
    public static class Calculator
    {

        // математические константы для точных сравнений
        private const double EPSILON = 1e-12;
        private const int MAX_FACTORIAL = 20;
        private const double MAX_REASONABLE_VALUE = 1e+100;
        private const double PI = Math.PI;

        // кэш факториалов для мгновенного доступа
        private static readonly long[] _factorialCache = PrecomputeFactorials();

        // кэш малых простых чисел для быстрой проверки
        private static readonly HashSet<int> _smallPrimes = new HashSet<int>
        {
            2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37
        };

        public static double CircleArea(double radius)
        {
            ValidateNumber(radius, nameof(radius));

            if (radius < 0)
                throw new ArgumentOutOfRangeException(nameof(radius), radius,
                    "Радиус круга не может быть отрицательным");

            if (radius > MAX_REASONABLE_VALUE)
                throw new ArgumentOutOfRangeException(nameof(radius), radius,
                    "Радиус слишком большой для вычислений");

            return PI * radius * radius;
        }

        public static double CircleCircumference(double radius)
        {
            ValidateNumber(radius, nameof(radius));

            if (radius < 0)
                throw new ArgumentOutOfRangeException(nameof(radius), radius,
                    "Радиус окружности не может быть отрицательным");

            return 2 * PI * radius;
        }

        public static double Hypotenuse(double a, double b)
        {
            ValidateNumber(a, nameof(a));
            ValidateNumber(b, nameof(b));

            if (a < 0 || b < 0)
                throw new ArgumentOutOfRangeException(a < 0 ? nameof(a) : nameof(b),
                    "Длины катетов не могут быть отрицательными");

            // проверка на переполнение при возведении в квадрат
            if (a > Math.Sqrt(double.MaxValue) || b > Math.Sqrt(double.MaxValue))
                throw new OverflowException("Длины катетов слишком большие для вычисления гипотенузы");

            return Math.Sqrt(a * a + b * b);
        }

        public static double RightTriangleArea(double a, double b)
        {
            ValidateNumber(a, nameof(a));
            ValidateNumber(b, nameof(b));

            if (a < 0 || b < 0)
                throw new ArgumentOutOfRangeException(a < 0 ? nameof(a) : nameof(b),
                    "Длины катетов не могут быть отрицательными");

            return (a * b) / 2.0;
        }

        public static double CelsiusToFahrenheit(double celsius)
        {
            ValidateNumber(celsius, nameof(celsius));

            // проверка на абсолютный ноль
            if (celsius < -273.15)
                throw new ArgumentOutOfRangeException(nameof(celsius), celsius,
                    "Температура не может быть ниже абсолютного нуля (-273.15°C)");

            return (celsius * 9.0 / 5.0) + 32.0;
        }

        public static double FahrenheitToCelsius(double fahrenheit)
        {
            ValidateNumber(fahrenheit, nameof(fahrenheit));

            // проверка на абсолютный ноль в Фаренгейтах
            if (fahrenheit < -459.67)
                throw new ArgumentOutOfRangeException(nameof(fahrenheit), fahrenheit,
                    "Температура не может быть ниже абсолютного нуля (-459.67°F)");

            return (fahrenheit - 32.0) * 5.0 / 9.0;
        }

        public static double CelsiusToKelvin(double celsius)
        {
            ValidateNumber(celsius, nameof(celsius));

            if (celsius < -273.15)
                throw new ArgumentOutOfRangeException(nameof(celsius), celsius,
                    "Температура не может быть ниже абсолютного нуля (-273.15°C)");

            return celsius + 273.15;
        }

        public static double KelvinToCelsius(double kelvin)
        {
            ValidateNumber(kelvin, nameof(kelvin));

            if (kelvin < 0)
                throw new ArgumentOutOfRangeException(nameof(kelvin), kelvin,
                    "Температура в Кельвинах не может быть отрицательной");

            return kelvin - 273.15;
        }

        public static double FahrenheitToKelvin(double fahrenheit)
        {
            return CelsiusToKelvin(FahrenheitToCelsius(fahrenheit));
        }

        public static double KelvinToFahrenheit(double kelvin)
        {
            return CelsiusToFahrenheit(KelvinToCelsius(kelvin));
        }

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
            if (a != 0 && b != 0 && Math.Abs(a) > double.MaxValue / Math.Abs(b))
                throw new OverflowException("Результат умножения превышает допустимый диапазон");
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            ValidateNumber(a, nameof(a));
            ValidateNumber(b, nameof(b));
            if (Math.Abs(b) < EPSILON)
            {
                if (Math.Abs(a) < EPSILON)
                    throw new InvalidOperationException("Результат деления 0/0 неопределен");
                throw new DivideByZeroException(
                    a > 0 ? "Деление положительного числа на ноль" : "Деление отрицательного числа на ноль");
            }
            return a / b;
        }

        public static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n != 2 && (n & 1) == 0) return false;
            if (n <= 37) return _smallPrimes.Contains(n);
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
            if (Math.Abs(number) < EPSILON && power <= 0)
                throw new ArgumentException("Ноль нельзя возводить в неположительную степень");
            if (Math.Abs(power) < EPSILON) return 1;
            if (Math.Abs(power - 1) < EPSILON) return number;
            if (Math.Abs(power - 2) < EPSILON) return number * number;
            if (number < 0 && Math.Abs(power - Math.Truncate(power)) > EPSILON)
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
            if (n > MAX_FACTORIAL)
                throw new ArgumentOutOfRangeException(nameof(n), n,
                    $"Факториал для n > {MAX_FACTORIAL} вызывает переполнение");
            return _factorialCache[n];
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null; x2 = null;
            ValidateNumber(a, nameof(a)); ValidateNumber(b, nameof(b)); ValidateNumber(c, nameof(c));
            if (Math.Abs(a) < EPSILON)
                throw new ArgumentException("Коэффициент 'a' не может быть нулевым для квадратного уравнения");
            if (Math.Abs(a) < 1e-100 || Math.Abs(b) > MAX_REASONABLE_VALUE || Math.Abs(c) > MAX_REASONABLE_VALUE)
                throw new ArgumentException("Коэффициенты выходят за пределы разумного диапазона для вычислений");

            double discriminant = b * b - 4 * a * c;
            if (discriminant < -EPSILON) return false;
            if (Math.Abs(discriminant) < EPSILON)
            {
                double root = -b / (2 * a);
                if (IsValidRoot(root)) { x1 = root; x2 = root; return true; }
                return false;
            }
            double sqrtD = Math.Sqrt(discriminant);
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
            if (IsValidRoot(x1.Value) && IsValidRoot(x2.Value)) return true;
            x1 = null; x2 = null; return false;
        }

        public static double SquareRoot(double number)
        {
            ValidateNumber(number, nameof(number));
            if (number < 0)
                throw new ArgumentOutOfRangeException(nameof(number), number,
                    "Квадратный корень из отрицательного числа не поддерживается");
            if (Math.Abs(number) < EPSILON) return 0;
            if (Math.Abs(number - 1) < EPSILON) return 1;
            return Math.Sqrt(number);
        }

        private static void ValidateNumber(double number, string paramName)
        {
            if (double.IsNaN(number))
                throw new ArgumentException($"{paramName} не является числом (NaN)", paramName);
            if (double.IsInfinity(number))
                throw new ArgumentException($"{paramName} является бесконечностью", paramName);
        }

        private static bool IsValidRoot(double root)
        {
            return !double.IsInfinity(root) && !double.IsNaN(root);
        }

        private static long[] PrecomputeFactorials()
        {
            var factorials = new long[MAX_FACTORIAL + 1];
            factorials[0] = 1;
            try
            {
                for (int i = 1; i <= MAX_FACTORIAL; i++)
                    factorials[i] = checked(factorials[i - 1] * i);
            }
            catch (OverflowException)
            {
                throw new InvalidOperationException("Ошибка при создании кэша факториалов");
            }
            return factorials;
        }
    }
}