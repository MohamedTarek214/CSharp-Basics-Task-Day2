using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSharpBasicsTask
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Problem1 
            //// Declare two integer variables and assign values to them.
            //int x = 10;
            //int y = 20;
            ///*
            //   Calculate the sum of x and y,
            //   then display the result on the console.
            //*/
            //int sum = x + y;
            //Console.WriteLine(sum); 

            //Question: What is the shortcut to comment and uncomment a selected block of code in Visual Studio ?
            /*
               comment: Ctrl + K + c
               uncomment: Ctrl + K + u
            */
            #endregion

            #region Problem2 

            //Problem: Identify and fix the errors in this code snippet: 
            //  int x = "10"; => the variable x  integer, but  is  assigned a string value. 
            //  console.WriteLine(x + y); => the 'C' in 'Console' should be capitalized. and the variable y is not declared.
            // corrected code:
            //int x = 10;
            //int y = 20;
            //Console.WriteLine(x + y); 
            //Question: Explain the difference between a runtime error and a logical error with examples.
            /*
              Runtime Error:
            An error that occurs while the program is running, even though the code has compiled successfully.

            Example:
            int x = 10;
            int y = 0;

            int result = x / y;

                 Logical Error:
            The program runs without crashing, but produces an incorrect result because the logic is wrong.

            Example:
            int x = 10;
            int y = 5;

            int result = x - y; //  goal calculate the sum
            Console.WriteLine(result);
          */
            #endregion

            #region Problem3 
            //string FullName = "Mohamed Tarek";
            //int Age = 22;
            //decimal Salary = 15000m;
            //bool iIsStudent = true;
            //Question: Why is it important to follow naming conventions such as PascalCase in C#? 
            /*
               1. Readability
               2. Consistency
               3. Professionalism
               4. Avoiding Conflicts
               
            */
            #endregion

            #region Problem4 
            //Person person1 = new Person();
            //person1.Name = "Mohamed";

            //Person person2 = person1;

            //person2.Name = "Ahmed";

            //Console.WriteLine(person1.Name);
            //Console.WriteLine(person2.Name);

            //Question: Explain the difference between value types and reference types in terms of memory allocation.
            /*
               Value types  stored in  stack memory 
               Reference types are stored in the heap memory
            */

            #endregion

            #region Problem5 
            //int x = 15;
            //int y = 4;

            //int Sum = x + y;
            //int Difference = x - y;
            //int Product = x * y;
            //int Division = x / y;
            //int Remainder = x % y;

            //Console.WriteLine(Sum); // = 15
            //Console.WriteLine(Difference); // = 11
            //Console.WriteLine(Product); // = 60
            //Console.WriteLine(Division); // = 3
            //Console.WriteLine(Remainder); // = 3

            /*Question: What will be the output of the following code? Explain why:
            int a = 2, b = 7;
            Console.WriteLine(a % b);*/
            // output = 2 because the remainder of 2 divided by 7 is 2, since 7 goes into 2 zero times with a remainder of 2. 
            #endregion

            #region Problem6 
            //int Number = 15;

            //if (Number > 10 && Number % 2 == 0)
            //{
            //    Console.WriteLine("The number is greater than 10 and even.");
            //}
            //else
            //{
            //    Console.WriteLine("The condition is not satisfied.");
            //}

            //Question: How does the && (logical AND) operator differ from the & (bitwise AND) operator? 
            /*
               The && operator is a logical AND operator =>Short-Circuit Evaluation.
                The & operator is a bitwise AND operator => Evaluates both operands regardless of the first operand's value.
               
            */
            #endregion

            #region Problem7 
            //Console.Write("Enter a double number: ");
            //double number = 10.75;

            //// Implicit casting
            //double implicitResult = 10;

            //// Explicit casting
            //int ExplicitResult = (int)number;

            //Console.WriteLine($"Original value: {number}");
            //Console.WriteLine($"Implicit casting result: {implicitResult}");
            //Console.WriteLine($"Explicit casting result: {ExplicitResult}");

            // Question: Why is explicit casting required when converting a double to an int? 
            /*
                 Because a double can contain a fractional part,
                 while an int cannot. Converting double to int may cause data loss, 
                 so C# requires the programmer to explicitly perform the conversion.
            */

            #endregion

            #region Problem8 
            //try
            //{
            //    Console.Write("Enter your age: ");
            //    string input = Console.ReadLine();

            //    int age = int.Parse(input);

            //    if (age > 0)
            //        Console.WriteLine("Valid age.");
            //    else
            //        Console.WriteLine("Invalid age.");
            //}
            //catch (FormatException)
            //{
            //    Console.WriteLine("Please enter a valid number.");
            //}

            // Question: What exception might occur if the input is invalid and how can you handle it 
            /*
                  a FormatException will occur when trying to parse the input to an integer. 
                  handle it by using a try-catch block 
            */

            #endregion



        }
    }
    class Person
    {
        public string Name;
    }
}
