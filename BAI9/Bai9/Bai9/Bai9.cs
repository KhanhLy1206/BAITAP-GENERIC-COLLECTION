class Bai9
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 9");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");
        List<int> list = new List<int>();
        int spt;
        Console.WriteLine("Nhap vao so phan tu: ");
        spt = Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= spt; i++)
        {
            Console.WriteLine("Nhap vao phan tu thu " + i + ":");
            int x = Convert.ToInt32(Console.ReadLine());
            list.Add(x);
        }
        Console.WriteLine("Ket qua");
        List<int> new_list= list.Distinct().ToList();
        foreach (var item in new_list)
        {
            Console.WriteLine(item);
        }
    }
}