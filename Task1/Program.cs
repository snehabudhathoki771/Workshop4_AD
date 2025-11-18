using System;

namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            Student s2 = new Student();

            s1.name = "Sneha";
            s1.age = 20;
            s1.address = "Tarahara";

            s2.name = "Sohan";
            s2.age = 15;
            s2.address = "Itahari";

            //Displaying the field values of objects
            s1.DisplayStudentInfo();
            s2.DisplayStudentInfo();

            //Printing static field
            Console.WriteLine("College Name: " + Student.collegeName);
        }
    }
}
