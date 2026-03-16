class Bai8
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 8");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");
        List<int> list = new List<int>();
        int spt;
        Console.WriteLine("Nhap vao so phan tu: ");
        spt=Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= spt; i++) {
            Console.WriteLine("Nhap vao phan tu thu " + i + ":");
            int x= Convert.ToInt32(Console.ReadLine());
            list.Add(x);
        }
        Console.WriteLine("Ket qua sau khi dao nguoc");
        for (int i = list.Count - 1; i >= 0; i--) { 
            Console.WriteLine(list[i]);
        }
    }
}