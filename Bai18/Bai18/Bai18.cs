using Bai18;

namespace Bai18
{
    class Bai18
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Bai 18");
            Console.WriteLine("Nguyen Thi Khanh Ly - 23115053122118 - 225LTC#02");
            List<Student> students = new List<Student>() {
                new Student { Id = 1, Name = "An", Score = 8 },
                new Student { Id = 2, Name = "Binh", Score = 6 },
                new Student { Id = 3, Name = "Chi", Score = 9 },
                new Student { Id = 4, Name = "Dung", Score = 7 } };
            Console.WriteLine("Danh sach sinh vien  ");
            foreach (var student in students)
            {
                Console.WriteLine("Id= " + student.Id + " " + "Name= " + student.Name + " " + "Score= " + student.Score);
            }
            var result = students.GroupBy(sv =>
            {
                if (sv.Score >= 8.0) return "Gioi";
                else if (sv.Score >= 6) return "Kha";
                else return "Trung binh";
            });
            Console.WriteLine("Danh sach sinh vien theo nhom");
            foreach (var group in result) {
                Console.WriteLine("Xep loai " + group.Key );
                foreach (var sv in group) {
                    Console.WriteLine("Id= " + sv.Id + " " + "Name= " + sv.Name + " " + "Score= " + sv.Score);

                }
            }
        }
    }
}