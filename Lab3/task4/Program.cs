using System;
using System.Text;

namespace task4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = UTF8Encoding.UTF8;
            int[,] matrixP = InputMatrix();
            int[] Z = ComputeZArray(matrixP);
            int[][] matrixQ = CreateAndFillMatrixQ(Z);
            SortMatrixRowsDescending(matrixQ);

            Console.WriteLine("\nМатриця Z:");
            PrintArray(Z);

            Console.WriteLine("\nМатриця Q:");
            PrintMatrix(matrixQ);
            Console.ReadKey();
        }

        static int[,] InputMatrix()
        {
            Console.OutputEncoding = UTF8Encoding.UTF8;
            Console.Write("Введіть кількість рядків матриці P: ");
            int rows = int.Parse(Console.ReadLine());

            Console.Write("Введіть кількість стовпчиків матриці P: ");
            int cols = int.Parse(Console.ReadLine());

            int[,] matrix = new int[rows, cols];
            Console.WriteLine("Введіть елементи матриці P:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"Елемент [{i},{j}]: ");
                    matrix[i, j] = int.Parse(Console.ReadLine());
                }
            }
            return matrix;
        }

        static int[] ComputeZArray(int[,] matrixP)
        {
            int[] Z = new int[matrixP.GetLength(0)];
            for (int i = 0; i < matrixP.GetLength(0); i++)
            {
                int lastZeroIndex = -1;
                for (int j = 0; j < matrixP.GetLength(1); j++)
                {
                    if (matrixP[i, j] == 0)
                    {
                        lastZeroIndex = j;
                    }
                }
                Z[i] = lastZeroIndex == -1 ? matrixP.GetLength(1) : lastZeroIndex + 1;
            }
            return Z;
        }

        static int[][] CreateAndFillMatrixQ(int[] Z)
        {
            Random rnd = new Random();
            int[][] matrixQ = new int[Z.Length][];
            for (int i = 0; i < Z.Length; i++)
            {
                matrixQ[i] = new int[Z[i]];
                for (int j = 0; j < Z[i]; j++)
                {
                    matrixQ[i][j] = rnd.Next(10); 
                }
            }
            return matrixQ;
        }

        static void SortMatrixRowsDescending(int[][] matrix)
        {
            foreach (var row in matrix)
            {
                Array.Sort(row, (a, b) => b.CompareTo(a));
            }
        }

        static void PrintArray(int[] arr)
        {
            foreach (var item in arr)
            {
                Console.Write(item.ToString().PadLeft(4));
            }
            Console.WriteLine();
        }

        static void PrintMatrix(int[][] matrix)
        {
            foreach (var row in matrix)
            {
                foreach (var item in row)
                {
                    Console.Write(item.ToString().PadLeft(4));
                }
                Console.WriteLine();
            }
        }
    }
}
