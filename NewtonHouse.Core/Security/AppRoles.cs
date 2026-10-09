using NewtonHouse.Core.Data;

namespace NewtonHouse.Core.Security;

public static class AppRoles
{
    public const string Admin = nameof(UserRoles.Admin);
    public const string Teacher = nameof(UserRoles.Teacher);
    public const string Parent = nameof(UserRoles.Parent);
    public const string Student = nameof(UserRoles.Student);

    public const string Staff = Admin + "," + Teacher;
    public const string Family = Parent + "," + Student;
    public const string All = Admin + "," + Teacher + "," + Parent + "," + Student;
}
