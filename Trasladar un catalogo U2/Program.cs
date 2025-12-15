using System;

namespace CatalogoRecursivo
{
    class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Recursion Examples");
            Console.WriteLine("------------------");

            Console.WriteLine("Factorial Iterative:");
            int factorialIterative = CalculateFactorialIterative(5);
            Console.WriteLine("Factorial of 5: " + factorialIterative);
            Console.WriteLine(); 

            Console.WriteLine("Factorial Recursive:");
            int factorialRecursive = CalculateFactorialRecursive(5);
            Console.WriteLine("Factorial of 5: " + factorialRecursive);
            Console.WriteLine();

            Console.WriteLine("Sum Iterative:");
            int sumIterative = CalculateSumIterative(5);
            Console.WriteLine("Sum of numbers up to 5: " + sumIterative);
            Console.WriteLine();

            Console.WriteLine("Sum Recursive:");
            int sumRecursive = CalculateSumRecursive(5);
            Console.WriteLine("Sum of numbers up to 5: " + sumRecursive);

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
        static int CalculateFactorialIterative(int n)
        {
            int result = 1;
            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }
        static int CalculateFactorialRecursive(int n)
        {
            if (n == 0)
            {
                return 1;
            }
            else
            {
                return n * CalculateFactorialRecursive(n - 1);
            }
        }
        static int CalculateSumIterative(int n)
        {
            int sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += i; 
            }
            return sum;
        }
        static int CalculateSumRecursive(int n)
        {
            if (n == 0)
            {
                return 0;
            }
            else
            {
                return n + CalculateSumRecursive(n - 1);
            }
        }
    }
}