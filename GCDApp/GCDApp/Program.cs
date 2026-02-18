using System;

class Program
{
    static long GCD_subtraction(long a, long b)
    {
        while (a != b)
        {
            if (a > b)
                a = a - b;
            else
                b = b - a;
        }
        return a;
    }

    static long GCD_modulo(long a, long b)
    {
        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    static void Main()
    {
        Console.WriteLine("GCD_subtraction(1000, 3) = " + GCD_subtraction(1000, 3));
        Console.WriteLine("GCD_modulo(1000, 3) = " + GCD_modulo(1000, 3));
        Console.WriteLine();

        Console.WriteLine("GCD_subtraction(1000000, 3) = " + GCD_subtraction(1000000, 3));
        Console.WriteLine("GCD_modulo(1000000, 3) = " + GCD_modulo(1000000, 3));
        Console.WriteLine();

        Console.WriteLine("GCD_subtraction(10000000000, 3) = " + GCD_subtraction(10000000000, 3));
        Console.WriteLine("GCD_modulo(10000000000, 3) = " + GCD_modulo(10000000000, 3));
    }
}
