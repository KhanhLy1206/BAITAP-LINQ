using System;
using System.Collections.Generic;
using System.Linq;

class Bai19
{
    static void Main()
    {
        Console.WriteLine("Bai 19");
        Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

        int maxCount = numbers.GroupBy(x => x).Max(g => g.Count());

        var result = numbers
            .GroupBy(x => x)
            .Where(g => g.Count() == maxCount);

        foreach (var g in result)
        {
            Console.WriteLine("So: " + g.Key+" xuat hien nhieu nhat" + " - So lan: " + g.Count());
        }
    }
}