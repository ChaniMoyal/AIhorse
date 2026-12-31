using HorseSchool.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace HorseSchool.Api.Middleware;

/// <summary>ממיר חריגות עסקיות ל-ProblemDetails עם קודי HTTP נכונים.</summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    public ExceptionMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (NotFoundException ex) { await Write(ctx, 404, "לא נמצא", ex.Message); }
        catch (BusinessRuleException ex) { await Write(ctx, 409, "הפרת כלל עסקי", ex.Message); }
        catch (ValidationException ex) { await Write(ctx, 400, "שגיאת ולידציה", ex.Message); }
    }

    private static async Task Write(HttpContext ctx, int status, string title, string detail)
    {
        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/problem+json";
        await ctx.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status, Title = title, Detail = detail, Instance = ctx.Request.Path
        });
    }
}
