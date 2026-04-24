using System;
namespace Huỳnh_Thị_Anh_Thơ
{
    public class Câu4
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            double feet, meter;
            Console.WriteLine("Nhập số feet:");
            feet = Convert.ToDouble(Console.ReadLine());
            meter = feet * 0.3048;
            Console.WriteLine($"{feet} feet = {meter} meter");
        }
    }
}