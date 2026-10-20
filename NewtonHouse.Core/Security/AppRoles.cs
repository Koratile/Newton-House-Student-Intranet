using NewtonHouse.Core.Data;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Security;

public static class AppRoles
{
    public const string Admin = UserRoles.Admin;
    public const string Teacher = UserRoles.Teacher;
    public const string HeadOfDepartment = UserRoles.HeadOfDepartment;
    public const string Parent = UserRoles.Parent;
    public const string Student = UserRoles.Student;

    public const string Staff = Admin + "," + Teacher + "," + HeadOfDepartment;
    public const string Family = Parent + "," + Student;
    public const string All = Admin + "," + Teacher + "," + HeadOfDepartment + "," + Parent + "," + Student;
}