using System;

// ====================================================================
// 2. LỚP STUDENT (Con của Person)
// ====================================================================
public class Student : Person
{
    private float averageScore;
    private string faculty;

    // Properties
    public float AverageScore { get => averageScore; set => averageScore = value; }
    public string Faculty { get => faculty; set => faculty = value; }

    // Constructors
    public Student() : base() { }

    public Student(string id, string fullName, float averageScore, string faculty)
        : base(id, fullName)
    {
        this.averageScore = averageScore;
        this.faculty = faculty;
    }

    // Override phương thức nhập thông tin
    public override void Input()
    {
        base.Input(); // Gọi hàm Input() của lớp Person (Nhập Mã số, Họ tên)

        Console.Write("Nhập Khoa:");
        Faculty = Console.ReadLine();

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
    }
}