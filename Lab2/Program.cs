using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2_1_5_12_12
{
    internal class Program
    {
        static int[,] choiceFilling(int choiceFill)
        {
            Console.OutputEncoding = UTF8Encoding.UTF8;
            Console.WriteLine("виберіть метод заповнення\n 1 - рандомно \n 2 - в ручну");
            choiceFill = int.Parse(Console.ReadLine());

            int[,] matrix = null;
            switch (choiceFill)
            {
                case 1:
                    Console.WriteLine("Введіть розміри масиву:");
                    string[] size = Console.ReadLine().Split(' ');

                    int rows = int.Parse(size[0]);
                    int cols = int.Parse(size[1]);

                    matrix = GenerateRandomArray(rows, cols);
                    PrintArray(matrix);
                    break;


                case 2:

                    matrix = FillArray();
                    break;


                default:
                    break;
            }

            return matrix;

        }
        public static int[,] GenerateRandomArray(int rows, int cols)
        {
            Random random = new Random();
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = random.Next(0, 9);
                }
            }

            return matrix;
        }

        public static void PrintArray(int[,] arr)
        {
            int rows = arr.GetLength(0);
            int cols = arr.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(arr[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        static int[,] FillArray()
        {
            Console.WriteLine("range");
            string[] size = Console.ReadLine().Split(' ');

            Console.WriteLine("matrix");

            int rows = int.Parse(size[0]);
            int cols = int.Parse(size[1]);

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] values = Console.ReadLine().Split(' ');

                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = int.Parse(values[j]);
                }
            }

            return matrix;
        }

        static void Choice(int choice, int[,] matrix)
        {
            Console.OutputEncoding = UTF8Encoding.UTF8;
            Console.WriteLine("Вибері який блок ви хочете виконати: ");
            choice = int.Parse(Console.ReadLine());
            int[,] myArray;
            switch (choice)
            {
                case 1:

                    myArray = choiceFilling(1);
                    FirstBlock(myArray);
                    break;

                case 2:

                    myArray = choiceFilling(1);
                    SecondBlock(myArray);
                    break;
                case 3:
                    myArray = choiceFilling(2);
                    int[,] sortedMatrix = ThirdBlock(myArray);
                    Console.WriteLine("Побічна діагональ відсортована від мінімального ліворуч-унизу до максимального праворуч-угорі:");
                    PrintArray(sortedMatrix);
                    break;
                case 4:
                    myArray = choiceFilling(2);
                    FourthBlock(myArray);
                    break;


                default:
                    Console.WriteLine("Такого варіанта не існує");
                    return;
            }
        }
        static void FirstBlock(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                int min = matrix[i, 0];
                int minIndex = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                        minIndex = j;
                    }
                }
                Console.OutputEncoding = UTF8Encoding.UTF8;
                Console.WriteLine($"Мінімальний елемент у рядку {i} має значення {min} і знаходиться за індексом {minIndex}.");
            }
        }

        static void SecondBlock(int[,] matrix)
        {
            int n = matrix.GetLength(0);

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    int temp = matrix[i, j];
                    matrix[i, j] = matrix[j, i];
                    matrix[j, i] = temp;
                }
            }
            Console.OutputEncoding = UTF8Encoding.UTF8;
            Console.WriteLine("Транспонована матриця:");
            PrintArray(matrix);
        }
        static int[,] ThirdBlock(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int[] diagonal = new int[n];

            for (int i = 0; i < n; i++)
            {
                diagonal[i] = matrix[i, n - i - 1];
            }


            diagonal = BubbleSort(diagonal);


            for (int i = 0; i < n; i++)
            {
                matrix[i, n - i - 1] = diagonal[i];
            }

            return matrix;
        }

        static int[] BubbleSort(int[] array)
        {
            int n = array.Length;
            bool swapped;
            do
            {
                swapped = false;
                for (int i = 0; i < n - 1; i++)
                {
                    if (array[i] > array[i + 1])
                    {
                        int temp = array[i];
                        array[i] = array[i + 1];
                        array[i + 1] = temp;
                        swapped = true;
                    }
                }
            } while (swapped);
            return array;
        }

        static void FourthBlock(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] zeroesCount = new int[rows];

            // Обчислення кількості нулів у кожному рядку
            for (int i = 0; i < rows; i++)
            {
                int count = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] == 0)
                    {
                        count++;
                    }
                }
                zeroesCount[i] = count;
            }

            // Сортування рядків за кількістю нулів у цих рядках
            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = i + 1; j < rows; j++)
                {
                    if (zeroesCount[j] < zeroesCount[i])
                    {
                        // Перестановка елементів матриці
                        for (int k = 0; k < cols; k++)
                        {
                            int temp = matrix[i, k];
                            matrix[i, k] = matrix[j, k];
                            matrix[j, k] = temp;
                        }
                        // Перестановка кількостей нулів у рядках
                        int tempCount = zeroesCount[i];
                        zeroesCount[i] = zeroesCount[j];
                        zeroesCount[j] = tempCount;
                    }
                }
            }
            Console.OutputEncoding = UTF8Encoding.UTF8;
            // Виведення матриці після сортування рядків за кількістю нулів
            Console.WriteLine("Матриця після сортування рядків за кількістю нулів:");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }


        static void Main(string[] args)
        {
            int choice = 0;
            int[,] matrix = null;
            Choice(choice, matrix);

            Console.ReadKey();

        }
    }
}
