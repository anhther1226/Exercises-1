using System;
namespace Huỳnh_Thị_Anh_Thơ
{
    public class Câu9
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            double canh, dientich;
            Console.WriteLine("Nhập độ dài cạnh:");
            canh = Convert.ToDouble(Console.ReadLine());
            dientich = canh * canh;
            Console.WriteLine($"Diện tích hình vuông S = {dientich}");
        }
    }
}