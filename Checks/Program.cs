using System;
using System.IO;
using System.Text;
using VectorLibrary;

class Checks
{
    static int total, failed;

    static void Check(string name, bool ok)
    {
        total++;

        if (!ok)
            failed++;

        Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name}");
    }

    static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var a = new Vector2D(3, 4);
        var b = new Vector2D(1, -2);
        var zero = new Vector2D();
        var copy = new Vector2D(a);

        Vector2D c = (6m, 8m);

        // Арифметичні операції
        Check("A + B", a + b == new Vector2D(4, 2));
        Check("A - B", a - b == new Vector2D(2, 6));
        Check("A - A", a - a == zero);

        // Множення на число
        Check("A * 2", a * 2 == new Vector2D(6, 8));
        Check("-2 * A", -2 * a == new Vector2D(-6, -8));
        Check("A * 0", a * 0 == zero);
        Check("A * 0.5", a * 0.5m == new Vector2D(1.5m, 2));

        // Скалярний добуток
        Check("A * B", a * b == -5);

        Check("Перпендикулярні вектори",
            a * new Vector2D(-4, 3) == 0);

        // Конструктор копіювання
        Check("Копія",
            copy == a && !ReferenceEquals(a, copy));

        copy.X = 0;

        Check("Незалежність копії",
            copy != a && a.X == 3);

        // Порівняння
        Check("Порівняння з null", a != null);
        Check("Порядок довжин", a > b && b < a);

        var d = new Vector2D(4, 3);

        Check("Рівні довжини",
            a != d && !(a > d) && !(a < d));

        // Логічні оператори
        Check("true", a ? true : false);
        Check("Нульовий вектор", zero ? false : true);

        var op = typeof(Vector2D).GetMethod("op_False");

        Check("false",
            (bool)op!.Invoke(null, new object[] { zero })!);

        // Приведення типів
        Check("implicit", c == new Vector2D(6, 8));

        Check("explicit",
            (double)c == 10 && (double)zero == 0);

        // Конструктор перетворення
        Check("Одна координата",
            new Vector2D(7) == new Vector2D(7, 0));

        // Перевірка стандартних методів
        Check("ToString", b.ToString() == "(1; -2)");

        Check("Equals",
            a.Equals(new Vector2D(3, 4)) && !a.Equals(5));

        Check("GetHashCode",
            a.GetHashCode() == new Vector2D(a).GetHashCode());

        // Перевірка введення
        var input = Console.In;

        try
        {
            Console.SetIn(new StringReader("1,5 -2.5\n7\n"));

            Check("Введення",
                Vector2D.Read() == new Vector2D(1.5m, -2.5m));

            try
            {
                Vector2D.Read();
                Check("Помилка формату", false);
            }
            catch (FormatException)
            {
                Check("Помилка формату", true);
            }
        }
        finally
        {
            Console.SetIn(input);
        }

        Console.WriteLine($"Успішно: {total - failed} з {total}");

        return failed == 0 ? 0 : 1;
    }
}
