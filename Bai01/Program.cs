using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai01
{
    internal class Program
    {
        static int[] CreateRandomArray(int length) 
        {
            Random r = new Random();
            int[] array = new int[length];
            for (int i = 0; i < array.Count(); i++)
            {
                array[i] = r.Next(1001); // Tranh tao so qua lon kho quan sat
            }

            return array;
        }

        static void PrintArray(int[] Array)     
        {
            for (int i = 0; i < Array.Count(); i++)
            {
                Console.Write(Array[i] + " ");
            }
            Console.WriteLine();
        }

        static int SumOddNumbers(int[] Array)
        {
            int sum = 0;
            for (int i = 0; i < Array.Count(); i++)
            {
                if (Array[i] % 2 == 1) sum += Array[i];
            }
            return sum;
        }

        static bool IsPrime(int x)
        {
            if (x < 2) return false;
            if (x < 4) return true;
            for (int i = 2; i * i <= x; i++)
            {
                if (x % i == 0) return false;
            }
            return true;
        }

        static int CountPrimeNumber(int[] Array)
        {
            int count = 0;
            for (int i = 0; i < Array.Count(); i++)
            {
                if (IsPrime(Array[i])) count++;
            }
            return count;
        }

        static bool IsSquareNumber(int x)
        {
            int i = 1;
            while (i * i <= x)
            {
                if (i * i == x) return true;
                i++;
            }
            return false;
        }

        static int FindSmallestSquareNumber(int[] Array)
        {
            for (int i = 0; i < Array.Count(); i++)
            {
                if (IsSquareNumber(Array[i])) return Array[i];
            }
            return -1;
        }

        static void Main(string[] args)
        {
            // Cho người dùng nhập số lượng phần tử
            Console.Write("Nhap so luong phan tu mang: ");
            int N;
            while (!int.TryParse(Console.ReadLine(), out N))    // Xử lý cố tình không nhập số
            {
                Console.Write("So khong hop le! Vui long nhap lai: ");
            }
            Console.WriteLine();
            
            try
            {
                int[] Array = CreateRandomArray(N);
                Console.Write("Mang duoc khoi tao ngau nhien: ");
                PrintArray(Array);
                Console.WriteLine();

                Console.WriteLine("Tong so le trong mang: {0}", SumOddNumbers(Array));
                Console.WriteLine("So luong so nguyen to trong mang: {0}", CountPrimeNumber(Array));
                Console.Write("So chinh phuong nho nhat trong mang: {0}", FindSmallestSquareNumber(Array));
                if (FindSmallestSquareNumber(Array) == -1)
                {
                    Console.WriteLine(" (Mang khong co so chinh phuong)");
                }
            }
            catch (OverflowException e) 
            {
                Console.WriteLine("Khong the tao mang voi so luong phan tu am!");
            }
        }
    }
}
