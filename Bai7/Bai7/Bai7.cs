class Bai7
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 7");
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

        var kiemtra = list.Any(n => n>10);
        var result = list.Where(n => n > 10);
        if (kiemtra == true)
        {
            Console.WriteLine("Danh sach co chua cac so lon hon 10 gom: ");
            foreach (int so in result) { Console.WriteLine(so); }
        }
        else
        {
            Console.WriteLine("Danh sach khong chua cac so lon hon 10");
        }
            
    }
}