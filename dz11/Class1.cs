using System;

class ComplexNumber : IEquatable<ComplexNumber>
{
    private double real;
    private double imaginary;

    public ComplexNumber(double real, double imaginary)
    {
        this.real = real;
        this.imaginary = imaginary;
    }

    public static ComplexNumber operator +(
        ComplexNumber left, ComplexNumber right)
    {
        return new ComplexNumber(
            left.real + right.real,
            left.imaginary + right.imaginary);
    }

    public static ComplexNumber operator -(
        ComplexNumber left, ComplexNumber right)
    {
        return new ComplexNumber(
            left.real - right.real,
            left.imaginary - right.imaginary);
    }

    public static ComplexNumber operator *(
        ComplexNumber left, ComplexNumber right)
    {
        // (a + bi)(c + di) = (ac - bd) + (ad + bc)i
        return new ComplexNumber(
            left.real * right.real - left.imaginary * right.imaginary,
            left.real * right.imaginary + left.imaginary * right.real);
    }

    public static bool operator ==(
        ComplexNumber left, ComplexNumber right)
    {
        if (ReferenceEquals(left, right))
            return true;

        if (left is null || right is null)
            return false;

        return left.real == right.real
            && left.imaginary == right.imaginary;
    }

    public static bool operator !=(
        ComplexNumber left, ComplexNumber right)
    {
        return !(left == right);
    }

    public bool Equals(ComplexNumber other)
    {
        return other is not null
            && real == other.real
            && imaginary == other.imaginary;
    }

    public override bool Equals(object obj)
    {
        return obj is ComplexNumber other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(real, imaginary);
    }

    public override string ToString()
    {
        if (imaginary < 0)
            return $"{real} - {Math.Abs(imaginary)}i";

        return $"{real} + {imaginary}i";
    }
}

class Program
{
    static void Main()
    {
        ComplexNumber first = new ComplexNumber(3, 2);
        ComplexNumber second = new ComplexNumber(1, 4);

        Console.WriteLine($"Первое число: {first}");
        Console.WriteLine($"Второе число: {second}");
        Console.WriteLine($"Сложение: {first + second}");
        Console.WriteLine($"Вычитание: {first - second}");
        Console.WriteLine($"Умножение: {first * second}");
        Console.WriteLine($"Равны ли числа: {first == second}");

        ComplexNumber copy = new ComplexNumber(3, 2);
        Console.WriteLine($"Первое число равно копии: {first == copy}");
    }
}