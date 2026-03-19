class Bai1
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bai 1");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
        var result = numbers.Where(so => so % 2 == 0);
        Console.WriteLine("Danh sach so chia het cho 2:");
        foreach(int e in result)
        {
            Console.WriteLine(e);
        }
    }
}