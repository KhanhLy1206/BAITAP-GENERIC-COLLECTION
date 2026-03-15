using System.Buffers;

class Bai6
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 6 ");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");
        List<string> list = new List<string>();
        int spt;
        Console.WriteLine("Nhap so phan tu: ");
        spt = Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= spt; i++)
        {
            Console.WriteLine("Nhap chuoi thu " + i);
            string str = Console.ReadLine();
            list.Add(str);
        }
        Console.WriteLine("Nhap chuoi can tim: ");
        string str_tim = Console.ReadLine();
        if (list.Contains(str_tim))
        {
            Console.WriteLine("Tim thay "+str_tim+" trong danh sach!");
        }
        else
        {
            Console.WriteLine("Khong tim thay chuoi trong danh sach!");
        }
        
    }
}