using System;

class Student { public string Name { get; set; } }

class Program
{
    static void Main()
    {
        Student s1 = new Student { Name = "Ali" };
        Student s2 = new Student { Name = "Ali" };
        Student s3 = s1;

        Console.WriteLine($"s1 == s2: {s1 == s2}");
        Console.WriteLine($"s1 == s3: {s1 == s3}");
    }
}