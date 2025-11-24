using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        // === FIX HOÀN CHỈNH UTF-8 CHO TIẾNG VIỆT ===
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput(), Encoding.UTF8)
            {
                AutoFlush = true
            });
        }
        catch { }

        // === 2. LOGIC CHƯƠNG TRÌNH GIỮ NGUYÊN ===

        List<Student> studentList = new List<Student>();
        List<Teacher> teacherList = new List<Teacher>();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("=== MENU QUẢN LÝ NHÂN SỰ ===");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Thêm giáo viên");
            Console.WriteLine("3. Xuất danh sách sinh viên");
            Console.WriteLine("4. Xuất danh sách giáo viên");
            Console.WriteLine("5. Số lượng tổng (SV và GV)");
            Console.WriteLine("6. Lọc SV thuộc khoa \"CNTT\"");
            Console.WriteLine("7. Lọc GV có địa chỉ chứa \"Quận 9\"");
            Console.WriteLine("8. Xuất SV điểm TB cao nhất thuộc khoa \"CNTT\"");
            Console.WriteLine("9. Thống kê số lượng xếp loại SV");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng (0-9): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddStudent(studentList); break;
                case "2": AddTeacher(teacherList); break;
                case "3": DisplayStudentsInTable(studentList, "Tất cả Sinh viên"); break;
                case "4": DisplayTeachersInTable(teacherList, "Tất cả Giáo viên"); break;
                case "5": CountTotal(studentList, teacherList); break;
                case "6": FilterStudentsByFaculty(studentList, "CNTT"); break;
                case "7": FilterTeachersByAddress(teacherList, "Quận 9"); break;
                case "8": GetHighestScoreStudentInFaculty(studentList, "CNTT"); break;
                case "9": CountStudentRankings(studentList); break;
                case "0": exit = true; Console.WriteLine("Kết thúc chương trình."); break;
                default: Console.WriteLine("Tùy chọn không hợp lệ. Vui lòng chọn lại."); break;
            }
            Console.WriteLine();
        }
    }

    // ==== GIỮ NGUYÊN CÁC HÀM CỦA BẠN ====

    static void AddStudent(List<Student> studentList)
    {
        Console.WriteLine("=== Nhập thông tin sinh viên ===");
        Student student = new Student();
        student.Input();
        studentList.Add(student);
        Console.WriteLine("Thêm sinh viên thành công!");
    }

    static void AddTeacher(List<Teacher> teacherList)
    {
        Console.WriteLine("=== Nhập thông tin giáo viên ===");
        Teacher teacher = new Teacher();
        teacher.Input();
        teacherList.Add(teacher);
        Console.WriteLine("Thêm giáo viên thành công!");
    }

    static void DisplayStudentsInTable(IEnumerable<Student> students, string title)
    {
        Console.WriteLine($"=== Danh sách: {title} ===");
        if (!students.Any())
        {
            Console.WriteLine("Danh sách trống hoặc không tìm thấy sinh viên.");
            return;
        }

        string header = string.Format("{0,-10} | {1,-25} | {2,-25} | {3,-10}",
                                      "MSSV", "HỌ TÊN", "KHOA", "ĐIỂM TB");
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        foreach (Student student in students)
        {
            string row = string.Format("{0,-10} | {1,-25} | {2,-25} | {3,-10:F2}",
                                       student.Id,
                                       student.FullName,
                                       student.Faculty,
                                       student.AverageScore);
            Console.WriteLine(row);
        }
    }

    static void DisplayTeachersInTable(IEnumerable<Teacher> teachers, string title)
    {
        Console.WriteLine($"=== Danh sách: {title} ===");
        if (!teachers.Any())
        {
            Console.WriteLine("Danh sách trống hoặc không tìm thấy giáo viên.");
            return;
        }

        string header = string.Format("{0,-10} | {1,-25} | {2,-50}",
                                      "MÃ SỐ", "HỌ TÊN", "ĐỊA CHỈ");
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        foreach (Teacher teacher in teachers)
        {
            string row = string.Format("{0,-10} | {1,-25} | {2,-50}",
                                       teacher.Id,
                                       teacher.FullName,
                                       teacher.Address);
            Console.WriteLine(row);
        }
    }

    static void CountTotal(List<Student> studentList, List<Teacher> teacherList)
    {
        Console.WriteLine("=== Thống kê số lượng ===");
        Console.WriteLine($"Tổng số Sinh viên: {studentList.Count}");
        Console.WriteLine($"Tổng số Giáo viên: {teacherList.Count}");
        Console.WriteLine($"Tổng cộng (SV + GV): {studentList.Count + teacherList.Count}");
    }

    static void FilterStudentsByFaculty(List<Student> studentList, string facultyName)
    {
        var filteredStudents = studentList
            .Where(s => s.Faculty.Equals(facultyName, StringComparison.OrdinalIgnoreCase));

        DisplayStudentsInTable(filteredStudents, $"Sinh viên thuộc khoa \"{facultyName}\"");
    }

    static void FilterTeachersByAddress(List<Teacher> teacherList, string keyword)
    {
        var filteredTeachers = teacherList
            .Where(t => t.Address.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);

        DisplayTeachersInTable(filteredTeachers, $"Giáo viên có địa chỉ chứa \"{keyword}\"");
    }

    static void GetHighestScoreStudentInFaculty(List<Student> studentList, string facultyName)
    {
        var highestScoreStudent = studentList
            .Where(s => s.Faculty.Equals(facultyName, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(s => s.AverageScore)
            .Take(1);

        DisplayStudentsInTable(highestScoreStudent, $"Sinh viên điểm TB cao nhất khoa \"{facultyName}\"");
    }

    static void CountStudentRankings(List<Student> studentList)
    {
        Console.WriteLine("=== Thống kê số lượng xếp loại Sinh viên ===");

        if (!studentList.Any())
        {
            Console.WriteLine("Danh sách sinh viên trống.");
            return;
        }

        string GetRank(float score)
        {
            if (score >= 9.0f) return "Xuất sắc";
            if (score >= 8.0f) return "Giỏi";
            if (score >= 7.0f) return "Khá";
            if (score >= 5.0f) return "Trung bình";
            if (score >= 4.0f) return "Yếu";
            return "Kém";
        }

        var rankings = studentList
            .GroupBy(s => GetRank(s.AverageScore))
            .Select(g => new { Rank = g.Key, Count = g.Count() })
            .OrderByDescending(r => r.Count);

        Console.WriteLine("{0,-15} | {1}", "Xếp loại", "Số lượng");
        Console.WriteLine("-----------------------------");

        foreach (var rank in rankings)
        {
            Console.WriteLine("{0,-15} | {1}", rank.Rank, rank.Count);
        }
    }
}
