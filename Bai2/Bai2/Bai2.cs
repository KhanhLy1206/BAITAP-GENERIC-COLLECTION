class Bai2
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 2 ");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");
        List<int> list = new List<int>();
        int spt;
        Console.WriteLine("Nhap so phan tu: ");
        spt = Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= spt; i++)
        {
            Console.WriteLine("Nhap phan tu thu: " + i);
            int x= Convert.ToInt32(Console.ReadLine());
            list.Add(x);
        }
        
        int sum = 0;
        for (int i = 0; i < list.Count; i++)
        {
            sum = sum + list[i];
        }
        Console.WriteLine("Tong cac phan tu: " + sum);
    }
    
}