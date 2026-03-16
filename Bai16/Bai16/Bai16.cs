namespace Bai16
{
    class Bai16
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 16");
            Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118");
            Dictionary<char, int> dict = new Dictionary<char, int>();
            Console.WriteLine("Nhap chuoi: ");
            string str=Console.ReadLine();
            foreach(char c in str){
                if (dict.ContainsKey(c))
                {
                    dict[c]++;
                }
                else
                {
                    dict.Add(c, 1);
                }
                Console.WriteLine("So lan xuat hien:");
                foreach (var item in dict)
                {
                    Console.WriteLine(item.Key + " : " + item.Value);
                }
            }
        }
    }
}
