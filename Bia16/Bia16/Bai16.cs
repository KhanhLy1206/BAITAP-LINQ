class Bai16 {
    public static void Main(String[] args) {
        Console.WriteLine("Bai 16");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
        List<int> list = new List<int> { 1,2,2,3,4,4,5};
        var result = list.Sum(x => x);
        Console.WriteLine("Tong = "+result);
    }
}