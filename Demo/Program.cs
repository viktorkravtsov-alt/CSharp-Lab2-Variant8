using System;
using System.Globalization;
using System.Text;
using VectorLibrary;

class Program
{
    static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        try
        {
            Vector2D a = new Vector2D(3, 4);
            Vector2D b = new Vector2D(1, -2);

            decimal k = 2;

            // Введення власних координат
            if (Array.IndexOf(args, "--input") >= 0)
            {
                Console.Write("A (x y): ");
                a = Vector2D.Read();

                Console.Write("B (x y): ");
                b = Vector2D.Read();

                Console.Write("k: ");

                string line = Console.ReadLine() ?? "";

                k = decimal.Parse(
                    line.Replace(',', '.'),
                    NumberStyles.Float);
            }

            // Інформація про бібліотеку
            Console.WriteLine(
                $"Бібліотека: {typeof(Vector2D).Assembly.GetName().Name}.dll");

            Console.WriteLine($"A = {a}, B = {b}, k = {k}");

            // Додавання векторів
            Console.WriteLine($"A + B = {a + b}");

            // Віднімання векторів
            Console.WriteLine($"A - B = {a - b}");

            // Множення на число
            Console.WriteLine($"A * k = {a * k}");
            Console.WriteLine($"k * A = {k * a}");

            // Скалярний добуток
            Console.WriteLine($"A * B = {a * b}");

            // Перевірка рівності та нерівності
            Console.WriteLine(
                $"A == B: {a == b}, A != B: {a != b}");

            // Порівняння довжин векторів
            Console.WriteLine(
                $"A > B: {a > b}, A < B: {a < b}");

            // Використання конструкторів
            Vector2D copy = new Vector2D(a);
            Vector2D zero = new Vector2D();
            Vector2D axis = new Vector2D(7);

            // Неявне приведення типів
            Vector2D c = (6m, 8m);

            Console.WriteLine(
                $"A == копія: {a == copy}, вектор на осі X: {axis}");

            Console.WriteLine(
                $"Неявне перетворення: C = {c}");

            // Явне приведення типів
            Console.WriteLine(
                $"Явне перетворення: |A| = {(double)a:G10}, |C| = {(double)c:G10}");

            // Перевірка логічних операторів
            Console.WriteLine(
                $"A: {(a ? "ненульовий" : "нульовий")}");

            Console.WriteLine(
                $"Нульовий вектор у перевірці: {(zero ? "true" : "false")}");

            return 0;
        }
        catch (FormatException)
        {
            Console.Error.WriteLine(
                "Помилка вводу. Для вектора введіть x y, для k — одне число.");

            return 1;
        }
        catch (OverflowException)
        {
            Console.Error.WriteLine(
                "Число або результат виходить за межі decimal.");

            return 1;
        }
    }
}
