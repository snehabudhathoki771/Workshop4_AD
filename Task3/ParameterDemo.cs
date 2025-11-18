using System;
using System.Collections.Generic;
using System.Text;

namespace Task3
{
    public class ParameterDemo
    {
        //Creating a method which increases the number by 10
        public void Increase(ref int number)
        {
            number += 10;
        }

        //Creating a method which will assign Fullname
        public void GetFullName(out string fullname)
        {
            fullname = "Sneha Budhathoki";
        }

        //Creating a method which will return all sum numbers
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}

