using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task2
{
    class Program
    {
        static void PrintArray(int[][] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(i + " : ");
                for (int j = 0; j < array[i].Length; j++)
                {
                    Console.Write(array[i][j] + " ");
                }
                Console.WriteLine();
            }
        }

        static int GetDigitSum(int number)
        {
            int sum = 0;
            while (number > 0)
            {
                sum += number % 10;
                number /= 10;
            }
            return sum;
        }

        static void Block2Subvar1(int n)
        {
            int[][] arr = new int[n][];
            arr[0] = new int[0];

            for (int i = 1; i < n; i++)
            {
                int count = 0;
                for (int j = 1; j <= n; j++)
                {
                    if (j % GetDigitSum(i) == 0)
                    {
                        count++;
                    }
                }

                arr[i] = new int[count];
                int m = 0;
                for (int k = 1; k <= n; k++)
                {
                    if (k % GetDigitSum(i) == 0)
                    {
                        arr[i][m] = k;
                        m++;
                    }
                }
            }

            PrintArray(arr);

            Process currentProcess = Process.GetCurrentProcess();
            long memoryUsage = currentProcess.WorkingSet64;
            Console.WriteLine($"Пам’ять, яку зайняв процес: {memoryUsage} байт");
            Console.WriteLine($"Пам’ять, яку зайняв процес: {memoryUsage / 1024} Кб");
            Console.WriteLine($"Пам’ять, яку зайняв процес: {memoryUsage / 1024 / 1024} Мб");
        }

        static void Block2Subvar2(int n)
        {
            int[][] arr = new int[n][];
            arr[0] = new int[0];

            for (int i = 1; i < n; i++)
            {
                int count = 0;
                for (int j = 1; j <= n; j++)
                {
                    if (j % GetDigitSum(i) == 0)
                    {
                        count++;
                    }
                }

                if (i > 9 && GetDigitSum(i) <= 9)
                {
                    arr[i] = arr[GetDigitSum(i)];
                }
                else
                {
                    arr[i] = new int[count];
                    int m = 0;
                    for (int k = 1; k <= n; k++)
                    {
                        if (k % GetDigitSum(i) == 0)
                        {
                            arr[i][m] = k;
                            m++;
                        }
                    }
                }
            }

            PrintArray(arr);

            Process currentProcess = Process.GetCurrentProcess();
            long memoryUsageBytes = currentProcess.WorkingSet64;
            Console.WriteLine($"Пам’ять, яку зайняв процес: {memoryUsageBytes} байт");
            Console.WriteLine($"Пам’ять, яку зайняв процес: {memoryUsageBytes / 1024} Кб");
            Console.WriteLine($"Пам’ять, яку зайняв процес: {memoryUsageBytes / 1024 / 1024} Мб");
        }

        static void Main(string[] args)
        {
            Console.Write("Введіть єдине натуральне число: ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("Введіть 1 або 2 для виконання 1-го або 2-го підваріанту: ");
            int k = int.Parse(Console.ReadLine());

            if (k == 1)
            {
                Block2Subvar1(n);
            }
            else if (k == 2)
            {
                Block2Subvar2(n);
            }
            Console.ReadKey();
        }
    }
}
