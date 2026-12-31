namespace HorseSchool.Domain.Entities;

/// <summary>מדריך/ה.</summary>
public class Instructor
{
    public int Id { get; set; }

    /// <summary>שם מלא — נתוני דוגמה בלבד ("שם מלא 2" וכו').</summary>
    public string FullName { get; set; } = string.Empty;

    public string Specialty { get; set; } = string.Empty;

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
