using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2.Task3_Using_ref_out
{
    internal class Program
    {

        static void Main(string[] args)
        {
            int number1;
            int number2;
            int number3Input;
            int number3;

            while (true)
            {
                Console.Write("Enter number 1: ");
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    number1 = result;
                    break;
                }
                else
                {
                    Console.WriteLine("Error! Please enter a valid input.");
                    Console.ReadKey();
                    Console.Clear();

                }
            }
            Console.Clear();

            while (true)
            {
                Console.Write("Enter number 2: ");
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    number2 = result;
                    break;
                }
                else
                {
                    Console.WriteLine("Error! Please enter a valid input.");
                    Console.ReadKey();
                    Console.Clear();

                }
            }
            Console.Clear();


            while (true)
            {
                Console.Write("Enter number 3: ");
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    number3Input = result;
                    break;
                }
                else
                {
                    Console.WriteLine("Error! Please enter a valid input.");
                    Console.ReadKey();
                    Console.Clear();

                }
            }
            Console.Clear();

            Statistics stats = new Statistics();

            Console.WriteLine($"\nBefore AnalyzeNumbers:");
            Console.WriteLine($"Number1: {number1}");
            Console.WriteLine($"Number2: {number2}");
            Console.WriteLine($"Number3 (initial input): {number3Input}");

            stats.AnalyzeNumbers(number1, ref number2, out number3);

            Console.WriteLine($"\nAfter AnalyzeNumbers:");
            Console.WriteLine($"Number1: {number1}");
            Console.WriteLine($"Number2 (squared): {number2}");
            Console.WriteLine($"Number3 (sum of number1 and original number2): {number3}");
        }
    }
}

