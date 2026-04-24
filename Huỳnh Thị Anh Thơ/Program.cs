using System;
namespace Huỳnh_Thị_Anh_Thơ
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            while (true)
            {  
                Console.Clear();
                Console.WriteLine("CHƯƠNG TRÌNH BÀI TẬP C#");
                Console.WriteLine("Họ và tên: Huỳnh Thị Anh Thơ");
                Console.WriteLine("=============================");
                Console.WriteLine("1. Cộng hai số");
                Console.WriteLine("2. Hoán đổi giá trị hai biến");
                Console.WriteLine("3. Nhân hai số thực");
                Console.WriteLine("4. Chuyển đổi Feet sang Meter");
                Console.WriteLine("5. Chuyển đổi Celsius sang Fahrenheit và ngược lại");
                Console.WriteLine("6. Kiểm tra kích thước các kiểu dữ liệu");
                Console.WriteLine("7. In giá trị ASCII của ký tự");
                Console.WriteLine("8. Tính diện tích hình tròn");
                Console.WriteLine("9. Tính diện tích hình vuông");
                Console.WriteLine("10. Chuyển đổi ngày sang năm, tuần, ngày");
                Console.WriteLine("0. Thoát chương trình");
                Console.WriteLine("===========================================");
                Console.WriteLine("Chọn câu (0-10) hoặc 0 để thoát:");
                string luachon = Console.ReadLine();
                switch (luachon)
                {
                    case "1": Câu1.Run(); break;
                    case "2": Câu2.Run(); break;
                    case "3": Câu3.Run(); break;
                    case "4": Câu4.Run(); break;
                    case "5": Câu5.Run(); break;
                    case "6": Câu6.Run(); break;
                    case "7": Câu7.Run(); break;
                    case "8": Câu8.Run(); break;
                    case "9": Câu9.Run(); break;
                    case "10": Câu10.Run(); break;
                    default: Console.WriteLine("Không có lựa chọn này."); break;
                }
                Console.WriteLine("Nhấn phím bất kỳ để tiếp tục:");
                Console.ReadKey();
            }
                
        }

    }
}