namespace Praktuchna_8_Stepoviy.UI;

using Praktuchna_8_Stepoviy.Models;
using Praktuchna_8_Stepoviy.Services;

public class MenuHandler
{
    private readonly StudentGroup _group;

    public MenuHandler(StudentGroup group) => _group = group;

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("║   ПР №8 — Виняткові ситуації | Степовий А. О.       ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Додати студента (з обробкою помилок введення)    ║");
            Console.WriteLine("║  2. Видалити студента                                ║");
            Console.WriteLine("║  3. Знайти студента                                  ║");
            Console.WriteLine("║  4. Додати оцінку студенту                           ║");
            Console.WriteLine("║  5. Список усіх студентів                            ║");
            Console.WriteLine("║  6. Статистика групи                                 ║");
            Console.WriteLine("║  7. Зберегти у файл                                  ║");
            Console.WriteLine("║  8. Завантажити з файлу                              ║");
            Console.WriteLine("║  9. Демо: масовий імпорт (варіант 10)                ║");
            Console.WriteLine("║ 10. Демо: усі типи винятків                          ║");
            Console.WriteLine("║  0. Вихід                                            ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.Write("Ваш вибір: ");

            var input = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (input)
                {
                    case "1": AddStudentMenu(); break;
                    case "2": RemoveStudentMenu(); break;
                    case "3": FindStudentMenu(); break;
                    case "4": AddGradeMenu(); break;
                    case "5": ListStudents(); break;
                    case "6": Console.WriteLine(_group.GetStatistics()); break;
                    case "7": SaveMenu(); break;
                    case "8": LoadMenu(); break;
                    case "9": BulkImportDemo(); break;
                    case "10": ExceptionsDemo(); break;
                    case "0": Console.WriteLine("До побачення!"); return;
                    default: Console.WriteLine("Невідома команда."); break;
                }
            }
            catch (StudentException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ПОМИЛКА] {ex.GetType().Name}: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine($"[КРИТИЧНА ПОМИЛКА] {ex.GetType().Name}: {ex.Message}");
                Console.ResetColor();
            }

            Console.Write("\nНатисніть Enter для продовження...");
            Console.ReadLine();
        }
    }

    private void AddStudentMenu()
    {
        Console.WriteLine("─── Додати студента ───");
        Console.Write("ПІБ (3 слова): ");
        var name = Console.ReadLine() ?? "";
        Console.Write("Номер залікової (8 цифр): ");
        var rb = Console.ReadLine() ?? "";
        Console.Write("Дата народження (рррр-мм-дд): ");
        var dobStr = Console.ReadLine() ?? "";
        Console.Write("Email: ");
        var email = Console.ReadLine() ?? "";
        Console.Write("Дата зарахування (рррр-мм-дд): ");
        var enrollStr = Console.ReadLine() ?? "";

        var (student, error) = SafeStudentParser.TryParseStudent(name, rb, dobStr, email, enrollStr);
        if (student is null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✗ {error}");
            Console.ResetColor();
            return;
        }

        _group.AddStudent(student);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ Студент '{student.FullName}' успішно доданий.");
        Console.ResetColor();
    }

    private void RemoveStudentMenu()
    {
        Console.WriteLine("─── Видалити студента ───");
        Console.Write("Номер залікової: ");
        var rb = Console.ReadLine() ?? "";
        _group.RemoveStudent(rb);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ Студента з залікової #{rb} видалено.");
        Console.ResetColor();
    }

    private void FindStudentMenu()
    {
        Console.WriteLine("─── Знайти студента ───");
        Console.Write("Номер залікової: ");
        var rb = Console.ReadLine() ?? "";
        var s = _group.FindStudent(rb);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"✓ Знайдено: {s}");
        Console.WriteLine($"  Вік: {s.Age} р. | Предметів у журналі: {s.GradeJournal.Count}");
        Console.ResetColor();
    }

    private void AddGradeMenu()
    {
        Console.WriteLine("─── Додати оцінку ───");
        Console.Write("Номер залікової студента: ");
        var rb = Console.ReadLine() ?? "";
        var student = _group.FindStudent(rb);

        Console.Write("Назва предмету: ");
        var subject = Console.ReadLine() ?? "";
        Console.Write("Оцінка (0–100): ");
        if (!double.TryParse(Console.ReadLine(), out var grade))
            throw new StudentException("Введено некоректне число.");

        student.GradeJournal.AddGrade(subject, grade);
        student.UpdateAverageGrade(student.GradeJournal.RecalculateAverage());
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ Оцінка {grade} за '{subject}' додана. Новий ср.бал: {student.AverageGrade:F1}");
        Console.ResetColor();
    }

    private void ListStudents()
    {
        if (_group.Count == 0) { Console.WriteLine("Група порожня."); return; }
        Console.WriteLine($"{"№",-4} {"ПІБ",-30} {"Залікова",-10} {"Бал",-6}");
        Console.WriteLine(new string('─', 55));
        int i = 1;
        foreach (var s in _group.Students)
            Console.WriteLine($"{i++,-4} {s.FullName,-30} {s.RecordBookNumber,-10} {s.AverageGrade,-6:F1}");
    }

    private void SaveMenu()
    {
        Console.Write("Шлях до файлу (Enter = group_data.json): ");
        var path = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(path)) path = "group_data.json";
        _group.SaveToFile(path);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ Збережено у '{path}'.");
        Console.ResetColor();
    }

    private void LoadMenu()
    {
        Console.Write("Шлях до файлу: ");
        var path = Console.ReadLine()?.Trim() ?? "group_data.json";
        _group.LoadFromFile(path);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ Завантажено {_group.Count} студентів з '{path}'.");
        Console.ResetColor();
    }

    private void BulkImportDemo()
    {
        Console.WriteLine("─── Демо: масовий імпорт (варіант 10) ───");
        Console.WriteLine("Імпортуємо тестові дані (є навмисні помилки для демонстрації)...\n");

        var rows = new List<string[]>
        {
            new[]{"Іванченко Олександр Петрович", "11111111", "2003-05-15", "ivan@email.com", "2022-09-01"},
            new[]{"Петренко Марія Василівна",     "22222222", "2002-11-20", "maria@email.com","2022-09-01"},
            new[]{"Короткеімя",                   "33333333", "2004-03-07", "k@e.com",        "2023-09-01"}, // ← InvalidStudentNameException
            new[]{"Коваленко Дмитро Андрійович",  "ABC",      "2004-03-07", "d@e.com",        "2023-09-01"}, // ← InvalidRecordBookException
            new[]{"Шевченко Анна Ігорівна",        "44444444", "INVALID",    "a@e.com",        "2022-09-01"}, // ← parse error
            new[]{"Бондаренко Сергій Олегович",   "11111111", "2001-12-10", "s@e.com",        "2021-09-01"}, // ← duplicate
            new[]{"Мельник Вікторія Сергіївна",   "55555555", "2003-07-04", "m@e.com",        "2022-09-01"},
        };

        var result = SafeStudentParser.BulkImport(_group, rows);
        Console.WriteLine(result);
    }

    private void ExceptionsDemo()
    {
        Console.WriteLine("─── Демо: усі типи власних винятків ───\n");

        DemoException("InvalidStudentNameException",
            () => new Student("Мало", "12345678", new DateTime(2002, 1, 1), "e@e.com", new DateTime(2022, 9, 1)));

        DemoException("InvalidRecordBookException",
            () => new Student("Тест Тест Тест", "ABC123", new DateTime(2002, 1, 1), "e@e.com", new DateTime(2022, 9, 1)));

        DemoException("InvalidDateOfBirthException",
            () => new Student("Тест Тест Тест", "12345678", DateTime.Today.AddDays(1), "e@e.com", new DateTime(2022, 9, 1)));

        DemoException("GradeOutOfRangeException", () =>
        {
            var s = CreateTestStudent("11111111");
            s.GradeJournal.AddGrade("Математика", 150);
        });

        var group = new StudentGroup("КН-21", "ОП", 2);
        var s1 = CreateTestStudent("22222222");
        group.AddStudent(s1);
        DemoException("StudentAlreadyExistsException", () => group.AddStudent(CreateTestStudent("22222222")));

        DemoException("StudentNotFoundException", () => group.FindStudent("99999999"));

        DemoException("GroupCapacityExceededException", () =>
        {
            var tinyGroup = new StudentGroup("КН-X", "Тест", 1, maxCapacity: 1);
            tinyGroup.AddStudent(CreateTestStudent("11111111"));
            tinyGroup.AddStudent(CreateTestStudent("22222222")); // ← перевищення ємності
        });

        DemoException("DataFileException", () => group.LoadFromFile("неіснуючий_шлях.json"));
    }

    private static void DemoException(string name, Action action)
    {
        Console.Write($"  → Тест {name,-40}: ");
        try
        {
            action();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("(виняток не спрацював)");
        }
        catch (StudentException ex)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ Перехоплено: {ex.Message[..Math.Min(60, ex.Message.Length)]}...");
        }
        finally
        {
            Console.ResetColor();
        }
    }

    private static Student CreateTestStudent(string rb) =>
        new("Тест Тест Тест", rb, new DateTime(2003, 1, 1), "t@e.com", new DateTime(2022, 9, 1));
}
