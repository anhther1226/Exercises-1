using System;
namespace Huỳnh_Thị_Anh_Thơ
{
    public class Câu10
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Nhập số ngày cần chuyển đổi:");
            int totalDays = int.Parse(Console.ReadLine());
            int years = totalDays / 365;
            int remainingDaysAfterYears = totalDays % 365;
            int weeks = remainingDaysAfterYears / 7;
            int days = remainingDaysAfterYears % 7;
            Console.Write($"{totalDays} ngày tương đương với: ");
            Console.WriteLine($"{years} năm {weeks} tuần {days} ngày.");
        }
    }
}
