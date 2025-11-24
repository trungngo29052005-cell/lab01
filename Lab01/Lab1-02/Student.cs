using System;

// ====================================================================
// ĐỊNH NGHĨA LỚP STUDENT
// ====================================================================
public class Student
{
    private string studentID;
    private string fullName;
    private float averageScore;
    private string faculty;

    // Properties
    public string StudentID { get => studentID; set => studentID = value; }
    public string FullName { get => fullName; set => fullName = value; }
    public float AverageScore { get => averageScore; set => averageScore = value; }
    public string Faculty { get => faculty; set => faculty = value; }

    // Constructors
    public Student() { }

    public Student(string studentID, string fullName, float averageScore, string faculty)
    {
        this.studentID = studentID;
        this.fullName = fullName;
        this.averageScore = averageScore;
        this.faculty = faculty;
    }

    // Phương thức nhập thông tin
    public void Input()
    {
        Console.Write("Nhập MSSV:");
        StudentID = Console.ReadLine();

        Console.Write("Nhập Họ tên Sinh viên:");
        FullName = Console.ReadLine();

        Console.Write("Nhập Điểm TB:");
        if (float.TryParse(Console.ReadLine(), out float score))
        {
            AverageScore = score;
        }
        else
        {
            Console.WriteLine("Lỗi: Điểm không hợp lệ, mặc định là 0.");
            AverageScore = 0.0f;
        }

        Console.Write("Nhập Khoa:");
        Faculty = Console.ReadLine();
    }
}