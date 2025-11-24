using System;

// ====================================================================
// 1. LỚP CƠ SỞ: PERSON (Cha)
// ====================================================================
public class Person
{
    // Fields
    protected string id;
    protected string fullName;

    // Properties
    public string Id { get => id; set => id = value; }
    public string FullName { get => fullName; set => fullName = value; }

    // Constructors
    public Person() { }

    public Person(string id, string fullName)
    {
        this.id = id;
        this.fullName = fullName;
    }

    // Phương thức nhập thông tin cơ bản (virtual để cho phép lớp con ghi đè)
    public virtual void Input()
    {
        Console.Write("Nhập Mã số:");
        Id = Console.ReadLine();

        Console.Write("Nhập Họ tên:");
        FullName = Console.ReadLine();
    }
}