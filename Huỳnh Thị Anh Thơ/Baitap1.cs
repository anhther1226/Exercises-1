using System;
namespace Huỳnh_Thị_Anh_Thơ
{ 
    public class Câu1
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            double sothunhat, sothuhai, tong;
            Console.WriteLine("Nhập số thứ nhất:");
            sothunhat = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai:");
            sothuhai = Convert.ToDouble(Console.ReadLine());
            tong = sothunhat + sothuhai;
            Console.WriteLine("Tổng của hai số {0} và {1} là: {2}", sothunhat, sothuhai, tong);
        }

    }
}