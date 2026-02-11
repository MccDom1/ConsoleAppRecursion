
using System;

namespace ConsoleAppRecursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            // PROBLEM 1 - Display digits using recursion
            
            Console.Write("Input any number : ");
            int number = int.Parse(Console.ReadLine());

            Console.Write($"The digits in the number {number} are : ");
            PrintDigits(number);
            Console.WriteLine("\n");

            
            // PROBLEM 2 - Sum of right diagonal
            
            Console.Write("Input the size of the square matrix : ");
            int size = int.Parse(Console.ReadLine());

            int[,] matrix = new int[size, size];

            Console.WriteLine("Input elements in the matrix :");

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write($"element - [{i}],[{j}] : ");
                    matrix[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("\nThe matrix is :");
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }

            int sum = SumRightDiagonal(matrix, size);

            Console.WriteLine($"Addition of the right Diagonal elements is : {sum}");
        }

        
        // PROBLEM 1 - Recursive digit display
        static void PrintDigits(int n)
        {
            if (n == 0)
                return;

            PrintDigits(n / 10);
            Console.Write((n % 10) + " ");
        }

        
        // PROBLEM 2 - Right diagonal sum
        static int SumRightDiagonal(int[,] matrix, int size)
        {
            int sum = 0;

            for (int i = 0; i < size; i++)
            {
                sum += matrix[i, size - 1 - i];
            }

            return sum;
        }
    }
}
