using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai03
{
    internal class Program
    {
        static bool IsValidDate(int day, int month, int year)
        {
            int[] DayOfMonth = new int[12] {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};

            bool IsLeapYear = ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0) ? true : false;
            if (IsLeapYear) DayOfMonth[1]++;

            if (month < 1 || month > 12) return false;
            if (day < 1 || day > DayOfMonth[month - 1]) return false;
            return true;
        }

        static void Main(string[] args)
        {
            int day, month, year;

            Console.Write("Nhap ngay: ");
            while (!int.TryParse(Console.ReadLine(), out day))
            {
                Console.Write("So khong hop le! Vui long nhap lai: ");
            }

            Console.Write("Nhap thang: ");
            while (!int.TryParse(Console.ReadLine(), out month))
            {
                Console.Write("So khong hop le! Vui long nhap lai: ");
            }

            Console.Write("Nhap nam: ");
            while (!int.TryParse(Console.ReadLine(), out year))
            {
                Console.Write("So khong hop le! Vui long nhap lai: ");
            }

            Console.WriteLine();

            if (IsValidDate(day, month, year))
            {
                Console.WriteLine("Ngay hop le!");
            }
            else
            {
                Console.WriteLine("Ngay khong hop le!");
            }
        }
    }
}
