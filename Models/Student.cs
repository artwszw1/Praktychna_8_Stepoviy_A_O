using System.Text.RegularExpressions;

namespace Praktuchna_8_Stepoviy.Models;

/// <summary>Студент з повною валідацією через власні винятки.</summary>
public class Student
{
    private string _fullName = null!;
    private string _recordBookNumber = null!;
    private DateTime _dateOfBirth;
    private double _averageGrade;

    public string FullName
    {
        get => _fullName;
        set
        {
            var trimmed = value?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.Length < 5)
                throw new InvalidStudentNameException(value ?? "");
            var words = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length < 3)
                throw new InvalidStudentNameException(trimmed);
            _fullName = trimmed;
        }
    }

    public string RecordBookNumber
    {
        get => _recordBookNumber;
        init
        {
            if (!Regex.IsMatch(value ?? "", @"^\d{8}$"))
                throw new InvalidRecordBookException(value ?? "");
            _recordBookNumber = value!;
        }
    }

    public DateTime DateOfBirth
    {
        get => _dateOfBirth;
        init
        {
            if (value >= DateTime.Today || value.Year < 1900)
                throw new InvalidDateOfBirthException(value);
            _dateOfBirth = value;
        }
    }

    public string PersonalEmail { get; init; }
    public DateTime EnrollmentDate { get; init; }
    public string Notes { get; set; } = string.Empty;
    public double AverageGrade
    {
        get => _averageGrade;
        private set
        {
            if (value < 0 || value > 100)
                throw new GradeOutOfRangeException(value);
            _averageGrade = value;
        }
    }

    public GradeJournal GradeJournal { get; } = new();
    public int Age => CalculateAge();

    public Student(string fullName, string recordBookNumber, DateTime dateOfBirth,
                   string personalEmail, DateTime enrollmentDate)
    {
        FullName = fullName;
        RecordBookNumber = recordBookNumber;
        DateOfBirth = dateOfBirth;
        PersonalEmail = personalEmail;
        EnrollmentDate = enrollmentDate;
    }

    public void UpdateAverageGrade(double grade) => AverageGrade = grade;

    private int CalculateAge()
    {
        var today = DateTime.Today;
        int age = today.Year - DateOfBirth.Year;
        if (DateOfBirth.Date > today.AddYears(-age)) age--;
        return age;
    }

    public override string ToString() =>
        $"{FullName} | #{RecordBookNumber} | Ср.бал: {AverageGrade:F1}";
}
