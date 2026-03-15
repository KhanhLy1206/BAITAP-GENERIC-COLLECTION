using System.Buffers;

class Bai5
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai5 ");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");
        List<string> list = new List<string>();
        int spt;
        Console.WriteLine("Nhap so sinh vien: ");
        spt= Convert.ToInt32(Console.ReadLine());
        for(int i = 1; i <=spt; i++)
        {
            Console.WriteLine("Nhap ten sinh vien thu: "+i);
            string sv = Console.ReadLine();
            list.Add(sv);
        }
        Console.WriteLine("Nhap ten sinh vien can xoa: ");
        string sv_xoa= Console.ReadLine();
        if (list.Contains(sv_xoa))
        {
            list.Remove(sv_xoa);
            Console.WriteLine("Da xoa sinh vien.");
        }
        else {
            Console.WriteLine("Khong tim thay ten sinh vien can xoa!");
        }
        Console.WriteLine("Danh sach sinh vien sau khi xoa: ");
        foreach (string s in list) { 
            Console.WriteLine(s);
        }
    }
}