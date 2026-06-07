using System;
using System.Linq;

class Program
{
    delegate bool NumberDelegate(int number);

    static int[] GetNumbers(int[] array, NumberDelegate condition)
    {
        return array.Where(x => condition(x)).ToArray();
    }

    static bool IsEven(int n) => n % 2 == 0;

    static bool IsOdd(int n) => n % 2 != 0;

    static bool IsPrime(int n)
    {
        if (n < 2) return false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }

    static bool IsFibonacci(int n)
    {
        if (n < 0) return false;

        int a = 0, b = 1;

        while (a < n)
        {
            int temp = a + b;
            a = b;
            b = temp;
        }

        return a == n;
    }

    static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5, 8, 13, 15, 21, 34, 40 };

        Console.WriteLine("Четные:");
        Console.WriteLine(string.Join(" ", GetNumbers(numbers, IsEven)));

        Console.WriteLine("Нечетные:");
        Console.WriteLine(string.Join(" ", GetNumbers(numbers, IsOdd)));

        Console.WriteLine("Простые:");
        Console.WriteLine(string.Join(" ", GetNumbers(numbers, IsPrime)));

        Console.WriteLine("Фибоначчи:");
        Console.WriteLine(string.Join(" ", GetNumbers(numbers, IsFibonacci)));
    }
}