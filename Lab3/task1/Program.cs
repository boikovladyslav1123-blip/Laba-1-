using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1
{
    class Program
    {
        static int[] InputArray()
        {
            Console.WriteLine("Введіть розмірність масиву:");
            int n = int.Parse(Console.ReadLine());
            int[] array = new int[n];
            return array;
        }

        static void FillArray(int[] array)
        {
            Console.WriteLine("Введіть елементи масиву через пробіл:");
            string input = Console.ReadLine();
            string[] elements = input.Split(' ');

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = int.Parse(elements[i]);
            }
        }

        static void PrintArray(int[] array)
        {
            Console.WriteLine("Масив:");
            foreach (var item in array)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        static int[] DeleteElements(int[] array, int K, int T)
        {
            if (K < 0 || K >= array.Length)
            {
                Console.WriteLine("Початковий індекс виходить за межі масиву.");
                return array;
            }

            if (K + T > array.Length)
            {
                Console.WriteLine("Не всі елементи для видалення знаходяться в масиві.");
                return array;
            }

            int[] newArray = new int[array.Length - T];
            int newArrayIndex = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (i < K || i >= K + T)
                {
                    newArray[newArrayIndex] = array[i];
                    newArrayIndex++;
                }
            }

            return newArray;
        }


        static void Main(string[] args)
        {
            int[] array = InputArray();
            FillArray(array);

            Console.WriteLine("Введіть початковий індекс:");
            int K = int.Parse(Console.ReadLine());
            Console.WriteLine("Введіть кількість елементів для знищення:");
            int T = int.Parse(Console.ReadLine());

            array = DeleteElements(array, K, T);
            PrintArray(array);

            Console.ReadKey();
        }

    }
}
