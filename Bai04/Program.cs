using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai04
{
    internal class Program
    {
        static int GetDay(int month, int year)
        {
            int[] DayOfMonth = new int[12] { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            bool IsLeapYear = ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0) ? true : false;
            if (IsLeapYear) DayOfMonth[1]++;

            return DayOfMonth[month - 1];
        }

        static void Main(string[] args)
        {
            int month, year;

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

            try
            {
                Console.WriteLine("Thang {0} nam {1} co {2} ngay", month, year, GetDay(month, year));
            }
            catch (Exception ex) 
            {
                Console.WriteLine("Thang khong hop le!");
            }
        }
    }
}
