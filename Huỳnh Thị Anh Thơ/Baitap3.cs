using System;
namespace Huỳnh_Thị_Anh_Thơ
{
    public class Câu3
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Nhập số thực thứ nhất:");
            float f1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thực thứ hai:");
            float f2 = float.Parse(Console.ReadLine());
            Console.WriteLine($"Tích của hai số thực: {f1 * f2}");
        }
    }
}