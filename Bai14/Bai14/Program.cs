using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai14
{
    class Bai14
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 14");
            Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");

            List<Student> list_student = new List<Student>();
            int spt;

            Console.WriteLine("Nhap vao so sinh vien: ");
            spt = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= spt; i++)
            {
                Console.WriteLine("Nhap sinh vien thu " + i + ":");

                Student student = new Student();

                Console.WriteLine("Nhap ID: ");
                student.Id = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Nhap ten: ");
                student.Name = Console.ReadLine();

                if (!list_student.Exists(s => s.Id == student.Id))
                {
                    list_student.Add(student);
                }
                else
                {
                    Console.WriteLine("ID da ton tai!");
                    i--;
                }
            }

            Console.WriteLine("Danh sach sinh vien:");
            foreach (Student sv in list_student)
            {
                Console.WriteLine("ID: " + sv.Id + " - Ten: " + sv.Name);
            }

            Console.WriteLine("Nhap id sinh vien can xoa:");
            int id_xoa = Convert.ToInt32(Console.ReadLine());

            bool timThay = false;

            foreach (Student sv in list_student)
            {
                if (sv.Id == id_xoa)
                {
                    
                    timThay = true;
                    break;
                }
            }

            if (timThay)
            {
                list_student.RemoveAll(s => s.Id == id_xoa);
                Console.WriteLine("Da xoa sinh vien co ID = " + id_xoa);
            }
            else
            {
                Console.WriteLine("Khong tim thay sinh vien!");
            }
            Console.WriteLine("Danh sach sinh vien sau khi xoa:");
            foreach (Student sv in list_student)
            {
                Console.WriteLine("ID: " + sv.Id + " - Ten: " + sv.Name);
            }
        }
    }
}