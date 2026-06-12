namespace Praktuchna_8_Stepoviy.Models;

/// <summary>Журнал оцінок студента по предметах.</summary>
public class GradeJournal
{
    private readonly Dictionary<string, double> _grades = new();

    /// <summary>Додає або оновлює оцінку. Кидає GradeOutOfRangeException при некоректному значенні.</summary>
    public void AddGrade(string subject, double grade)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new StudentException("Назва предмету не може бути порожньою.");
        if (grade < 0 || grade > 100)
            throw new GradeOutOfRangeException(grade);
        _grades[subject.Trim()] = grade;
    }

    public bool RemoveGrade(string subject) => _grades.Remove(subject.Trim());

    public double? GetGrade(string subject) =>
        _grades.TryGetValue(subject.Trim(), out var g) ? g : null;

    public double RecalculateAverage() =>
        _grades.Count == 0 ? 0.0 : _grades.Values.Average();

    public IReadOnlyDictionary<string, double> GetAll() => _grades;

    public int Count => _grades.Count;
}
