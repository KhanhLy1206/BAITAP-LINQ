class Bai2
{
    public static void Main (string[] args)
    {
        Console.WriteLine("Bai 2");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
        var result = numbers.Where(so => so > 5);
        Console.WriteLine("Ket qua");
        foreach (int n in result)
        {
            Console.WriteLine(n);
        }
    }
}