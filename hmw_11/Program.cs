using System;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class DeveloperInfoAttribute : Attribute
{
    public string DeveloperName { get; }
    public string Date { get; set; }

    public DeveloperInfoAttribute(string developerName)
    {
        DeveloperName = developerName;
    }

}

[DeveloperInfo("Ильшат", Date = "18.12.2026")]

public class RationalNumbers
{
    private int numerator;
    private int denominator;

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            int t = b;
            b = a % b;
            a = t;
        }
        return a == 0 ? 1 : a;
    }

    private void ReduceInPlace()
    {
        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }
        int g = Gcd(Math.Abs(numerator), denominator);
        numerator /= g;
        denominator /= g;
    }


    public RationalNumbers(int numerator, int denominator)
    {
        this.numerator = numerator;
        this.denominator = denominator;
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть нулём.");
        ReduceInPlace();
    }

    public override string ToString()
    {
        return $"{numerator}/{denominator}";
    }


    public override bool Equals(object? obj)
    {
        if (obj is RationalNumbers other)
        {
            return numerator == other.numerator && denominator == other.denominator;
        }
        return false;
    }

    public static bool operator ==(RationalNumbers r1, RationalNumbers r2)
    {
        return r1.Equals(r2);

    }
    public static bool operator !=(RationalNumbers r1, RationalNumbers r2)
    {
        return !(r1 == r2);
    }



    public static bool operator >(RationalNumbers r1, RationalNumbers r2)
    {

        if (r1.numerator * r2.denominator - r2.numerator * r1.denominator > 0)
            return true;
        else return false;
    }
    public static bool operator >=(RationalNumbers r1, RationalNumbers r2)
    {

        if (r1.numerator * r2.denominator - r2.numerator * r1.denominator >= 0)
            return true;
        else return false;
    }
    public static bool operator <(RationalNumbers r1, RationalNumbers r2)
    {
        return !(r1 >= r2);



    }
    public static bool operator <=(RationalNumbers r1, RationalNumbers r2)
    {
        return !(r1 > r2);
    }

    public static RationalNumbers operator +(RationalNumbers r1, RationalNumbers r2)
    {
        int newNumerator = r1.numerator * r2.denominator + r2.numerator * r1.denominator;
        int newDenominator = r1.denominator * r2.denominator;
        return new RationalNumbers(newNumerator, newDenominator);
    }

    public static RationalNumbers operator -(RationalNumbers r1, RationalNumbers r2)
    {
        int newNumerator = r1.numerator * r2.denominator - r2.numerator * r1.denominator;
        int newDenominator = r1.denominator * r2.denominator;
        return new RationalNumbers(newNumerator, newDenominator);
    }


    // префиксный ++
    public static RationalNumbers operator ++(RationalNumbers x)
    {
        ArgumentNullException.ThrowIfNull(x);
        x.numerator += x.denominator;
        x.ReduceInPlace();
        return x;
    }

    public static RationalNumbers operator ++(RationalNumbers x, int _)
    {
        ArgumentNullException.ThrowIfNull(x);
        var old = new RationalNumbers(x.numerator, x.denominator);
        x.numerator += x.denominator;
        x.ReduceInPlace();
        return old;
    }

    // префиксный --
    public static RationalNumbers operator --(RationalNumbers x)
    {
        ArgumentNullException.ThrowIfNull(x);
        x.numerator -= x.denominator;
        x.ReduceInPlace();
        return x;
    }

    // постфиксный --
    public static RationalNumbers operator --(RationalNumbers x, int _)
    {
        ArgumentNullException.ThrowIfNull(x);
        var old = new RationalNumbers(x.numerator, x.denominator);
        x.numerator -= x.denominator;
        x.ReduceInPlace();
        return old;
    }

    public float ConvertToFloat()
    {
        return (float)numerator / denominator;
    }


    public int ConvertToInt()
    {
        return numerator / denominator;
    }

    public static RationalNumbers operator *(RationalNumbers r1, RationalNumbers r2)
    {
        int newNumerator = r1.numerator * r2.numerator;
        int newDenominator = r1.denominator * r2.denominator;
        return new RationalNumbers(newNumerator, newDenominator);
    }

    public static RationalNumbers operator /(RationalNumbers r1, RationalNumbers r2)
    {
        if (r2.numerator == 0)
            throw new DivideByZeroException("Деление на ноль невозможно.");
        int newNumerator = r1.numerator * r2.denominator;
        int newDenominator = r1.denominator * r2.numerator;
        return new RationalNumbers(newNumerator, newDenominator);
    }


    public override int GetHashCode() => HashCode.Combine(numerator, denominator);

    public static RationalNumbers operator %(RationalNumbers r1, RationalNumbers r2)
    {
        RationalNumbers q = r1 / r2;
        int whole = q.numerator / q.denominator;   // усечение к нулю
        return r1 - r2 * new RationalNumbers(whole, 1);
    }




}