namespace BinaryStudentStorage.Models;

/// <summary>
/// Модель студента для збереження у бінарному форматі.
/// </summary>
public class Student
{
    public int OrderNo { get; set; }
    public string StudentName { get; set; } = string.Empty;
}
