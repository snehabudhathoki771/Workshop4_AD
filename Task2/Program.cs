using System;

namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator c = new Calculator();
            c.PrintWelcome();

            Console.WriteLine(c.Add(5, 10));
            Console.WriteLine(c.Multiply(6, 2));
            Console.WriteLine(c.Multiply(7));
        }
    }
}
