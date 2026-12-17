using System;

// Пользовательский атрибут
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
class DeveloperInfoAttribute : Attribute
{
    private string developer;
    private string date = "";

    public DeveloperInfoAttribute(string developer)
    {
        this.developer = developer;
    }

    public string Developer
    {
        get { return developer; }
    }

    public string Date
    {
        get { return date; }
        set { date = value; }
    }
}

// Применяем атрибут к классу рациональных чисел
[DeveloperInfo("Евген", Date = "11.12.2026")]
class Rational
{
    private readonly long numerator;
    private readonly long denominator;

    public Rational(long numerator, long denominator)
    {
        if (denominator == 0)
            throw new DivideByZeroException();

        long a = Math.Abs(numerator);
        long b = Math.Abs(denominator);

        // Сокращение дроби
        while (b != 0)
        {
            long remainder = a % b;
            a = b;
            b = remainder;
        }

        this.numerator = numerator / a;
        this.denominator = denominator / a;

        if (this.denominator < 0)
        {
            this.numerator = -this.numerator;
            this.denominator = -this.denominator;
        }
    }

    public static Rational operator +(Rational a, Rational b)
    {
        return new Rational(
            a.numerator * b.denominator + b.numerator * a.denominator,
            a.denominator * b.denominator);
    }

    public static Rational operator -(Rational a, Rational b)
    {
        return new Rational(
            a.numerator * b.denominator - b.numerator * a.denominator,
            a.denominator * b.denominator);
    }

    public static Rational operator *(Rational a, Rational b)
    {
        return new Rational(
            a.numerator * b.numerator,
            a.denominator * b.denominator);
    }

    public static Rational operator /(Rational a, Rational b)
    {
        return new Rational(
            a.numerator * b.denominator,
            a.denominator * b.numerator);
    }

    public static Rational operator %(Rational a, Rational b)
    {
        long quotient = (a.numerator * b.denominator) /
                        (a.denominator * b.numerator);

        return a - b * new Rational(quotient, 1);
    }

    public static Rational operator ++(Rational a)
    {
        return new Rational(a.numerator + a.denominator, a.denominator);
    }

    public static Rational operator --(Rational a)
    {
        return new Rational(a.numerator - a.denominator, a.denominator);
    }

    public static bool operator ==(Rational? a, Rational? b)
    {
        if (a is null || b is null)
            return a is null && b is null;

        return a.numerator == b.numerator &&
               a.denominator == b.denominator;
    }

    public static bool operator !=(Rational? a, Rational? b)
    {
        return !(a == b);
    }

    public static bool operator >(Rational a, Rational b)
    {
        return a.numerator * b.denominator >
               b.numerator * a.denominator;
    }

    public static bool operator <(Rational a, Rational b)
    {
        return a.numerator * b.denominator <
               b.numerator * a.denominator;
    }

    public static bool operator >=(Rational a, Rational b)
    {
        return !(a < b);
    }

    public static bool operator <=(Rational a, Rational b)
    {
        return !(a > b);
    }

    public static explicit operator int(Rational a)
    {
        return (int)(a.numerator / a.denominator);
    }

    public static explicit operator float(Rational a)
    {
        return (float)a.numerator / a.denominator;
    }

    public override bool Equals(object? obj)
    {
        return obj is Rational r && this == r;
    }

    public override int GetHashCode()
    {
        return numerator.GetHashCode() ^ denominator.GetHashCode();
    }

    public override string ToString()
    {
        return $"{numerator}/{denominator}";
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Упражнение 14.2. Пользовательский атрибут");

        // Получаем атрибуты класса Rational
        object[] attributes = typeof(Rational).GetCustomAttributes(
            typeof(DeveloperInfoAttribute), false);

        foreach (DeveloperInfoAttribute attribute in attributes)
        {
            Console.WriteLine($"Разработчик: {attribute.Developer}");
            Console.WriteLine($"Дата разработки: {attribute.Date}");
        }
    }
}