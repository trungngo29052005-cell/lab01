using System;

// ====================================================================
// 3. LỚP TEACHER (Con của Person)
// ====================================================================
public class Teacher : Person
{
    private string address;

    // Property
    public string Address { get => address; set => address = value; }

    // Constructors
    public Teacher() : base() { }

    public Teacher(string id, string fullName, string address)
        : base(id, fullName)
    {
        this.address = address;
    }

    // Override phương thức nhập thông tin
    public override void Input()
    {
        base.Input(); // Gọi hàm Input() của lớp Person (Nhập Mã số, Họ tên)

        Console.Write("Nhập Địa chỉ:");
        Address = Console.ReadLine();
    }
}