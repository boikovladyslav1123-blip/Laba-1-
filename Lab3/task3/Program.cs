using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task3
{
    class Program
    {
        static void Main(string[] args)
        {
            int[][] jaggedArray = null;
            jaggedArray = choiceFillMethod();

            if (jaggedArray != null)
            {
                Console.WriteLine("Масив перед видаленням рядків:");
                PrintJaggedArray(jaggedArray);

                Console.WriteLine("Введіть значення К1:");
                int k1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Введіть значення К2:");
                int k2 = int.Parse(Console.ReadLine());

                jaggedArray = RemoveRowsInRange(jaggedArray, k1, k2);
                Console.WriteLine("Масив після видалення рядків в заданому діапазоні:");
                PrintJaggedArray(jaggedArray);
            }
            else
            {
                Console.WriteLine("Масив не заповнено.");
            }
            Console.ReadKey();
        }

        static int[][] choiceFillMethod()
        {
            Console.WriteLine("Введіть кількість рядків:");
            int rows = int.Parse(Console.ReadLine());

            return FillJaggedArray(rows);
        }

        static int[][] FillJaggedArray(int rows)
        {
            int[][] jaggedArray = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                Console.WriteLine("Введіть елементи рядка " + (i + 1) + ":");
                string[] values = Console.ReadLine().Split(' ');

                jaggedArray[i] = new int[values.Length];
                for (int j = 0; j < values.Length; j++)
                {
                    jaggedArray[i][j] = int.Parse(values[j]);
                }
            }

            return jaggedArray;
        }

        public static void PrintJaggedArray(int[][] jaggedArray)
        {
            for (int i = 0; i < jaggedArray.Length; i++)
            {
                Console.Write("Рядок " + (i + 1) + ": ");
                for (int j = 0; j < jaggedArray[i].Length; j++)
                {
                    Console.Write(jaggedArray[i][j] + " ");
                }
                Console.WriteLine();
            }
        }

        static int[][] RemoveRowsInRange(int[][] jaggedArray, int k1, int k2)
        {
            if (k1 < 1 || k2 > jaggedArray.Length || k1 > k2)
            {
                Console.WriteLine("Недійсний діапазон для видалення.");
                return jaggedArray;
            }

            int rowsToRemove = k2 - k1 + 1;
            int[][] newJaggedArray = new int[jaggedArray.Length - rowsToRemove][];
            int newIndex = 0;

            for (int i = 0; i < jaggedArray.Length; i++)
            {
                if (i < k1 - 1 || i > k2 - 1)
                {
                    newJaggedArray[newIndex] = jaggedArray[i];
                    newIndex++;
                }
            }

            return newJaggedArray;
        }
    }
}
