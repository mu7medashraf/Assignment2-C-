using System;

namespace Assignment2_C__
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ===============================
            // Question 1
            // Program allows the user to enter a number then print it
            // ===============================
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());
            Console.WriteLine("The number is: " + number);

            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Question 2
            // Convert string with non numeric characters to int
            // ===============================
            string text = "123abc";

            try
            {
                int num = int.Parse(text);
                Console.WriteLine(num);
            }
            catch (FormatException)
            {
                Console.WriteLine("Cannot convert string because it contains non-numeric characters.");
            }

            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Question 3
            // Floating point arithmetic
            // ===============================
            float a = 0.1f;
            float b = 0.2f;
            float result = a + b;

            Console.WriteLine("Result of 0.1 + 0.2 = " + result);
            Console.WriteLine("Floating point numbers may not give exact precision.");

            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Question 4
            // Extract substring
            // ===============================
            string text2 = "Hello World";
            string sub = text2.Substring(0, 5);

            Console.WriteLine("Substring: " + sub);

            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Question 5
            // Value type example
            // ===============================
            int x = 10;
            int y = x;

            y = 20;

            Console.WriteLine("Value Type Example:");
            Console.WriteLine("x = " + x);
            Console.WriteLine("y = " + y);
            Console.WriteLine("Changing y does not affect x because int is a value type.");

            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Question 6
            // Reference type example
            // ===============================
            Person p1 = new Person();
            p1.Name = "Ali";

            Person p2 = p1;
            p2.Name = "Omar";

            Console.WriteLine("Reference Type Example:");
            Console.WriteLine("p1.Name = " + p1.Name);
            Console.WriteLine("p2.Name = " + p2.Name);
            Console.WriteLine("Both changed because they reference the same object.");

            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Question 7
            // Combine two strings
            // ===============================
            string first = "Hello";
            string second = "World";

            string combined = first + " " + second;

            Console.WriteLine("Combined string: " + combined);

            Console.WriteLine("\n---------------------\n");


            // ===============================
            // Question 8
            // MCQ calculation
            // ===============================
            int d;
            d = Convert.ToInt32(!(30 < 20));
            Console.WriteLine("Q8 result (d) = " + d);


            // ===============================
            // Question 9
            // ===============================
            Console.WriteLine("Q9 result: " + (13 / 2) + " " + (13 % 2));


            // ===============================
            // Question 10
            // ===============================
            int num2 = 1, z = 5;

            if (!(num2 <= 0))
                Console.WriteLine("Q10 result: " + (++num2 + z++) + " " + (++z));
            else
                Console.WriteLine(--num2 + z-- + " " + --z);

        }
    }

    // Class for reference type example
    class Person
    {
        public string Name;
    }
}