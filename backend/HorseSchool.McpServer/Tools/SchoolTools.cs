using HorseSchool.Data;
using HorseSchool.Domain.Enums;
using HorseSchool.Services.DTOs;
using HorseSchool.Services.Services;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

namespace HorseSchool.McpServer.Tools;

/// <summary>כלי MCP לגישה לנתוני בית הספר לרכיבה.</summary>
[McpServerToolType]
public class SchoolTools
{
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = false };

    [McpServerTool, Description("מחפש תלמידים לפי שם או טלפון")]
    public static async Task<string> SearchStudents(
        HorseSchoolDbContext db,
        [Description("מחרוזת חיפוש (שם או טלפון)")] string query,
        [Description("מספר תוצאות מקסימלי")] int limit = 10)
    {
        var service = new StudentService(db);
        var result = await service.GetAllAsync(new StudentQuery { Search = query, Page = 1, PageSize = limit });
        return JsonSerializer.Serialize(result, JsonOpts);
    }

    [McpServerTool, Description("בודק זמינות מקומות בשיעור לפי מזהה")]
    public static async Task<string> GetLessonAvailability(
        HorseSchoolDbContext db,
        [Description("מזהה השיעור")] int lessonId)
    {
        var service = new LessonService(db);
        var lesson = await service.GetByIdAsync(lessonId);
        return JsonSerializer.Serialize(new
        {
            lesson.Id, lesson.Title, lesson.MaxCapacity, lesson.EnrolledCount, lesson.AvailableSpots
        }, JsonOpts);
    }

    [McpServerTool, Description("מחזיר סטטיסטיקות רישום כלליות")]
    public static async Task<string> GetEnrollmentStats(HorseSchoolDbContext db)
    {
        var service = new EnrollmentService(db);
        var stats = await service.GetStatsAsync();
        return JsonSerializer.Serialize(stats, JsonOpts);
    }

    [McpServerTool, Description("מחזיר רשימת השיעורים הקרובים עם תפוסה")]
    public static async Task<string> GetUpcomingLessons(
        HorseSchoolDbContext db,
        [Description("מספר שיעורים מקסימלי")] int limit = 10)
    {
        var service = new LessonService(db);
        var result = await service.GetAllAsync(new LessonQuery { Page = 1, PageSize = limit, SortBy = "startsAt" });
        return JsonSerializer.Serialize(result, JsonOpts);
    }
}
