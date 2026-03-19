using Bai17;

namespace Bai17
{
    class Bai17
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 17");
            Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
            List<Student> students = new List<Student>() {
                new Student { Id = 1, Name = "An", Score = 8 },
                new Student { Id = 2, Name = "Binh", Score = 6 },
                new Student { Id = 3, Name = "Chi", Score = 9 },
                new Student { Id = 4, Name = "Dung", Score = 7 } };
            var result = students.Average(sv => sv.Score);
            Console.WriteLine("Danh sach sinh vien  ");
            foreach (var student in students)
            {
                Console.WriteLine("Id= " + student.Id + " " + "Name= " + student.Name + " " + "Score= " + student.Score);
            }
            Console.WriteLine("Diem tb = " + result);
        }
    }
}