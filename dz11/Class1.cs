using System;

class Rational
{
    private int numerator;
    private int denominator;

    public Rational(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю.");

        this.numerator = numerator;
        this.denominator = denominator;
        Normalize();
    }

    private void Normalize()
    {
        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        int gcd = Gcd(Math.Abs(numerator), Math.Abs(denominator));
        numerator /= gcd;
        denominator /= gcd;
    }

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            int remainder = a % b;
            a = b;
            b = remainder;
        }

        return a == 0 ? 1 : a;
    }

    public override string ToString()
    {
        return denominator == 1
            ? numerator.ToString()
            : $"{numerator}/{denominator}";
    }

    public override bool Equals(object obj)
    {
        return obj is Rational other
            && numerator == other.numerator
            && denominator == other.denominator;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(numerator, denominator);
    }

    public static bool operator ==(Rational left, Rational right)
    {
        if (ReferenceEquals(left, right))
            return true;
        if (left is null || right is null)
            return false;
        return left.Equals(right);
    }

    public static bool operator !=(Rational left, Rational right) => !(left == right);

    public static bool operator <(Rational left, Rational right) =>
        (long)left.numerator * right.denominator < (long)right.numerator * left.denominator;

    public static bool operator >(Rational left, Rational right) => right < left;
    public static bool operator <=(Rational left, Rational right) => !(left > right);
    public static bool operator >=(Rational left, Rational right) => !(left < right);

    public static Rational operator +(Rational left, Rational right) =>
        new Rational(
            left.numerator * right.denominator + right.numerator * left.denominator,
            left.denominator * right.denominator);

    public static Rational operator -(Rational left, Rational right) =>
        new Rational(
            left.numerator * right.denominator - right.numerator * left.denominator,
            left.denominator * right.denominator);

    public static Rational operator *(Rational left, Rational right) =>
        new Rational(left.numerator * right.numerator, left.denominator * right.denominator);

    public static Rational operator /(Rational left, Rational right)
    {
        if (right.numerator == 0)
            throw new DivideByZeroException("Нельзя делить на ноль.");

        return new Rational(
            left.numerator * right.denominator,
            left.denominator * right.numerator);
    }

    public static Rational operator %(Rational left, Rational right)
    {
        Rational quotient = left / right;
        int wholePart = (int)((double)quotient.numerator / quotient.denominator);
        return left - new Rational(wholePart, 1) * right;
    }

    public static Rational operator ++(Rational value) =>
        new Rational(value.numerator + value.denominator, value.denominator);

    public static Rational operator --(Rational value) =>
        new Rational(value.numerator - value.denominator, value.denominator);

    public static implicit operator Rational(int value) => new Rational(value, 1);
    public static explicit operator int(Rational value) =>
        value.numerator / value.denominator;

    public static implicit operator Rational(float value)
    {
        const int precision = 10000;
        return new Rational((int)Math.Round(value * precision), precision);
    }

    public static explicit operator float(Rational value) =>
        (float)value.numerator / value.denominator;
}

class Program
{
    static void Main()
    {
        Rational first = new Rational(1, 2);
        Rational second = new Rational(1, 3);

        Console.WriteLine($"Первое число: {first}");
        Console.WriteLine($"Второе число: {second}");
        Console.WriteLine($"Сложение: {first + second}");
        Console.WriteLine($"Вычитание: {first - second}");
        Console.WriteLine($"Умножение: {first * second}");
        Console.WriteLine($"Деление: {first / second}");
        Console.WriteLine($"Остаток: {first % second}");
        Console.WriteLine($"first == second: {first == second}");
        Console.WriteLine($"first > second: {first > second}");

        first++;
        Console.WriteLine($"После first++: {first}");
        second--;
        Console.WriteLine($"После second--: {second}");

        Rational fromInt = 5;
        Rational fromFloat = (Rational)1.25f;
        int asInt = (int)new Rational(7, 2);
        float asFloat = (float)new Rational(3, 2);

        Console.WriteLine($"Из int: {fromInt}");
        Console.WriteLine($"Из float: {fromFloat}");
        Console.WriteLine($"Дробь 7/2 в int: {asInt}");
        Console.WriteLine($"Дробь 3/2 в float: {asFloat}");
    }
}