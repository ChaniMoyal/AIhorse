using HorseSchool.Domain.Enums;

namespace HorseSchool.Domain.Entities;

/// <summary>תלמיד/ת בבית הספר לרכיבה.</summary>
public class Student
{
    public int Id { get; set; }

    /// <summary>שם מלא — נתוני דוגמה בלבד ("שם מלא 1" וכו').</summary>
    public string FullName { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }

    public string Phone { get; set; } = string.Empty;

    public RidingLevel Level { get; set; } = RidingLevel.Beginner;

    public string? Notes { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
