using System;
using System.Collections.Generic;
using System.Linq;

class Bai15
{
    static void Main()
    {
        Console.WriteLine("Bai 15");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

        var result = numbers.Distinct();
        Console.WriteLine("Ket qua:");
        foreach (var n in result)
        {
            Console.Write(n + " ");
        }
    }
}