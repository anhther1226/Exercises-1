using System;
namespace Huỳnh_Thị_Anh_Thơ
{
    public class Câu6
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Kích thước của các kiểu dữ liệu trong C#:");
            Console.WriteLine($"Size of Bool: {sizeof(bool)} byte");
            Console.WriteLine($"Size of Char: {sizeof(char)} bytes (Unicode)");
            Console.WriteLine($"Size of Sbyte: {sizeof(sbyte)} byte");
            Console.WriteLine($"Size of Byte: {sizeof(byte)} byte");
            Console.WriteLine($"Size of Short: {sizeof(short)} bytes");
            Console.WriteLine($"Size of Int: {sizeof(int)} bytes");
            Console.WriteLine($"Size of Long: {sizeof(long)} bytes");
            Console.WriteLine($"Size of Float: {sizeof(float)} bytes");
            Console.WriteLine($"Size of Double: {sizeof(double)} bytes");
            Console.WriteLine($"Size of Decimal: {sizeof(decimal)} bytes");
        }
    }
}