using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai02
{
    internal class Program
    {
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

        static int SumPrimeNumber(int x)
        {
            if (x <= 2) return 0;

            int sum = 0;
            for (int i = 2; i < x; i++)
            {
                if (IsPrime(i)) sum += i;
            }
            return sum;
        }

        static void Main(string[] args)
        {
            Console.Write("Nhap so nguyen duong n: ");
            int N;
            while (!int.TryParse(Console.ReadLine(), out N))
            {
                Console.Write("So khong hop le! Vui long nhap lai: ");
            }
            Console.WriteLine();

            Console.WriteLine("Tong cac so nguyen to < {0} la: {1}", N, SumPrimeNumber(N));
        }
    }
}
