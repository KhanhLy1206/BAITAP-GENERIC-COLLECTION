using System;
using System.Collections.Generic;

class Bai7
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 7");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");

        List<int> list = new List<int>();
        int spt;

        Console.WriteLine("Nhap so phan tu: ");
        spt = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= spt; i++)
        {
            Console.WriteLine("Nhap phan tu thu " + i+":");
            int x = Convert.ToInt32(Console.ReadLine());
            list.Add(x);
        }
        int tg;
        for (int i = 0; i < list.Count-1; i++)
        {
            for (int j = i + 1; j < list.Count; j++)
            {
                if (list[i] > list[j])
                {
                    tg = list[i];
                    list[i] = list[j];
                    list[j] = tg;
                }
            }
        }     
        Console.WriteLine("Danh sach sau khi sap xep tang dan:");

        foreach (int x in list)
        {
            Console.WriteLine(x);
        }
    }
}