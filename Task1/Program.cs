using System;

struct ValuePoint { public int X { get; set; } }
class RefPoint { public int X { get; set; } }
class Program
{
    static void Modify(ValuePoint vp, RefPoint rp)
    {
        vp.X = 100;
        rp.X = 100;
    }

    static void Main()
    {
        ValuePoint vPoint = new ValuePoint { X = 10 };
        RefPoint rPoint = new RefPoint { X = 10 };

        Console.WriteLine($"Before: Struct X = {vPoint.X}, Class X = {rPoint.X}");
        Modify(vPoint, rPoint);
        Console.WriteLine($"After: Struct X = {vPoint.X}, Class X = {rPoint.X}");
    }
}