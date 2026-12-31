using HorseSchool.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace HorseSchool.Services.DTOs;

/// <summary>בקשה ליצירה/עדכון תלמיד.</summary>
public class StudentRequest
{
    [Required(ErrorMessage = "שם מלא הוא שדה חובה")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "שם מלא חייב להיות בין 2 ל-100 תווים")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "תאריך לידה הוא שדה חובה")]
    public DateOnly BirthDate { get; set; }

    [Required(ErrorMessage = "טלפון הוא שדה חובה")]
    [RegularExpression(@"^0\d{1,2}-?\d{3}-?\d{4}$", ErrorMessage = "פורמט טלפון לא תקין (לדוגמה: 050-1234567)")]
    public string Phone { get; set; } = string.Empty;

    [EnumDataType(typeof(RidingLevel), ErrorMessage = "רמה לא תקינה")]
    public RidingLevel Level { get; set; } = RidingLevel.Beginner;

    [StringLength(500, ErrorMessage = "הערות עד 500 תווים")]
    public string? Notes { get; set; }
}

public class StudentResponse
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Phone { get; set; } = string.Empty;
    public RidingLevel Level { get; set; }
    public string? Notes { get; set; }
    public int EnrollmentCount { get; set; }
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class StudentQuery
{
    public string? Search { get; set; }
    public RidingLevel? Level { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SortBy { get; set; } = "fullName";
    public bool Desc { get; set; }
}
