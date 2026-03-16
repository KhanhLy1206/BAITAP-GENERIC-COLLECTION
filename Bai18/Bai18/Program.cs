namespace Bai18
{
    class Bai18
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 18");
            Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");
            List<Student> list_student = new List<Student>();
            int spt;
            Console.WriteLine("Nhap vao so sinh vien: ");
            spt = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= spt; i++)
            {
                Console.WriteLine("Nhap sinh vien thu " + i + ":");
                Student student = new Student();
                Console.WriteLine("Nhap ten: ");
                student.Name = Console.ReadLine();
                Console.WriteLine("Nhap diem: ");
                student.Score = Convert.ToDouble(Console.ReadLine());
                list_student.Add(student);
            }

            Console.WriteLine("Danh sach sinh vien: ");
            foreach (Student sv in list_student)
            {
                Console.WriteLine("Name: " + sv.Name + " - " + "Score: " + sv.Score);
            }
            double diem_max = list_student[0].Score;
            Student sv_max = list_student[0];
            foreach(Student sv in list_student)
            {
                if(sv.Score > diem_max)
                {
                    sv.Score = diem_max;
                    sv_max= sv;
                }
            }
            Console.WriteLine("Sinh vien co diem cao nhat:");
            Console.WriteLine("Ten: " + sv_max.Name + " - Diem: " + sv_max.Score);
        }
    }
}
