using System;
using System.Runtime.CompilerServices;

namespace MathLibrary
{
    /// <summary>
    /// Высокооптимизированный математический калькулятор
    /// </summary>
    public static class Calculator
    {
        // математические константы
        private const double EPSILON = 1e-12;
        private const int MAX_FACTORIAL = 20;
        private const double PI = 3.1415926535897931;
        private const double PI_TIMES_2 = 6.2831853071795862;

        // константы для конвертации температур
        private const double C_TO_F_RATIO = 1.8;    // 9/5
        private const double F_TO_C_RATIO = 0.5555555555555556; // 5/9
        private const double ABSOLUTE_ZERO_C = -273.15;
        private const double ABSOLUTE_ZERO_F = -459.67;

        // предвычисленные факториалы
        private static readonly long[] Factorials =
        {
            1L, 1L, 2L, 6L, 24L, 120L, 720L, 5040L, 40320L, 362880L, 3628800L,
            39916800L, 479001600L, 6227020800L, 87178291200L, 1307674368000L,
            20922789888000L, 355687428096000L, 6402373705728000L, 121645100408832000L,
            2432902008176640000L
        };

        private const ulong PRIME_MASK = 0x28208A20A08A28AC;

        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b) => a - b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Multiply(double a, double b) => a * b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Divide(double a, double b)
        {
            // проверка деления на ноль
            if (b == 0) throw new DivideByZeroException("Деление на ноль");
            return a / b;
        }

        public static double CircleArea(double radius)
        {
            if (radius < 0) throw new ArgumentException("Радиус не может быть отрицательным");
            return PI * radius * radius;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double CircleCircumference(double radius)
        {
            if (radius < 0) throw new ArgumentException("Радиус не может быть отрицательным");
            return PI_TIMES_2 * radius;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Hypotenuse(double a, double b)
        {
            if (a < 0 || b < 0) throw new ArgumentException("Катеты не могут быть отрицательными");
            return Math.Sqrt(a * a + b * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double RightTriangleArea(double a, double b)
        {
            if (a < 0 || b < 0) throw new ArgumentException("Катеты не могут быть отрицательными");
            return (a * b) * 0.5; // умножение на 0.5 быстрее деления на 2
        }

        public static double CelsiusToFahrenheit(double celsius)
        {
            if (celsius < ABSOLUTE_ZERO_C) throw new ArgumentException("Температура ниже абсолютного нуля");
            return (celsius * C_TO_F_RATIO) + 32.0;
        }

        public static double FahrenheitToCelsius(double fahrenheit)
        {
            if (fahrenheit < ABSOLUTE_ZERO_F) throw new ArgumentException("Температура ниже абсолютного нуля");
            return (fahrenheit - 32.0) * F_TO_C_RATIO;
        }

        public static double CelsiusToKelvin(double celsius)
        {
            if (celsius < ABSOLUTE_ZERO_C) throw new ArgumentException("Температура ниже абсолютного нуля");
            return celsius + 273.15;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double KelvinToCelsius(double kelvin)
        {
            if (kelvin < 0) throw new ArgumentException("Температура в Кельвинах не может быть отрицательной");
            return kelvin - 273.15;
        }

        public static double FahrenheitToKelvin(double fahrenheit)
        {
            // оптимизированная прямая конвертация без промежуточных вызовов
            if (fahrenheit < ABSOLUTE_ZERO_F) throw new ArgumentException("Температура ниже абсолютного нуля");
            return (fahrenheit - 32.0) * F_TO_C_RATIO + 273.15;
        }

        public static double KelvinToFahrenheit(double kelvin)
        {
            if (kelvin < 0) throw new ArgumentException("Температура в Кельвинах не может быть отрицательной");
            return (kelvin - 273.15) * C_TO_F_RATIO + 32.0;
        }

        public static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2 || n == 3) return true;
            if ((n & 1) == 0) return false; // проверка четности

            // проверка малых чисел через битовую маску
            if (n < 64) return ((PRIME_MASK >> n) & 1) == 1;

            // проверка делителей
            if (n % 3 == 0) return false;

            int limit = (int)Math.Sqrt(n);
            for (int i = 5; i <= limit; i += 6)
            {
                if (n % i == 0 || n % (i + 2) == 0)
                    return false;
            }
            return true;
        }
        public static double Power(double number, double power)
        {
            // обработка частных случаев
            if (power == 0) return 1.0;
            if (power == 1) return number;
            if (power == 2) return number * number;
            if (number == 0) return power > 0 ? 0 : throw new ArgumentException("Ноль в отрицательной степени");

            return Math.Pow(number, power);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long Factorial(int n)
        {
            if (n < 0 || n > MAX_FACTORIAL)
                throw new ArgumentOutOfRangeException($"n должно быть от 0 до {MAX_FACTORIAL}");

            return Factorials[n];
        }

        public static bool SolveQuadratic(double a, double b, double c, out double x1, out double x2)
        {
            x1 = x2 = double.NaN;

            if (a == 0) throw new ArgumentException("Коэффициент a не может быть нулевым");

            double discriminant = b * b - 4 * a * c;

            if (discriminant < 0) return false;
            if (discriminant == 0)
            {
                x1 = x2 = -b / (2 * a);
                return true;
            }

            double sqrtD = Math.Sqrt(discriminant);

            // численно стабильная формула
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

            return true;
        }

        public static double SquareRoot(double number)
        {
            if (number < 0) throw new ArgumentException("Число не может быть отрицательным");
            return Math.Sqrt(number);
        }

        public static double Distance(double x1, double y1, double x2, double y2)
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double RectangleArea(double width, double height)
        {
            if (width < 0 || height < 0) throw new ArgumentException("Размеры не могут быть отрицательными");
            return width * height;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double TriangleArea(double baseLength, double height)
        {
            if (baseLength < 0 || height < 0) throw new ArgumentException("Размеры не могут быть отрицательными");
            return (baseLength * height) * 0.5;
        }
    }
}