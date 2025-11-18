using System;
using System.Collections.Generic;
using System.Text;

namespace Task1
{
    public class Student
    {
        //Instance feilds
        public string? name;
        public int age;
        public string? address;

        //Static feild
        public static string collegeName = "IIC";

        //Displaying student details
        public void DisplayStudentInfo()
        {
            Console.WriteLine("  Student Info  ");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Address: {address}");
            Console.WriteLine($"College: {collegeName}");
            Console.WriteLine();
        }
    }
}

