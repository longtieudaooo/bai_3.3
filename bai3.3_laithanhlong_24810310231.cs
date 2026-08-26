using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Nhập vào số nguyên dương N: ");
        if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
        {
            // Kiểm tra Số hoàn hảo & Số nguyên tố
            string perfectMsg = IsPerfectNumber(n) ? $"{n} là Số hoàn hảo!" : $"{n} KHÔNG là Số hoàn hảo.";
            string primeMsg = IsPrime(n) ? $"{n} là Số nguyên tố." : $"{n} KHÔNG là Số nguyên tố.";

            // In thông báo trùng khớp với TestCase
            Console.Write($"{perfectMsg} {primeMsg} ");
            
            // In dãy Fibonacci
            Console.Write($"Dãy Fibonacci {n} số: ");
            PrintFibonacci(n);
        }
        else
        {
            Console.WriteLine("Vui lòng nhập một số nguyên dương hợp lệ!");
        }
    }

    // 1. Hàm kiểm tra Số Nguyên Tố
    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        // Kiểm tra ước số từ 2 đến √n
        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0) return false;
        }
        return true;
    }

    // 2. Hàm kiểm tra Số Hoàn Hảo (Tổng các ước nhỏ hơn n bằng n)
    static bool IsPerfectNumber(int n)
    {
        if (n < 2) return false;
        int sum = 0;
        for (int i = 1; i <= n / 2; i++)
        {
            if (n % i == 0) sum += i;
        }
        return sum == n;
    }

    // 3. Hàm in N số đầu tiên của dãy Fibonacci
    static void PrintFibonacci(int n)
    {
        long a = 0, b = 1;
        for (int i = 0; i < n; i++)
        {
            Console.Write(a);
            if (i < n - 1) Console.Write(", ");
            
            long next = a + b;
            a = b;
            b = next;
        }
        Console.WriteLine();
    }
}
