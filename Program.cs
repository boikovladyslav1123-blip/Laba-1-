using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1_v15
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = UTF8Encoding.UTF8;
            int[] blackCards = { 3, 1, 4, 1, 5, 9 };
            int[] redCards = { 2, 7, 1, 8, 2, 8 };

            SortArray(blackCards);
            SortArray(redCards);

            int n = blackCards.Length;
            int minProductSum = 0;

            Console.WriteLine("Формування пар:");

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Пара {i + 1}: ({blackCards[i]}, {redCards[n - 1 - i]})");
                minProductSum += blackCards[i] * redCards[n - 1 - i];
            }

            Console.WriteLine($"Мінімальна сума добутків: {minProductSum}");
            Console.ReadKey();
        }

        static void SortArray(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[i] > array[j])
                    {
                        int temp = array[i];
                        array[i] = array[j];
                        array[j] = temp;
                    }
                }
            }
        }
    }
}
