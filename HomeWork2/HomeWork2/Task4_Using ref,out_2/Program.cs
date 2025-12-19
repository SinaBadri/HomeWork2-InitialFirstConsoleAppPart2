using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2.Task4_Using_ref_out_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int size;

            while (true)
            {
                Console.Write("Enter the number of array elements: ");

                if (!int.TryParse(Console.ReadLine(), out size) || size < 0)
                {

                    Console.Write("Error! Enter a valid number. ");
                    Console.ReadKey();
                    Console.Clear();

                }
                else
                {
                    break;

                }
            }
            Console.Clear();


            int[] array = new int[size];

            for (int i = 0; i < size; i++)
            {
                while (true)
                {
                    Console.Write($"Enter element number {i + 1}: ");
                    if (!int.TryParse(Console.ReadLine(), out array[i]))
                    {
                        Console.Write("Error! Enter a valid number. ");
                        Console.ReadKey();
                        Console.Clear();

                    }
                    else
                    {
                        Console.Clear();

                        break;

                    }
                }

            }

            int max = 0;
            double average;

            ArrayAnalyzer analyzer = new ArrayAnalyzer();
            analyzer.AnalyzeArray(array, ref max, out average);

            Console.WriteLine($"\n Maximum  number of arrays: {max}");
            Console.WriteLine($"Array average: {average:F2}");
        }
    }
}

