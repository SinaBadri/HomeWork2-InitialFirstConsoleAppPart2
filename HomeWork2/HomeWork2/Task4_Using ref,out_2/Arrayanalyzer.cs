using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2.Task4_Using_ref_out_2
{
    internal class ArrayAnalyzer
    {
        public void AnalyzeArray(int[] numbers, ref int max, out double average)
        {
            if (numbers.Length == 0)
            {
                max = 0;
                average = 0.0;
                return;
            }

            else
            {
                max = numbers[0];
                int sum = 0;

                foreach (int num in numbers)
                {
                    if (num > max)
                    {
                        max = num;
                    }
                    sum += num;
                }

                average = (double)sum / numbers.Length;
            }
        }
    }
}
