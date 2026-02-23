using System;

class Car { public string Model { get; set; } }

class Program
{
    static void Main()
    {
        Car car1 = new Car { Model = "Toyota" };
        Car car2 = car1;
        car2.Model = "Tesla";

        Console.WriteLine($"car1 Model: {car1.Model}");
    }
}