using System;
using System.ComponentModel;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_06
{
    internal class Program
    {
        #region Q01 , Q02
        #region IncrementByValue
        //static void IncrementByValue(int x)
        //{
        //    x += 10;
        //    Console.WriteLine("\nInside IncrementByValue: " + x);
        //}
        #endregion
        #region IncrementByReference
        //static void IncrementByReference(ref int x)
        //{
        //    x += 10;
        //    Console.WriteLine("\nInside IncrementByReference: " + x);
        //}
        #endregion
        #endregion

        #region Q03
        //static void Calc(int a , int b, out int sum, out int Sub)
        //{
        //    sum = a + b;
        //    Sub = a - b;
        //}
        #endregion

        #region Q04
        //static int SumOfDigits(int number)
        //{
        //    int sum = 0;

        //    while (number > 0)
        //    {
        //        sum += number % 10;     
        //        number /= 10;           
        //    }

        //    return sum;
        //}
        #endregion

        #region Q05
        //static void IsPrime (ref int num  )
        //{
        //    if (num % 2 == 0)
        //    {
        //        Console.WriteLine("Even Number");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Odd Number");
        //    }

        //}
        #endregion

        #region Q06
        //static void MinMaxArray(int[] arr, ref int min, ref int max)
        //{
        //    min = arr[0];
        //    max = arr[0];

        //    for (int i = 1; i < arr.Length; i++)
        //    {
        //        if (arr[i] < min)
        //            min = arr[i];

        //        if (arr[i] > max)
        //            max = arr[i];
        //    }
        //}
        #endregion

        #region Q07
        //static int Factorial(int number)
        //{
        //    int result = 1;

        //    for (int i = 1; i <= number; i++)
        //    {
        //        result *= i;
        //    }

        //    return result;
        //}
        #endregion

        static void Main(string[] args)
        {
            #region Q01 , Q02
            //int number = 5;

            //Console.WriteLine("\nOriginal value: " + number);
            #region IncrementByValue Call

            ////*---Pass by Value---*
            ////A copy of the original value is passed into the method.
            ////Any modification inside the method does not affect the original variable outside the method.
            ////This is the default behavior for most value types in C#, such as:
            ////int, float, bool, char, etc.

            //IncrementByValue(number);
            //Console.WriteLine("\nAfter IncrementByValue: " + number);

            #endregion

            #region IncrementByReference Call


            //*---Pass by Reference---*
            //The memory address of the original variable is passed into the method not just a copy.
            //Any changes made to the parameter inside the method will directly affect the original variable.
            //This is done using the ref or out keyword in C#
            //IncrementByReference(ref number);
            //Console.WriteLine("After IncrementByReference: " + number);
            #endregion
            #endregion

            #region Q03
            //int num1, num2;

            //Console.Write("Enter first number: ");
            //while (!int.TryParse(Console.ReadLine(), out num1))
            //{
            //    Console.Write("Invalid input. Please enter a valid integer: ");
            //}

            //Console.Write("Enter second number: ");
            //while (!int.TryParse(Console.ReadLine(), out num2))
            //{
            //    Console.Write("Invalid input. Please enter a valid integer: ");
            //}

            //int resultSum, resultDifference;

            //Calc(num1, num2, out resultSum, out resultDifference);

            //Console.WriteLine($"\nSum: {resultSum}");
            //Console.WriteLine($"Difference: {resultDifference}");
            #endregion

            #region Q04
            //Console.Write("Enter a number: ");
            //bool isValid = int.TryParse(Console.ReadLine(), out int inputNumber);

            //while (!isValid)
            //{
            //    Console.Write("Invalid input. Please enter a valid integer: ");
            //    isValid = int.TryParse(Console.ReadLine(), out inputNumber);
            //}

            //int result = SumOfDigits(inputNumber);

            //Console.WriteLine($"The sum of the digits of the number {inputNumber} is: {result}");

            #endregion

            #region Q05

            //Console.Write("Enter a number: ");
            //int num;

            //while (!int.TryParse(Console.ReadLine(), out num))
            //{
            //    Console.Write("Invalid input. Please enter a valid integer: ");
            //}

            //IsPrime(ref num);

            #endregion

            #region Q06
            //int[] numbers = { 10, 4, 7, 2, 9 };

            //int min = 0, max = 0;

            //MinMaxArray(numbers, ref min, ref max);

            //Console.WriteLine("Min: " + min);
            //Console.WriteLine("Max: " + max);
            #endregion

            #region Q07
            //Console.Write("Enter a number: ");
            //int num ;
            //while (!int.TryParse(Console.ReadLine(), out num)) ;

            //int fact = Factorial(num);

            //Console.WriteLine("Factorial of " + num + " is: " + fact);
            #endregion
        }
    }
}
