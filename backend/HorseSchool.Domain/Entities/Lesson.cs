using HorseSchool.Domain.Enums;

namespace HorseSchool.Domain.Entities;

/// <summary>שיעור רכיבה.</summary>
public class Lesson
{
    public int Id { get; set; }

    /// <summary>כותרת השיעור — נתוני דוגמה בלבד ("כותרת" וכו').</summary>
    public string Title { get; set; } = string.Empty;

    public DateTime StartsAt { get; set; }

    /// <summary>משך השיעור בדקות.</summary>
    public int DurationMinutes { get; set; }

    public LessonType Type { get; set; } = LessonType.Group;

    /// <summary>מספר משתתפים מקסימלי.</summary>
    public int MaxCapacity { get; set; }

    public int InstructorId { get; set; }
    public Instructor? Instructor { get; set; }

    public int HorseId { get; set; }
    public Horse? Horse { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
