using System;
using System.Collections.Generic;
using System.Text;

namespace Task2
{
    public class Calculator
    {
        //Printing welcome messgae
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        //Creating add method
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        //Creating multiply method
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
