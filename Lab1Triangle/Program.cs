using System;
using System.Globalization;
using System.Text;

namespace Lab1Triangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Лабораторна робота №1. Робота з трикутником");

            double a = ReadSide("a");
            double b = ReadSide("b");
            double c = ReadSide("c");

            if (!AreSidesPositive(a, b, c))
            {
                Console.WriteLine("Помилка: усі сторони мають бути додатними числами.");
                return;
            }

            if (!IsTriangleExists(a, b, c))
            {
                Console.WriteLine("Трикутник з такими сторонами не існує.");
                return;
            }

            PrintTriangleInfo(a, b, c);
        }

        static double ReadSide(string name)
        {
            while (true)
            {
                Console.Write($"Введіть сторону {name}: ");
                string input = Console.ReadLine() ?? "0";

                input = input.Replace(',', '.');

                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double side))
                {
                    return side;
                }

                Console.WriteLine("Це не число, спробуйте ще раз.");
            }
        }

        static bool AreSidesPositive(double a, double b, double c)
        {
            return a > 0 && b > 0 && c > 0;
        }

        static bool IsTriangleExists(double a, double b, double c)
        {
            return a + b > c && a + c > b && b + c > a;
        }

        static double CalculatePerimeter(double a, double b, double c)
        {
            return a + b + c;
        }

        static double CalculateArea(double a, double b, double c)
        {
            double p = CalculatePerimeter(a, b, c) / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        static bool AreEqual(double x, double y)
        {
            return Math.Abs(x - y) <= 1e-9 * Math.Max(Math.Abs(x), Math.Abs(y));
        }

        static bool IsEquilateral(double a, double b, double c)
        {
            return AreEqual(a, b) && AreEqual(b, c);
        }

        static bool IsIsosceles(double a, double b, double c)
        {
            return AreEqual(a, b) || AreEqual(b, c) || AreEqual(a, c);
        }

        static bool IsRight(double a, double b, double c)
        {
            return AreEqual(a * a + b * b, c * c)
                || AreEqual(a * a + c * c, b * b)
                || AreEqual(b * b + c * c, a * a);
        }

        static string GetTriangleType(double a, double b, double c)
        {
            if (IsEquilateral(a, b, c))
            {
                return "рівносторонній";
            }

            bool isIsosceles = IsIsosceles(a, b, c);
            bool isRight = IsRight(a, b, c);

            if (isIsosceles && isRight)
            {
                return "рівнобедрений, прямокутний";
            }

            if (isIsosceles)
            {
                return "рівнобедрений";
            }

            if (isRight)
            {
                return "прямокутний";
            }

            return "довільний";
        }

        static void PrintTriangleInfo(double a, double b, double c)
        {
            Console.WriteLine("Трикутник існує.");
            Console.WriteLine($"Периметр: {CalculatePerimeter(a, b, c):F2}");
            Console.WriteLine($"Площа: {CalculateArea(a, b, c):F2}");
            Console.WriteLine($"Вид трикутника: {GetTriangleType(a, b, c)}");
        }
    }
}
