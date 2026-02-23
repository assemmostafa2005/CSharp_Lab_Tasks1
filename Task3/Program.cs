using System;

class Program
{
    static void Swap(int a, int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }
    static void SwapRef(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    static void Main()
    {
        int x = 5, y = 10;

        Console.WriteLine($"Original: x = {x}, y = {y}");
        Swap(x, y);
        Console.WriteLine($"After normal Swap: x = {x}, y = {y}");

        SwapRef(ref x, ref y);
        Console.WriteLine($"After ref Swap: x = {x}, y = {y}");
    }
}