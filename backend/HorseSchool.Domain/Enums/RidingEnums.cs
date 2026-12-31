namespace HorseSchool.Domain.Enums;

/// <summary>רמת רכיבה — משותפת לתלמידים ולסוסים.</summary>
public enum RidingLevel
{
    Beginner = 1,
    Intermediate = 2,
    Advanced = 3
}

/// <summary>סטטוס זמינות של סוס.</summary>
public enum HorseStatus
{
    Available = 1,
    InUse = 2,
    Unavailable = 3
}

/// <summary>סוג השיעור.</summary>
public enum LessonType
{
    Group = 1,
    Private = 2,
    Jumping = 3,
    Dressage = 4
}

/// <summary>סטטוס רישום תלמיד לשיעור.</summary>
public enum EnrollmentStatus
{
    Registered = 1,
    Cancelled = 2,
    Completed = 3
}
