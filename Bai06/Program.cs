using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai06
{
    internal class Program
    {
        static List<List<int>> CreateMatrix(int n, int m)
        {
            Random r = new Random();
            List<List<int>> matrix = new List<List<int>>();

            for (int i = 0; i < n; i++)
            {
                List<int> row = new List<int>();
                for (int j = 0; j < m; j++)
                {
                    row.Add(r.Next(1001));
                }
                matrix.Add(row);
            }

            return matrix;
        }

        static void PrintMatrix(List<List<int>> matrix)
        {
            for (int i = 0; i < matrix.Count; i++)
            {
                for (int j = 0; j < matrix[0].Count; j++)
                {
                    Console.Write(matrix[i][j] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        static int MaxEle(List<List<int>> matrix)
        {
            int max = 0;
            for (int i = 0; i < matrix.Count; i++)
            {
                for (int j = 0; j < matrix[0].Count; j++)
                {
                    if (matrix[i][j] > max) max = matrix[i][j];
                }
            }
            return max;
        }

        static int MinEle(List<List<int>> matrix)
        {
            int min = int.MaxValue;
            for (int i = 0; i < matrix.Count; i++)
            {
                for (int j = 0; j < matrix[0].Count; j++)
                {
                    if (matrix[i][j] < min) min = matrix[i][j];
                }
            }
            return min;
        }

        static int MaxRowIndex(List<List<int>> matrix)
        {
            int max = 0, index = 0;
            for (int i = 0; i < matrix.Count; i++)
            {
                int sumRow = 0; 
                for (int j = 0; j < matrix[0].Count; j++)
                {
                    sumRow += matrix[i][j];
                }
                if (sumRow > max)
                {
                    max = sumRow;
                    index = i;
                }
            }
            return index;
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

        static int SumNonPrime(List<List<int>> matrix)
        {
            int sum = 0;
            for (int i = 0; i < matrix.Count; i++)
            {
                for (int j = 0; j < matrix[0].Count; j++)
                {
                    if (!IsPrime(matrix[i][j])) sum += matrix[i][j];
                }
            }
            return sum;
        }

        static void RemoveRowAt(ref List<List<int>> matrix, int k)
        {
            matrix.RemoveAt(k);
        }

        static void RemoveColAt(ref List<List<int>> matrix, int k)
        {
            for (int i = 0; i < matrix.Count; i++)
            {
                matrix[i].RemoveAt(k);
            }
        }

        static void RemoveColWithMaxValue(ref List<List<int>> matrix)
        {
            int maxVal = MaxEle(matrix);

            for (int i = 0; i < matrix.Count; i++)
            {
                for (int j = 0; j < matrix[0].Count; j++)
                {
                    if (matrix[i][j] == maxVal)
                    {
                        RemoveColAt(ref matrix, j);
                        j--;
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            int n, m, k;
            Console.Write("Nhap so dong ma tran: ");
            while (!int.TryParse(Console.ReadLine(), out n)) {
                Console.Write("So khong hop le! Vui long nhap lai: ");
            }
            Console.Write("Nhap so cot ma tran: ");
            while (!int.TryParse(Console.ReadLine(), out m))
            {
                Console.Write("So khong hop le! Vui long nhap lai: ");
            }
            Console.WriteLine();

            if (n == 0 || m == 0)
            {
                Console.WriteLine("Ma tran rong!");
                return;
            }

            List<List<int>> Matrix = CreateMatrix(n, m);
            Console.WriteLine("Ma tran vua duoc khoi tao ngau nhien la:");
            PrintMatrix(Matrix);

            Console.WriteLine("Phan tu lon nhat cua ma tran la {0}\nPhan tu be nhat cua ma tran la {1}", MaxEle(Matrix), MinEle(Matrix));

            Console.WriteLine("Dong co tong lon nhat la dong thu {0}", MaxRowIndex(Matrix) + 1);

            Console.WriteLine("Tong cac phan tu khong phai so nguyen to trong ma tran: " + SumNonPrime(Matrix));

            Console.Write("\nNhap index (0 - {0}) cua dong muon xoa ma: ", n-1);
            while (!int.TryParse(Console.ReadLine(), out k))
            {
                Console.Write("So khong hop le! Vui long nhap lai: ");
            }
            try
            {
                RemoveRowAt(ref Matrix, k);
                Console.WriteLine("Ma tran sau khi xoa dong {0} la:", k);
                PrintMatrix(Matrix);
            }
            catch (Exception ex) 
            {
                Console.WriteLine("Ma tran khong chua dong " + k);
            }

            Console.WriteLine("Ma tran sau khi xoa di cot chua phan tu lon nhat ({0}) la:", MaxEle(Matrix));
            RemoveColWithMaxValue(ref Matrix);
            PrintMatrix(Matrix);
        }
    }
}
