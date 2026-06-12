using Praktuchna_8_Stepoviy;
using Praktuchna_8_Stepoviy.Models;
using Praktuchna_8_Stepoviy.UI;
using Praktuchna_8_Stepoviy.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding  = System.Text.Encoding.UTF8;

var group = new StudentGroup("КН-21", "Комп'ютерні науки", course: 2);

// Початкові демонстраційні дані
SeedDemo(group);

var menu = new MenuHandler(group);
menu.Run();

static void SeedDemo(StudentGroup group)
{
    var rows = new[]
    {
        new[]{"Іванченко Олександр Петрович", "12345678", "2003-05-15", "ivan@example.com",  "2022-09-01"},
        new[]{"Петренко Марія Василівна",     "23456789", "2002-11-20", "maria@example.com", "2022-09-01"},
        new[]{"Коваленко Дмитро Андрійович",  "34567890", "2004-03-07", "dmytro@example.com","2023-09-01"},
    };
    var result = SafeStudentParser.BulkImport(group, rows);

    // Додаємо оцінки першому студенту
    try
    {
        var ivan = group.FindStudent("12345678");
        ivan.GradeJournal.AddGrade("Математика",    96);
        ivan.GradeJournal.AddGrade("Програмування", 93);
        ivan.UpdateAverageGrade(ivan.GradeJournal.RecalculateAverage());
    }
    catch (StudentException) { /* ігноруємо при ініціалізації */ }
}
