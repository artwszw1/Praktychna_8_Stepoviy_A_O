namespace Praktuchna_8_Stepoviy.Models;

// ═══════════════════════════════════════════════════════
// ВЛАСНІ КЛАСИ ВИНЯТКІВ
// ═══════════════════════════════════════════════════════

/// <summary>Базовий виняток для всіх помилок домену студентів.</summary>
public class StudentException : Exception
{
    public StudentException(string message) : base(message) { }
    public StudentException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>Виняток: некоректне ПІБ студента.</summary>
public class InvalidStudentNameException : StudentException
{
    public string ProvidedName { get; }
    public InvalidStudentNameException(string name)
        : base($"Некоректне ПІБ студента: '{name}'. Повинно містити не менше 3 слів та мінімум 5 символів.")
    {
        ProvidedName = name;
    }
}

/// <summary>Виняток: некоректний номер залікової книжки.</summary>
public class InvalidRecordBookException : StudentException
{
    public string ProvidedNumber { get; }
    public InvalidRecordBookException(string number)
        : base($"Некоректний номер залікової: '{number}'. Очікується рівно 8 цифр.")
    {
        ProvidedNumber = number;
    }
}

/// <summary>Виняток: оцінка поза допустимим діапазоном.</summary>
public class GradeOutOfRangeException : StudentException
{
    public double ProvidedGrade { get; }
    public double Min { get; }
    public double Max { get; }
    public GradeOutOfRangeException(double grade, double min = 0, double max = 100)
        : base($"Оцінка {grade} поза допустимим діапазоном [{min}; {max}].")
    {
        ProvidedGrade = grade;
        Min = min;
        Max = max;
    }
}

/// <summary>Виняток: студент вже існує в групі.</summary>
public class StudentAlreadyExistsException : StudentException
{
    public string RecordBookNumber { get; }
    public StudentAlreadyExistsException(string recordBook)
        : base($"Студент із залікової книжкою '{recordBook}' вже існує в групі.")
    {
        RecordBookNumber = recordBook;
    }
}

/// <summary>Виняток: студент не знайдений у групі.</summary>
public class StudentNotFoundException : StudentException
{
    public string SearchKey { get; }
    public StudentNotFoundException(string key)
        : base($"Студента '{key}' не знайдено в групі.")
    {
        SearchKey = key;
    }
}

/// <summary>Виняток: група переповнена.</summary>
public class GroupCapacityExceededException : StudentException
{
    public int Capacity { get; }
    public GroupCapacityExceededException(int capacity)
        : base($"Перевищено максимальну ємність групи ({capacity} студентів).")
    {
        Capacity = capacity;
    }
}

/// <summary>Виняток: помилка зчитування/запису файлу даних.</summary>
public class DataFileException : StudentException
{
    public string FilePath { get; }
    public DataFileException(string filePath, Exception inner)
        : base($"Помилка при роботі з файлом '{filePath}': {inner.Message}", inner)
    {
        FilePath = filePath;
    }
}

/// <summary>Виняток: некоректна дата народження.</summary>
public class InvalidDateOfBirthException : StudentException
{
    public DateTime ProvidedDate { get; }
    public InvalidDateOfBirthException(DateTime date)
        : base($"Некоректна дата народження: {date:dd.MM.yyyy}. Дата повинна бути у минулому та не раніше 1900 року.")
    {
        ProvidedDate = date;
    }
}
