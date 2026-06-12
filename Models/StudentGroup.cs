using System.Text;
using System.Text.Json;

namespace Praktuchna_8_Stepoviy.Models;

/// <summary>Група студентів з обробкою виняткових ситуацій.</summary>
public class StudentGroup
{
    private readonly List<Student> _students = new();
    private readonly int _maxCapacity;

    public string GroupName { get; }
    public string Specialty { get; }
    public int Course { get; }

    public IReadOnlyList<Student> Students => _students.AsReadOnly();
    public int Count => _students.Count;

    public StudentGroup(string groupName, string specialty, int course, int maxCapacity = 30)
    {
        if (string.IsNullOrWhiteSpace(groupName))
            throw new StudentException("Назва групи не може бути порожньою.");
        if (course < 1 || course > 6)
            throw new StudentException($"Некоректний курс: {course}. Допустимо 1–6.");
        GroupName = groupName;
        Specialty = specialty;
        Course = course;
        _maxCapacity = maxCapacity;
    }

    /// <summary>Додає студента. Кидає StudentAlreadyExistsException та GroupCapacityExceededException.</summary>
    public void AddStudent(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);

        if (_students.Count >= _maxCapacity)
            throw new GroupCapacityExceededException(_maxCapacity);

        if (_students.Any(s => s.RecordBookNumber == student.RecordBookNumber))
            throw new StudentAlreadyExistsException(student.RecordBookNumber);

        _students.Add(student);
    }

    /// <summary>Видаляє студента. Кидає StudentNotFoundException.</summary>
    public void RemoveStudent(string recordBookNumber)
    {
        var student = _students.FirstOrDefault(s => s.RecordBookNumber == recordBookNumber)
            ?? throw new StudentNotFoundException(recordBookNumber);
        _students.Remove(student);
    }

    /// <summary>Пошук студента. Кидає StudentNotFoundException якщо не знайдено.</summary>
    public Student FindStudent(string recordBookNumber)
    {
        return _students.FirstOrDefault(s => s.RecordBookNumber == recordBookNumber)
            ?? throw new StudentNotFoundException(recordBookNumber);
    }

    /// <summary>Зберігає дані групи у JSON-файл. Кидає DataFileException.</summary>
    public void SaveToFile(string path)
    {
        try
        {
            var dto = _students.Select(s => new
            {
                s.FullName,
                s.RecordBookNumber,
                DateOfBirth = s.DateOfBirth.ToString("yyyy-MM-dd"),
                s.PersonalEmail,
                EnrollmentDate = s.EnrollmentDate.ToString("yyyy-MM-dd"),
                s.AverageGrade,
                s.Notes
            });
            var json = JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is not StudentException)
        {
            throw new DataFileException(path, ex);
        }
    }

    /// <summary>Завантажує дані групи з JSON-файлу. Кидає DataFileException.</summary>
    public void LoadFromFile(string path)
    {
        try
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Файл не знайдено: {path}");

            var json = File.ReadAllText(path, Encoding.UTF8);
            var items = JsonSerializer.Deserialize<JsonElement[]>(json)
                ?? throw new InvalidDataException("Файл порожній або пошкоджений.");

            _students.Clear();
            foreach (var item in items)
            {
                var s = new Student(
                    item.GetProperty("FullName").GetString()!,
                    item.GetProperty("RecordBookNumber").GetString()!,
                    DateTime.Parse(item.GetProperty("DateOfBirth").GetString()!),
                    item.GetProperty("PersonalEmail").GetString()!,
                    DateTime.Parse(item.GetProperty("EnrollmentDate").GetString()!)
                );
                s.UpdateAverageGrade(item.GetProperty("AverageGrade").GetDouble());
                s.Notes = item.GetProperty("Notes").GetString() ?? "";
                _students.Add(s);
            }
        }
        catch (StudentException) { throw; }
        catch (Exception ex)
        {
            throw new DataFileException(path, ex);
        }
    }

    public string GetStatistics()
    {
        if (_students.Count == 0) return "Група порожня.";
        var sb = new StringBuilder();
        sb.AppendLine($"══ Група: {GroupName} ({Specialty}, {Course} курс) ══");
        sb.AppendLine($"Студентів: {_students.Count}/{_maxCapacity}");
        sb.AppendLine($"Середній бал групи: {_students.Average(s => s.AverageGrade):F2}");
        sb.AppendLine($"Відмінники (≥90): {_students.Count(s => s.AverageGrade >= 90)}");
        sb.AppendLine($"Невстигаючі (<50): {_students.Count(s => s.AverageGrade < 50)}");
        return sb.ToString();
    }
}
