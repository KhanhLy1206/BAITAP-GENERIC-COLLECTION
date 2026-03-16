using System;
using System.Collections.Generic;

namespace Bai15
{
    class Bai15
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 15");
            Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");

            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("hello", "xin chao");
            dict.Add("book", "sach");
            dict.Add("computer", "may tinh");
            dict.Add("student", "sinh vien");

            Console.WriteLine("Nhap tu tieng Anh can tra:");
            string eng = Console.ReadLine();

            if (dict.ContainsKey(eng))
            {
                Console.WriteLine("Nghia tieng Viet: " + dict[eng]);
            }
            else
            {
                Console.WriteLine("Khong tim thay tu!");
            }
        }
    }
}