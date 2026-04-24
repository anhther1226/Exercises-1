using System;
namespace Huỳnh_Thị_Anh_Thơ
{
    public class Câu2
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int a = 2, b = 6;
            Console.WriteLine($"Trước khi hoán đổi: a = {a}, b = {b}");
            (a, b) = (b, a);
            Console.WriteLine($"Sau khi hoán đổi: a = {a}, b = {b}");
        }
    }
}