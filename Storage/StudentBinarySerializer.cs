using System.Text;
using BinaryStudentStorage.Models;

namespace BinaryStudentStorage.Storage;

/// <summary>
/// Відповідає за запис і відновлення списку студентів у бінарному файлі.
///
/// Формат одного запису (угода між записом та читанням):
///   1. OrderNo    — 4 байти (Int32, little-endian)
///   2. NameLength — 4 байти (Int32, кількість байтів імені в UTF-8)
///   3. NameBytes  — N байтів (рядок у кодуванні UTF-8; якщо N == 0, байти не пишуться)
/// </summary>
public static class StudentBinarySerializer
{
    public static void SaveAll(string filePath, IEnumerable<Student> students)
    {
        using FileStream fs = new(filePath, FileMode.Create, FileAccess.Write);
        using BinaryWriter writer = new(fs, Encoding.UTF8, leaveOpen: false);

        foreach (Student student in students)
        {
            WriteStudent(writer, student);
        }
    }

    public static List<Student> LoadAll(string filePath)
    {
        List<Student> result = [];

        using FileStream fs = new(filePath, FileMode.Open, FileAccess.Read);
        using BinaryReader reader = new(fs, Encoding.UTF8, leaveOpen: false);

        while (fs.Position < fs.Length)
        {
            result.Add(ReadStudent(reader));
        }

        return result;
    }

    public static void WriteStudent(BinaryWriter writer, Student student)
    {
        writer.Write(student.OrderNo);

        byte[] nameBytes = Encoding.UTF8.GetBytes(student.StudentName ?? string.Empty);
        writer.Write(nameBytes.Length);

        if (nameBytes.Length > 0)
        {
            writer.Write(nameBytes);
        }
    }

    public static Student ReadStudent(BinaryReader reader)
    {
        int orderNo = reader.ReadInt32();
        int byteLength = reader.ReadInt32();

        string studentName = byteLength > 0
            ? Encoding.UTF8.GetString(reader.ReadBytes(byteLength))
            : string.Empty;

        return new Student
        {
            OrderNo = orderNo,
            StudentName = studentName
        };
    }
}
