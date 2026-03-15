using System;
using System.Collections.Generic;

class Bai4
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 4 ");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");

        List<int> list = new List<int>();
        int spt;

        Console.WriteLine("Nhap so phan tu: ");
        spt = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= spt; i++)
        {
            Console.WriteLine("Nhap phan tu thu: " + i);
            int x = Convert.ToInt32(Console.ReadLine());
            list.Add(x);
        }

        int dem = 0;

        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] % 2 == 0)
                dem++;
        }

        Console.WriteLine("Co " + dem+" so chan");
    }
}