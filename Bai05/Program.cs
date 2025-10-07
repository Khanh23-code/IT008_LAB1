using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai05
{
    internal class Program
    {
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

            try
            {
                DateTime dt = new DateTime(year, month, day);
                switch(dt.ToString("dddd"))
                {
                    case "Monday":
                        Console.WriteLine("Ngay {0} la thu Hai", dt.ToString("dd/MM/yyyy"));
                        break;
                    case "Tuesday":
                        Console.WriteLine("Ngay {0} la thu Ba", dt.ToString("dd/MM/yyyy"));
                        break;
                    case "Wednesday":
                        Console.WriteLine("Ngay {0} la thu Tu", dt.ToString("dd/MM/yyyy"));
                        break;
                    case "Thursday":
                        Console.WriteLine("Ngay {0} la thu Nam", dt.ToString("dd/MM/yyyy"));
                        break;
                    case "Friday":
                        Console.WriteLine("Ngay {0} la thu Sau", dt.ToString("dd/MM/yyyy"));
                        break;
                    case "Saturday":
                        Console.WriteLine("Ngay {0} la thu Bay", dt.ToString("dd/MM/yyyy"));
                        break;
                    case "Sunday":
                        Console.WriteLine("Ngay {0} la Chu Nhat", dt.ToString("dd/MM/yyyy"));
                        break;
                }
            }
            catch (Exception ex) 
            {
                Console.WriteLine("Ngay thang nam khong hop le");
            }
        }
    }
}
