using System;

struct Rational : IEquatable<Rational>
{
    private readonly int numerator;
    private readonly int denominator;

    public Rational(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new DivideByZeroException("Знаменатель не может быть равен нулю.");

        long n = numerator;
        long d = denominator;

        // Знак храним в числителе.
        if (d < 0)
        {
            n = -n;
            d = -d;
        }

        long gcd = GreatestCommonDivisor(Math.Abs(n), d);
        n /= gcd;
        d /= gcd;

        this.numerator = checked((int)n);
        this.denominator = checked((int)d);
    }

    private static long GreatestCommonDivisor(long a, long b)
    {
        while (b != 0)
        {
            long remainder = a % b;
            a = b;
            b = remainder;
        }

        return a == 0 ? 1 : a;
    }

    public override string ToString()
    {
        return $"{numerator}/{denominator}";
    }

    public bool Equals(Rational other)
    {
        return numerator == other.numerator
            && denominator == other.denominator;
    }

    public override bool Equals(object obj)
    {
        return obj is Rational other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(numerator, denominator);
    }

    public static bool operator ==(Rational left, Rational right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Rational left, Rational right)
    {
        return !left.Equals(right);
    }

    public static bool operator <(Rational left, Rational right)
    {
        return (long)left.numerator * right.denominator
             < (long)right.numerator * left.denominator;
    }

    public static bool operator >(Rational left, Rational right)
    {
        return right < left;
    }

    public static bool operator <=(Rational left, Rational right)
    {
        return !(left > right);
    }

    public static bool operator >=(Rational left, Rational right)
    {
        return !(left < right);
    }

    public static Rational operator +(Rational left, Rational right)
    {
        long n = (long)left.numerator * right.denominator
               + (long)right.numerator * left.denominator;
        long d = (long)left.denominator * right.denominator;

        return new Rational(checked((int)n), checked((int)d));
    }

    public static Rational operator -(Rational left, Rational right)
    {
        long n = (long)left.numerator * right.denominator
               - (long)right.numerator * left.denominator;
        long d = (long)left.denominator * right.denominator;

        return new Rational(checked((int)n), checked((int)d));
    }

    public static Rational operator *(Rational left, Rational right)
    {
        long n = (long)left.numerator * right.numerator;
        long d = (long)left.denominator * right.denominator;

        return new Rational(checked((int)n), checked((int)d));
    }

    public static Rational operator /(Rational left, Rational right)
    {
        if (right.numerator == 0)
            throw new DivideByZeroException("Делить на ноль нельзя.");

        long n = (long)left.numerator * right.denominator;
        long d = (long)left.denominator * right.numerator;

        return new Rational(checked((int)n), checked((int)d));
    }

    public static Rational operator %(Rational left, Rational right)
    {
        if (right.numerator == 0)
            throw new DivideByZeroException("Делить на ноль нельзя.");

        // Остаток при делении числителей общей дроби.
        long dividend = (long)left.numerator * right.denominator;
        long divisor = (long)left.denominator * right.numerator;
        long remainder = dividend % divisor;
        long denominator = (long)left.denominator * right.denominator;

        return new Rational(
            checked((int)remainder),
            checked((int)denominator));
    }

    public static Rational operator ++(Rational value)
    {
        return value + new Rational(1, 1);
    }

    public static Rational operator --(Rational value)
    {
        return value - new Rational(1, 1);
    }

    // Целое число преобразуется в дробь без потери данных.
    public static implicit operator Rational(int value)
    {
        return new Rational(value, 1);
    }

    // Дробь преобразуется в int с отбрасыванием дробной части.
    public static explicit operator int(Rational value)
    {
        return value.numerator / value.denominator;
    }

    // Дробь преобразуется в float с возможной потерей точности.
    public static implicit operator float(Rational value)
    {
        return (float)value.numerator / value.denominator;
    }

    // float округляется до шести знаков после запятой.
    public static explicit operator Rational(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
            throw new ArgumentException("Нельзя преобразовать NaN или бесконечность.");

        const int scale = 1_000_000;
        int n = checked((int)Math.Round(value * scale));

        return new Rational(n, scale);
    }
}

class Program
{
    static void Main()
    {
        Rational first = new Rational(1, 2);
        Rational second = new Rational(1, 3);

        Console.WriteLine($"Первая дробь: {first}");
        Console.WriteLine($"Вторая дробь: {second}");
        Console.WriteLine($"Сложение: {first + second}");
        Console.WriteLine($"Вычитание: {first - second}");
        Console.WriteLine($"Умножение: {first * second}");
        Console.WriteLine($"Деление: {first / second}");
        Console.WriteLine($"Остаток: {first % second}");

        Console.WriteLine($"first == second: {first == second}");
        Console.WriteLine($"first != second: {first != second}");
        Console.WriteLine($"first < second: {first < second}");
        Console.WriteLine($"first > second: {first > second}");
        Console.WriteLine($"first <= second: {first <= second}");
        Console.WriteLine($"first >= second: {first >= second}");
        Console.WriteLine($"Equals: {first.Equals(second)}");

        first++;
        Console.WriteLine($"После ++: {first}");

        second--;
        Console.WriteLine($"После --: {second}");

        Rational fromInt = 5;
        int toInt = (int)new Rational(7, 2);

        Rational fromFloat = (Rational)1.25f;
        float toFloat = first;

        Console.WriteLine($"int в дробь: {fromInt}");
        Console.WriteLine($"дробь 7/2 в int: {toInt}");
        Console.WriteLine($"float 1.25 в дробь: {fromFloat}");
        Console.WriteLine($"дробь в float: {toFloat}");
    }
}