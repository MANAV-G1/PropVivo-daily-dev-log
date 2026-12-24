public class StudentServiceapp
{
    static void Main()
    {
        var studentService = new StudentService();


        // Query 1 - Names -

        studentService.Names();

        // Query 2 - Filter -

        studentService.FilterData();


        // Query 3 - Sort by GPA -

        studentService.SortByGpa();

        // Query 4 - Sort by Department -   

        studentService.SortByDept();




    }
}




public class StudentService
{
    //In C#, a record is a special reference type (introduced in C# 9) 
    // designed primarily for storing immutable data with built-in value-based equality.
    // using a record saved us from writing 20+ lines of boilerplate class code just to 
    // hold student data.

    // Define a temp DTOs
    public record Student(int Id, string Name, string Department, int Age, double GPA);
    public record CourseEnrollment(int StudentId, string CourseName);

    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav",   "CS",   20, 8.9),
            new(2, "Priya",   "CS",   21, 9.4),
            new(3, "Rohan",   "ECE",  22, 7.2),
            new(4, "Ananya",  "MECH", 20, 8.1),
            new(5, "Vikram",  "CS",   23, 6.5),
            new(6, "Neha",    "ECE",  21, 8.9),
            new(7, "Kabir",   "MECH", 22, 7.8)
        ];
    }

    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }



    public List<Student> Names()
    {

        var students = GetStudents();

        //var names = students.Select(s => s.Name);
        var summaries = students.Select(s => new { FullName = s.Name.ToUpper(), IsHonors = s.GPA >= 8.5 }).ToList();

        Console.WriteLine("Student names : ");

        foreach (var summary in summaries)
        {
            Console.WriteLine($"Full Name: {summary.FullName}, Is Gpa >= 8.5 : {summary.IsHonors}");
        }

        return new List<Student>();
    }


    public List<Student> FilterData()
    {
        var students = GetStudents();

        var csStudents = students.Where(s => s.Department == "CS");
        //var csStudents = students.Where(s => s.Department == "CS" && s.GPA > 8.5);

        Console.WriteLine("Filtered CS Students:");

        foreach (var student in csStudents)
        {
            Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Department: {student.Department}, Age: {student.Age}, GPA: {student.GPA}");
        }
        return new List<Student>();
    }


    public List<Student> SortByGpa()
    {
        var students = GetStudents();

        var sortedByGPA = students.OrderByDescending(s => s.GPA);

        Console.WriteLine("Students sorted by GPA (descending):");

        foreach (var student in sortedByGPA)
        {
            Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Department: {student.Department}, Age: {student.Age}, GPA: {student.GPA}");
        }
        return new List<Student>();
    }

    public List<Student> SortByDept()
    {
        var students = GetStudents();
        var sortedByDept = students.OrderBy(s => s.Department)
                                   .ThenByDescending(s => s.GPA);

        Console.WriteLine("Students sorted by Department (ascending) and GPA (descending):");

        foreach (var student in sortedByDept)
        {
            Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Department: {student.Department}, Age: {student.Age}, GPA: {student.GPA}");
        }
        return new List<Student>();
    }


}