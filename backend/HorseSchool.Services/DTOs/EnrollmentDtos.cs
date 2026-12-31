using HorseSchool.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace HorseSchool.Services.DTOs;

public class EnrollmentRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "יש לבחור תלמיד")]
    public int StudentId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "יש לבחור שיעור")]
    public int LessonId { get; set; }
}

public class EnrollmentResponse
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int LessonId { get; set; }
    public string LessonTitle { get; set; } = string.Empty;
    public DateTime LessonStartsAt { get; set; }
    public EnrollmentStatus Status { get; set; }
    public DateTime EnrolledAt { get; set; }
}

public class EnrollmentStatsResponse
{
    public int TotalStudents { get; set; }
    public int TotalHorses { get; set; }
    public int TotalLessons { get; set; }
    public int TotalEnrollments { get; set; }
    public int ActiveEnrollments { get; set; }
    public int FullLessons { get; set; }
    public double AverageFillRate { get; set; }
}
