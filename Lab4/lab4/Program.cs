using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = UTF8Encoding.UTF8;
            string inputFilePath = "input.txt";
            string outputFilePath = "data_new.txt";

            try
            {
                string[] lines = File.ReadAllLines(inputFilePath);

                StringBuilder newData = new StringBuilder();

                // Отримання сьогоднішньої дати
                DateTime today = DateTime.Today;

                foreach (string line in lines)
                {
                    Student student = new Student(line);

                    // Перевірка, чи день народження студента відбувся або буде відбуватися протягом наступного тижня
                    DateTime dob = DateTime.ParseExact(student.dateOfBirth, "dd.MM.yyyy", null);

                    // Встановлення рік народження як сьогоднішній рік, щоб забезпечити коректну порівняльну логіку
                    dob = new DateTime(today.Year, dob.Month, dob.Day);

                    DateTime twoWeeksAgo = today.AddDays(-14);
                    DateTime oneWeekFromNow = today.AddDays(7);

                    if ((dob >= twoWeeksAgo && dob <= today) || (dob >= today && dob <= oneWeekFromNow))
                    {
                        newData.AppendLine($"{student.surName} {student.firstName}: " +
                            $"Математика - {student.mathematicsMark}, " +
                            $"Фізика - {student.physicsMark}, " +
                            $"Інформатика - {student.informaticsMark}");
                    }
                }

                File.WriteAllText(outputFilePath, newData.ToString());

                Console.WriteLine("Готово! Перегляньте файл data_new.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            Console.ReadKey();

        }
    }
}
