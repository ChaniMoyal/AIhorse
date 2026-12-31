using HorseSchool.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace HorseSchool.Services.DTOs;

public class LessonRequest
{
    [Required(ErrorMessage = "כותרת השיעור היא שדה חובה")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "כותרת בין 2 ל-150 תווים")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "תאריך ושעה הם שדה חובה")]
    public DateTime StartsAt { get; set; }

    [Range(15, 240, ErrorMessage = "משך השיעור בין 15 ל-240 דקות")]
    public int DurationMinutes { get; set; } = 60;

    [EnumDataType(typeof(LessonType), ErrorMessage = "סוג שיעור לא תקין")]
    public LessonType Type { get; set; } = LessonType.Group;

    [Range(1, 30, ErrorMessage = "קיבולת בין 1 ל-30")]
    public int MaxCapacity { get; set; } = 5;

    [Range(1, int.MaxValue, ErrorMessage = "יש לבחור מדריך")]
    public int InstructorId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "יש לבחור סוס")]
    public int HorseId { get; set; }
}

public class LessonResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }
    public int DurationMinutes { get; set; }
    public LessonType Type { get; set; }
    public int MaxCapacity { get; set; }
    public int InstructorId { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public int HorseId { get; set; }
    public string HorseName { get; set; } = string.Empty;
    public int EnrolledCount { get; set; }
    public int AvailableSpots { get; set; }
}

public class LessonQuery
{
    public string? Search { get; set; }
    public LessonType? Type { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SortBy { get; set; } = "startsAt";
    public bool Desc { get; set; }
}
