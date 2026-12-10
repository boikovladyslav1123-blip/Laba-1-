using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    struct Student
    {
        public string surName;
        public string firstName;
        public string patronymic;
        public char sex;
        public string dateOfBirth;
        public char mathematicsMark;
        public char physicsMark;
        public char informaticsMark;
        public int scholarship;

        public Student(string lineWithAllData)
        {
            string[] data = lineWithAllData.Split(' ');

            surName = data[0];
            firstName = data[1];
            patronymic = data[2];
            sex = data[3][0];
            dateOfBirth = data[4];
            mathematicsMark = data[5][0];
            physicsMark = data[6][0];
            informaticsMark = data[7][0];
            scholarship = Convert.ToInt32(data[8]);
        }

        public bool IsBirthdayNear()
        {
            DateTime dob = DateTime.ParseExact(dateOfBirth, "dd.MM.yyyy", null);
            DateTime twoWeeksAgo = DateTime.Now.AddDays(-14);
            DateTime oneWeekFromNow = DateTime.Now.AddDays(7);
            return (dob >= twoWeeksAgo && dob <= oneWeekFromNow);
        }
    }
}