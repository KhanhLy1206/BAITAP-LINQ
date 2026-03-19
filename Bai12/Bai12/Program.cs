namespace Bai12
{
    class Bai12
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 12");
            Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
            List<Student> students = new List<Student>() {
                new Student { Id = 1, Name = "An", Score = 8 },
                new Student { Id = 2, Name = "Binh", Score = 6 },
                new Student { Id = 3, Name = "Chi", Score = 9 },
                new Student { Id = 4, Name = "Dung", Score = 7 } };
            var dem = students.Count(sv => sv.Score == 7);
            Console.WriteLine("Co "+dem+ " sinh vien co diem == 7: ");
            var result = students.Where(sv => sv.Score == 7);
            foreach (var student in result) {
                Console.WriteLine("Id= " + student.Id + " " + "Name= " + student.Name + " " + "Score= " 
                    + student.Score);

            }
        }
    }
}