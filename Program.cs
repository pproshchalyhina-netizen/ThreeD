using System;

class ThreeD
{
    int x, y, z; // Тривимірні координати

    public ThreeD() { x = y = z = 0; }
    public ThreeD(int i, int j, int k) { x = i; y = j; z = k; }

    // Перевантаження бінарного оператора +
    public static ThreeD operator +(ThreeD op1, ThreeD op2)
    {
        return new ThreeD(op1.x + op2.x, op1.y + op2.y, op1.z + op2.z);
    }

    // Перевантаження бінарного оператора -
    public static ThreeD operator -(ThreeD op1, ThreeD op2)
    {
        return new ThreeD(op1.x - op2.x, op1.y - op2.y, op1.z - op2.z);
    }

    // ✅ Перевантаження бінарного оператора ==
    public static bool operator ==(ThreeD op1, ThreeD op2)
    {
        // Перевірка на null, щоб уникнути помилок
        if (ReferenceEquals(op1, op2)) return true;
        if (op1 is null || op2 is null) return false;

        return op1.x == op2.x && op1.y == op2.y && op1.z == op2.z;
    }

    // ✅ Обов’язково перевантажуємо != разом з ==
    public static bool operator !=(ThreeD op1, ThreeD op2)
    {
        return !(op1 == op2);
    }

    // ✅ Унарний оператор --
    // Зменшує всі координати на 1
    public static ThreeD operator --(ThreeD op)
    {
        return new ThreeD(op.x - 1, op.y - 1, op.z - 1);
    }

    // Перевизначення Equals() і GetHashCode() (рекомендовано при перевантаженні ==)
    public override bool Equals(object? obj)
    {
        if (obj is not ThreeD other) return false;
        return this == other;
    }

    public override int GetHashCode() => (x, y, z).GetHashCode();

    // Метод для відображення координат
    public void Show() => Console.WriteLine($"{x}, {y}, {z}");
}
class ThreeDDemo
{
    static void Main()
    {
        ThreeD a = new(1, 2, 3);
        ThreeD b = new(1, 2, 3);
        ThreeD c = new(5, 5, 5);

        Console.Write("Координати a: ");
        a.Show();
        Console.Write("Координати b: ");
        b.Show();
        Console.Write("Координати c: ");
        c.Show();
        Console.WriteLine();

        // Перевірка рівності
        Console.WriteLine(a == b ? "a та b рівні" : "a та b різні");
        Console.WriteLine(a == c ? "a та c рівні" : "a та c різні");

        // Використання унарного оператора --
        Console.WriteLine("\nЗастосовуємо оператор -- до точки c:");
        c--;
        c.Show();

        Console.ReadKey();
    }
}
