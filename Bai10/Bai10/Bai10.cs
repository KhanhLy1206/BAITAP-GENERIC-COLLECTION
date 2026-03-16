using System;
using System.Collections.Generic;

class Bai10
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 10 ");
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

        int min = list[0];

        for (int i = 0; i < list.Count; i++)
        {
            if (min > list[i])
                min = list[i];
        }

        Console.WriteLine("Min = " + min);
    }
}