using HorseSchool.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace HorseSchool.Services.DTOs;

public class HorseRequest
{
    [Required(ErrorMessage = "שם הסוס הוא שדה חובה")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "שם הסוס עד 100 תווים")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 40, ErrorMessage = "גיל הסוס חייב להיות בין 1 ל-40")]
    public int Age { get; set; }

    [EnumDataType(typeof(RidingLevel), ErrorMessage = "רמה לא תקינה")]
    public RidingLevel Level { get; set; } = RidingLevel.Beginner;

    [EnumDataType(typeof(HorseStatus), ErrorMessage = "סטטוס לא תקין")]
    public HorseStatus Status { get; set; } = HorseStatus.Available;
}

public class HorseResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public RidingLevel Level { get; set; }
    public HorseStatus Status { get; set; }
    public int LessonCount { get; set; }
}

public class HorseQuery
{
    public string? Search { get; set; }
    public HorseStatus? Status { get; set; }
    public RidingLevel? Level { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SortBy { get; set; } = "name";
    public bool Desc { get; set; }
}
