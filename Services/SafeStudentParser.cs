namespace Praktuchna_8_Stepoviy.Services;

using Praktuchna_8_Stepoviy.Models;

/// <summary>
/// Демонстрація обробки виняткових ситуацій:
/// Варіант 10 — TryParse-обгортка та безпечний імпорт даних студентів.
/// </summary>
public static class SafeStudentParser
{
    /// <summary>
    /// Спробує створити студента з рядкових даних. Не кидає виняток —
    /// повертає (student, null) при успіху або (null, повідомлення про помилку).
    /// </summary>
    public static (Student? Student, string? Error) TryParseStudent(
        string fullName, string recordBook, string dobStr, string email, string enrollStr)
    {
        try
        {
            if (!DateTime.TryParse(dobStr, out var dob))
                return (null, $"Неможливо розпізнати дату народження: '{dobStr}'");
            if (!DateTime.TryParse(enrollStr, out var enroll))
                return (null, $"Неможливо розпізнати дату зарахування: '{enrollStr}'");

            var student = new Student(fullName, recordBook, dob, email, enroll);
            return (student, null);
        }
        catch (StudentException ex)
        {
            return (null, ex.Message);
        }
        catch (Exception ex)
        {
            return (null, $"Непередбачена помилка: {ex.Message}");
        }
    }

    /// <summary>
    /// Безпечний масовий імпорт студентів у групу.
    /// Повертає звіт про результати (успіхи та помилки).
    /// </summary>
    public static ImportResult BulkImport(StudentGroup group, IEnumerable<string[]> rows)
    {
        var result = new ImportResult();
        int rowIndex = 0;
        foreach (var row in rows)
        {
            rowIndex++;
            if (row.Length < 5)
            {
                result.Errors.Add($"Рядок {rowIndex}: недостатньо стовпців ({row.Length}/5).");
                continue;
            }

            var (student, error) = TryParseStudent(row[0], row[1], row[2], row[3], row[4]);
            if (student is null)
            {
                result.Errors.Add($"Рядок {rowIndex}: {error}");
                continue;
            }

            try
            {
                group.AddStudent(student);
                result.SuccessCount++;
            }
            catch (StudentAlreadyExistsException ex)
            {
                result.Errors.Add($"Рядок {rowIndex}: {ex.Message}");
            }
            catch (GroupCapacityExceededException ex)
            {
                result.Errors.Add($"Рядок {rowIndex}: {ex.Message}");
                result.AbortedDueToCapacity = true;
                break;
            }
        }
        return result;
    }
}

public class ImportResult
{
    public int SuccessCount { get; set; }
    public List<string> Errors { get; } = new();
    public bool AbortedDueToCapacity { get; set; }
    public int TotalAttempted => SuccessCount + Errors.Count;

    public override string ToString()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"╔══ Результат імпорту ══╗");
        sb.AppendLine($"  Успішно:  {SuccessCount}");
        sb.AppendLine($"  Помилок:  {Errors.Count}");
        if (AbortedDueToCapacity)
            sb.AppendLine("  ⚠ Імпорт перервано — група переповнена!");
        foreach (var e in Errors)
            sb.AppendLine($"  ✗ {e}");
        sb.AppendLine("╚═══════════════════════╝");
        return sb.ToString();
    }
}
