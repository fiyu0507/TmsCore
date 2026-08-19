using System;

// =======================================================
// STUDENT CLASS
// =======================================================
public class Student
{
    // Required init-only property
    public required string Id { get; init; }

    // Backing field
    private string _name = string.Empty;

    // Validated property
    public required string Name
    {
        get => _name;

        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "Name cannot be empty or whitespace.",
                    nameof(value));
            }

            _name = value;
        }
    }

    // Backing field
    private int _age;

    // Age validation
    public int Age
    {
        get => _age;

        set
        {
            if (value < 16 || value > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Age must be between 16 and 100.");
            }

            _age = value;
        }
    }

    // Backing field
    private decimal _gpa;

    // GPA validation
    public decimal GPA
    {
        get => _gpa;

        set
        {
            if (value < 0.0m || value > 4.0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "GPA must be between 0.0 and 4.0.");
            }

            _gpa = value;
        }
    }
}

// =======================================================
// COURSE CLASS
// =======================================================


public class Course
{
    // Required course code
    public required string Code { get; init; }

    // Backing field
    private string _title = string.Empty;

    // Title validation
    public required string Title
    {
        get => _title;

        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "Title cannot be empty or whitespace.",
                    nameof(value));
            }

            _title = value;
        }
    }

    // Backing field
    private int _capacity;

    // Capacity validation
    public int Capacity
    {
        get => _capacity;

        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Capacity must be greater than zero.");
            }

            _capacity = value;
        }
    }

    // Number of students enrolled
    public int EnrolledCount { get; set; }

    // Check if course is full
    public bool IsFull()
    {
        return EnrolledCount >= Capacity;
    }
}

// =======================================================
// ENROLLMENT RECORD
// =======================================================
public class Enrollment
{
    public string StudentId { get; set; } = string.Empty;

    public string CourseCode { get; set; } = string.Empty;

    public DateTime ProcessedAt { get; set; }
}

// =======================================================
// ENROLLMENT SERVICE
// =======================================================

// =======================================================
// IGRADABLE INTERFACE
// =======================================================
public interface IGradable
{
    string Title { get; }

    decimal CalculateGrade();
}

// =======================================================
// QUIZ CLASS
// =======================================================
public class Quiz : IGradable
{
    public required string Title { get; init; }

    public required int CorrectAnswers { get; init; }

    public required int TotalQuestions { get; init; }

    public decimal CalculateGrade()
    {
        if (TotalQuestions <= 0)
        {
            return 0m;
        }

        return ((decimal)CorrectAnswers / TotalQuestions) * 100m;
    }
}

// =======================================================
// LAB ASSIGNMENT CLASS
// =======================================================
public class LabAssignment : IGradable
{
    public required string Title { get; init; }

    public required decimal FunctionalityScore { get; init; }

    public required decimal CodeQualityScore { get; init; }

    public decimal CalculateGrade()
    {
        // 70% Functionality
        // 30% Code Quality

        return (FunctionalityScore * 0.7m)
             + (CodeQualityScore * 0.3m);
    }
}
        