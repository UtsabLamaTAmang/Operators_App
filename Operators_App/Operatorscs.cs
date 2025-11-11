using System;

namespace Operators_App
{
    internal class Operatorscs
    {
        // Method to add two numbers
        public void Add(int a, int b)
        {
            Console.WriteLine($"Sum: {a + b}");
        }

        // Method to subtract two numbers
        public void Subtract(int a, int b)
        {
            Console.WriteLine($"Difference: {a - b}");
        }

        // Method to multiply two numbers
        public void Multiply(int a, int b)
        {
            Console.WriteLine($"Product: {a * b}");
        }

        // Method to divide two numbers
        public void Divide(int a, int b)
        {
            if (b != 0)
                Console.WriteLine($"Division: {a / b}");
            else
                Console.WriteLine("Division by zero is not allowed.");
        }

        // Method to check whether a number is odd or even using ternary operator
        public void OddEvenFinder(int number)
        {
            string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
            Console.WriteLine(result);
        }
    }
}
