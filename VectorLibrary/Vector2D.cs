using System;
using System.Globalization;

namespace VectorLibrary;

public sealed class Vector2D
{
    public decimal X { get; set; }
    public decimal Y { get; set; }

    // Конструктор без параметрів
    public Vector2D() : this(0, 0) { }

    // Конструктор з параметрами
    public Vector2D(decimal x, decimal y)
    {
        X = x;
        Y = y;
    }

    // Конструктор перетворення
    public Vector2D(decimal x) : this(x, 0) { }

    // Конструктор копіювання
    public Vector2D(Vector2D other)
    {
        ArgumentNullException.ThrowIfNull(other);

        X = other.X;
        Y = other.Y;
    }

    // Введення координат вектора
    public static Vector2D Read()
    {
        string line = Console.ReadLine()
            ?? throw new FormatException("Немає даних.");

        string[] parts = line.Split(
            ' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 2)
            throw new FormatException(
                "Введіть дві координати через пробіл.");

        decimal x = decimal.Parse(
            parts[0].Replace(',', '.'),
            NumberStyles.Float,
            CultureInfo.InvariantCulture);

        decimal y = decimal.Parse(
            parts[1].Replace(',', '.'),
            NumberStyles.Float,
            CultureInfo.InvariantCulture);

        return new Vector2D(x, y);
    }

    // Виведення вектора
    public override string ToString()
    {
        return FormattableString.Invariant(
            $"({X:G29}; {Y:G29})");
    }

    // Додавання векторів
    public static Vector2D operator +(Vector2D a, Vector2D b)
    {
        return new Vector2D(a.X + b.X, a.Y + b.Y);
    }

    // Віднімання векторів
    public static Vector2D operator -(Vector2D a, Vector2D b)
    {
        return new Vector2D(a.X - b.X, a.Y - b.Y);
    }

    // Множення вектора на число
    public static Vector2D operator *(Vector2D v, decimal k)
    {
        return new Vector2D(v.X * k, v.Y * k);
    }

    // Множення числа на вектор
    public static Vector2D operator *(decimal k, Vector2D v)
    {
        return v * k;
    }

    // Скалярний добуток
    public static decimal operator *(Vector2D a, Vector2D b)
    {
        return a.X * b.X + a.Y * b.Y;
    }

    // Перевірка рівності
    public static bool operator ==(Vector2D a, Vector2D b)
    {
        if (ReferenceEquals(a, b))
            return true;

        if (a is null || b is null)
            return false;

        return a.X == b.X && a.Y == b.Y;
    }

    // Перевірка нерівності
    public static bool operator !=(Vector2D a, Vector2D b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        return obj is Vector2D v && this == v;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    // Перевантаження true
    public static bool operator true(Vector2D v)
    {
        return v is not null && (v.X != 0 || v.Y != 0);
    }

    // Перевантаження false
    public static bool operator false(Vector2D v)
    {
        return v is null || (v.X == 0 && v.Y == 0);
    }

    // Неявне приведення типів
    public static implicit operator Vector2D(
        (decimal X, decimal Y) pair)
    {
        return new Vector2D(pair.X, pair.Y);
    }

    // Явне приведення типів
    public static explicit operator double(Vector2D v)
    {
        return double.Hypot((double)v.X, (double)v.Y);
    }

    // Порівняння за довжиною
    public static bool operator >(Vector2D a, Vector2D b)
    {
        return (double)a > (double)b;
    }

    public static bool operator <(Vector2D a, Vector2D b)
    {
        return (double)a < (double)b;
    }
}
