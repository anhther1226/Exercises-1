using System;
namespace Huỳnh_Thị_Anh_Thơ
{
    public class Câu7
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Nhập vào một kí tự:");
            char kytu = Console.ReadKey().KeyChar;
            Console.WriteLine();
            int maAscii = (int)kytu;
            Console.WriteLine($"Mã ASCII của ký tự {kytu} là: {maAscii}");
        }
    }
}