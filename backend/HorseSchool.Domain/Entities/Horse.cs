using HorseSchool.Domain.Enums;

namespace HorseSchool.Domain.Entities;

/// <summary>סוס בבית הספר.</summary>
public class Horse
{
    public int Id { get; set; }

    /// <summary>שם הסוס — נתוני דוגמה בלבד ("פריט 1" וכו').</summary>
    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public RidingLevel Level { get; set; } = RidingLevel.Beginner;

    public HorseStatus Status { get; set; } = HorseStatus.Available;

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
