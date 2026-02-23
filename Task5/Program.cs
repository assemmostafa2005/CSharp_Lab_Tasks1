using System;

class Book
{
    public void Read() { Console.WriteLine("Reading book..."); }
}

class Program
{
    static void Main()
    {
        Book myBook = new Book();
        myBook.Read();

        Book anotherBook = null;
        if (anotherBook != null)
        {
            anotherBook.Read();
        }
    }
}