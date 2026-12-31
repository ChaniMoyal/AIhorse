using HorseSchool.Domain.Enums;

namespace HorseSchool.Domain.Entities;

/// <summary>רישום תלמיד לשיעור — טבלת הקשר רבים-לרבים.</summary>
public class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student? Student { get; set; }

    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }

    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Registered;

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
}
