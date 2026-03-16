using Bai13;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai13
{
    class Bai13
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 13");
            Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");
            List<Student> list_student = new List<Student>();
            Student sv1= new Student(1,"Ly");
            Student sv2 = new Student(2, "Chau");
            Student sv3 = new Student(3, "Kiet");
            Student sv4 = new Student(4, "Duy");
            list_student.Add(sv1);
            list_student.Add(sv2);
            list_student.Add(sv3);
            list_student.Add(sv4);
            Console.WriteLine("Danh sach gom "+list_student.Count+" sinh vien");
            Console.WriteLine("Danh sach sinh vien:");
            foreach (Student sv in list_student)
            {
                Console.WriteLine("ID: " + sv.Id + " - Ten: " + sv.Name);
            }
        }
    }
}