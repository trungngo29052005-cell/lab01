using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;

// ====================================================================
// LỚP PROGRAM VÀ CÁC HÀM CHỨC NĂNG (LINQ)
// ====================================================================
class Program
{
    static void Main()
    {
        // Khắc phục lỗi Tiếng Việt
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        try
        {
            // Thiết lập luồng output để đảm bảo Console Windows sử dụng UTF-8
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput(), Encoding.UTF8) { AutoFlush = true });
        }
        catch { }

        List<Student> studentList = new List<Student>();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("=== MENU ===");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Xuất danh sách sinh viên");
            Console.WriteLine("3. Lọc SV theo Khoa (Nhập từ bàn phím)");
            Console.WriteLine("4. Xuất SV có điểm TB >= 5");
            Console.WriteLine("5. Sắp xếp SV theo điểm TB tăng dần");
            Console.WriteLine("6. Lọc SV có điểm TB >= 5 VÀ theo Khoa (Nhập từ bàn phím)");
            Console.WriteLine("7. Xuất SV có điểm TB cao nhất thuộc Khoa (Nhập từ bàn phím)");
            Console.WriteLine("8. Thống kê số lượng xếp loại");
            Console.WriteLine("9. Thoát"); // Đã sửa từ 9 thành 0 để đồng bộ với case "0"
            Console.Write("Chọn chức năng (1-9): ");

            string choice = Console.ReadLine();
            string facultyInput; // Biến dùng để nhận tên khoa từ bàn phím

            switch (choice)
            {
                case "1": AddStudent(studentList); break;
                case "2": DisplayStudentsInTable(studentList, "Tất cả sinh viên"); break;

                case "3":
                    Console.Write("Nhập tên Khoa cần tìm (VD: CNTT): ");
                    facultyInput = Console.ReadLine();
                    FilterByFaculty(studentList, facultyInput);
                    break;

                case "4": FilterByMinScore(studentList, 5.0f); break;
                case "5": SortByAverageScore(studentList); break;

                case "6":
                    Console.Write("Nhập tên Khoa cần tìm (VD: CNTT): ");
                    facultyInput = Console.ReadLine();
                    FilterByScoreAndFaculty(studentList, 5.0f, facultyInput);
                    break;

                case "7":
                    Console.Write("Nhập tên Khoa cần tìm (VD: CNTT): ");
                    facultyInput = Console.ReadLine();
                    GetHighestScoreStudentInFaculty(studentList, facultyInput);
                    break;

                case "8": CountRankings(studentList); break;
                case "0": exit = true; Console.WriteLine("Kết thúc chương trình."); break;
                default: Console.WriteLine("Tùy chọn không hợp lệ. Vui lòng chọn lại."); break;
            }
            Console.WriteLine();
        }
    }

    // Hàm 1: Thêm sinh viên
    static void AddStudent(List<Student> studentList)
    {
        Console.WriteLine("=== Nhập thông tin sinh viên ===");
        Student student = new Student();
        student.Input();
        studentList.Add(student);
        Console.WriteLine("Thêm sinh viên thành công!");
    }

    // HIỂN THỊ SINH VIÊN DƯỚI DẠNG BẢNG CÓ ĐỊNH DẠNG CỘT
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
                                       student.StudentID,
                                       student.FullName,
                                       student.Faculty,
                                       student.AverageScore);
            Console.WriteLine(row);
        }
    }

    // --- CÁC HÀM LINQ ---

    // Hàm 3: Xuất SV thuộc khoa
    static void FilterByFaculty(List<Student> studentList, string facultyName)
    {
        var filteredStudents = studentList
            .Where(s => s.Faculty.Equals(facultyName, StringComparison.OrdinalIgnoreCase));

        DisplayStudentsInTable(filteredStudents, $"Sinh viên thuộc khoa \"{facultyName}\"");
    }

    // Hàm 4: Xuất SV có điểm TB >= minScore
    static void FilterByMinScore(List<Student> studentList, float minScore)
    {
        var filteredStudents = from s in studentList
                               where s.AverageScore >= minScore
                               select s;

        DisplayStudentsInTable(filteredStudents, $"Sinh viên có điểm TB >= {minScore}");
    }

    // Hàm 5: Sắp xếp SV theo điểm TB tăng dần
    static void SortByAverageScore(List<Student> studentList)
    {
        var sortedStudents = studentList.OrderBy(s => s.AverageScore);

        DisplayStudentsInTable(sortedStudents, "Sinh viên sắp xếp theo điểm TB tăng dần");
    }

    // Hàm 6: Xuất SV có điểm TB >= minScore VÀ thuộc khoa
    static void FilterByScoreAndFaculty(List<Student> studentList, float minScore, string facultyName)
    {
        var filteredStudents = from s in studentList
                               where s.AverageScore >= minScore &&
                                     s.Faculty.Equals(facultyName, StringComparison.OrdinalIgnoreCase)
                               select s;

        DisplayStudentsInTable(filteredStudents, $"Sinh viên ĐTB >= {minScore} và thuộc khoa \"{facultyName}\"");
    }

    // Hàm 7: Xuất SV có điểm TB cao nhất thuộc khoa
    static void GetHighestScoreStudentInFaculty(List<Student> studentList, string facultyName)
    {
        var highestScoreStudent = studentList
            .Where(s => s.Faculty.Equals(facultyName, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(s => s.AverageScore)
            .Take(1);

        DisplayStudentsInTable(highestScoreStudent, $"Sinh viên điểm TB cao nhất khoa \"{facultyName}\"");
    }

    // Hàm 8: Thống kê số lượng xếp loại
    static void CountRankings(List<Student> studentList)
    {
        Console.WriteLine("=== Thống kê số lượng xếp loại ===");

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

        // Định dạng bảng thống kê
        Console.WriteLine("{0,-15} | {1}", "Xếp loại", "Số lượng");
        Console.WriteLine("-----------------------------");

        foreach (var rank in rankings)
        {
            Console.WriteLine("{0,-15} | {1}", rank.Rank, rank.Count);
        }
    }
}