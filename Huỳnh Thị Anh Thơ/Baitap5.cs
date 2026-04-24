using System;
using System.Xml;
namespace Huỳnh_Thị_Anh_Thơ
{
    public class Câu5
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Chuyển đổi nhiệt độ");
            Console.WriteLine("1. Từ Celsius sang Fahrenheit");
            Console.WriteLine("2. Từ Fahrenheit sang Celsius");
            Console.WriteLine("Chọn 1 hoặc 2");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                double doC, doF;
                Console.WriteLine("Nhập độ C:");
                doC = Convert.ToDouble(Console.ReadLine());
                doF = (doC * 1.8) + 32;
                Console.WriteLine($"{doC} độ C = {doF} độ F");
            }
            else if (choice == "2")
            {
                double doC, doF;
                Console.WriteLine("Nhập độ F:");
                doF = Convert.ToDouble(Console.ReadLine());
                doC = (doF - 32) * 1.8;
                Console.WriteLine($"{doF} độ F = {doC} độ C");
            }
            else
            {
                Console.WriteLine("Lựa chọn không hợp lệ!");
            }

        }
    }
}