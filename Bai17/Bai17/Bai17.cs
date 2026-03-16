using System;
using System.Collections.Generic;

class Bai17
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 17 ");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");

        List<int> list = new List<int>();
        Dictionary<int, int> dict = new Dictionary<int, int>();
        int spt;

        Console.WriteLine("Nhap so phan tu: ");
        spt = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= spt; i++)
        {
            Console.WriteLine("Nhap phan tu thu: " + i);
            int x = Convert.ToInt32(Console.ReadLine());
            list.Add(x);
        }

        foreach(int num in list)
        {
            if (dict.ContainsKey(num))
            {
                dict[num]++;
            }
            else
            {
                dict.Add(num, 1);
            }
        }
        int maxCount = 0;
        int soNhieuNhat = 0;

        foreach (var item in dict)
        {
            if (item.Value > maxCount)
            {
                maxCount = item.Value;
                soNhieuNhat = item.Key;
            }
        }

        Console.WriteLine("So xuat hien nhieu nhat: " + soNhieuNhat);
        Console.WriteLine("So lan xuat hien: " + maxCount);
    }
}