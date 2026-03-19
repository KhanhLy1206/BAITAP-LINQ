namespace Bai14
{
    class Bai14
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 14");
            Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
            List<Student> students = new List<Student>() {
                new Student { Id = 1, Name = "An", Score = 8 },
                new Student { Id = 2, Name = "Binh", Score = 6 },
                new Student { Id = 3, Name = "Chi", Score = 9 },
                new Student { Id = 4, Name = "Dung", Score = 7 } };
            var kiemtra = students.Any(sv => sv.Score < 5);
            var result = students.Where(sv => sv.Score > 5);           
            if (kiemtra == true)
            {
                Console.WriteLine("Co sinh vien rot!");
            foreach (var student in result)
                {
                    Console.WriteLine("Id= " + student.Id + " " + "Name= " + student.Name + " " + "Score= "
                    + student.Score);
                }        
            }
            else
            {
                Console.WriteLine("Khong co sinh vien nao rot!");
            }   
        }
    }
}