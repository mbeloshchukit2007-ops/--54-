using System.Text;
using BinaryStudentStorage.Models;
using BinaryStudentStorage.Storage;

namespace BinaryStudentStorage;

internal static class Program
{
    private const string DataFileName = "students.bin";

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<Student> sourceList =
        [
            new Student { OrderNo = 101, StudentName = "Овдійчук Марія" },
            new Student { OrderNo = 102, StudentName = "Мороченець Ярослав" },
            new Student { OrderNo = 103, StudentName = "Бондарчук Віталій" },
            new Student { OrderNo = 104, StudentName = "Стернійчук Олександра" },
            new Student { OrderNo = 105, StudentName = "Шевчук Юрій" }
        ];

        Console.WriteLine("── Вихідний список студентів ──");
        foreach (Student item in sourceList)
        {
            string display = string.IsNullOrEmpty(item.StudentName) ? "(порожнє ім'я)" : item.StudentName;
            Console.WriteLine($"  #{item.OrderNo} | {display}");
        }

        // Запис у бінарний файл students.bin
        StudentBinarySerializer.SaveAll(DataFileName, sourceList);

        long fileSize = new FileInfo(DataFileName).Length;
        Console.WriteLine($"\nФайл '{DataFileName}' збережено. Розмір: {fileSize} байтів.");

        // Відновлення списку з бінарного файла
        List<Student> loadedList = StudentBinarySerializer.LoadAll(DataFileName);

        Console.WriteLine("\n── Відновлений список студентів ──");
        foreach (Student item in loadedList)
        {
            string display = string.IsNullOrEmpty(item.StudentName) ? "(порожнє ім'я)" : item.StudentName;
            Console.WriteLine($"  #{item.OrderNo} | {display}");
        }

        // Порівняння вихідного і відновленого списків
        bool matches = sourceList.Count == loadedList.Count &&
                       sourceList.Zip(loadedList, (a, b) =>
                           a.OrderNo == b.OrderNo && a.StudentName == b.StudentName)
                           .All(equal => equal);

        Console.WriteLine(matches
            ? "\nПеревірка: списки повністю збігаються."
            : "\nПеревірка: виявлено розбіжність даних!");
    }
}
