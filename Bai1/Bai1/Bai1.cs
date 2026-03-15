class Bai1
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 1");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");
        List<int> list = new List<int>();
        //int spt;
        list.Add(1);
        list.Add(2);
        list.Add(3);
        list.Add(4);
        list.Add(5);
        //Console.WriteLine("Nhap vao so phan tu: ");
        //spt=Convert.ToInt32(Console.ReadLine());
        //for(int i=1; i<=spt; i++)
        //{
        //    Console.WriteLine("Nhap vao phan thu thu " + i);
        //    int x= Convert.ToInt32(Console.ReadLine());
        //    list.Add(x);
        //}
        Console.WriteLine("Danh sach cac so:");
        for (int i = 0; i <list.Count; i++) { 
            Console.WriteLine(list[i]);
        }
    }
}