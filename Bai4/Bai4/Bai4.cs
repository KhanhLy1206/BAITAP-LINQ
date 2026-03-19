class Bai4
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 4");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
        List<int> list = new List<int>();
        int spt;
        Console.WriteLine("Nhap so phan tu");
        spt = Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= spt; i++)
        {
            Console.WriteLine("Nhap phan tu thu " + i + ": ");
            int x = Convert.ToInt32(Console.ReadLine());
            list.Add(x);
        }
        Console.WriteLine("Danh sach");
        foreach (int so in list) { Console.WriteLine(so); }
        Console.WriteLine("Danh sach sau khi sap xep giam dan: ");
        var result = list.OrderByDescending(n => n).ToList();
        foreach (int so in result) { Console.WriteLine(so); }

    }

}