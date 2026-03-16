using System.Linq;

namespace Bai12
{
    class Bai12
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 11");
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
            Console.WriteLine("Danh sach sinh vien: ");
            foreach (Student sv in list_student)
            {
                Console.WriteLine("ID: " + sv.Id + " - " + "Ten: " + sv.Name);
            }
            Console.WriteLine("Nhap ten sinh vien can tim:");
            string ten = Console.ReadLine();

            bool timThay = false;

            foreach (Student sv in list_student)
            {
                if (sv.Name == ten)
                {
                    Console.WriteLine("Tim thay: ID = " + sv.Id + " - Ten = " + sv.Name);
                    timThay = true;
                }
            }

            if (!timThay)
            {
                Console.WriteLine("Khong tim thay sinh vien!");
            }


        }
    }
}
