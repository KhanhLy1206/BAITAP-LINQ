namespace Bai13
{
    class Bai13
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 13");
            Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
            List<Student> students = new List<Student>() {
                new Student { Id = 1, Name = "An", Score = 8 },
                new Student { Id = 2, Name = "Binh", Score = 6 },
                new Student { Id = 3, Name = "Chi", Score = 9 },
                new Student { Id = 4, Name = "Dung", Score = 7 } };
            var result = students.FirstOrDefault(sv => sv.Score == 7);
            Console.WriteLine("Sinh vien dau tien co diem=7: ");
            if(result != null)
            {
                Console.WriteLine("Id= " + result.Id + " " + "Name= " + result.Name + " " + "Score= "
                + result.Score);
            }

        }
    }
}