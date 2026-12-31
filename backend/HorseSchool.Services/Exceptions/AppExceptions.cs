namespace HorseSchool.Services.Exceptions;

/// <summary>שגיאת "לא נמצא" — ממופה ל-404.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

/// <summary>הפרת כלל עסקי — ממופה ל-409 Conflict.</summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

/// <summary>שגיאת ולידציה — ממופה ל-400.</summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}
