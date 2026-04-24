using System;
namespace Huỳnh_Thị_Anh_Thơ
{
    public class Câu8
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            double r, dientich;
            const double PI = 3.14;
            Console.WriteLine("Nhập bán kính:");
            r = Convert.ToDouble(Console.ReadLine());
            dientich = r * r * PI;
            Console.WriteLine($"Diện tích hình tròn S = {dientich}");
        }
    }
}
