using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1234
{
    public class Calculator
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю");
            }
            return a / b;
        }

        public static bool IsPrime(int n)
        {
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

        public static double Power(double number, double power)
        {
            if (number == 0 && power <= 0)
                throw new ArgumentException("Ноль нельзя возводить в отрицательную степень");

            return Math.Pow(number, power);
        }

        public static long Factorial(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Факториал определен только для неотрицательных чисел");
            }

            long f = 1;
            for (int i = 2; i <= n; i++)
            {
                f *= i;
            }
            return f;
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            if (a == 0)
            {
                throw new ArgumentException("Коэффициент 'a' не может быть равен нулю для квадратного уравнения");
            }

            double discriminant = b * b - 4 * a * c;

            if (discriminant < 0)
            {
                return false; 
            }
            else if (discriminant == 0)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                return true;
            }
            else
            {
                double sqrtDiscriminant = Math.Sqrt(discriminant);
                x1 = (-b + sqrtDiscriminant) / (2 * a);
                x2 = (-b - sqrtDiscriminant) / (2 * a);
                return true;
            }
        }

        public static double SquareRoot(double number)
        {
            if (number < 0)
                throw new ArgumentException("Нельзя извлечь квадратный корень из отрицательного числа");

            return Math.Sqrt(number);
        }

        public static double Absolute(double number)
        {
            return Math.Abs(number);
        }

        public static double Round(double number, int decimals = 0)
        {
            return Math.Round(number, decimals);
        }
    }
}
