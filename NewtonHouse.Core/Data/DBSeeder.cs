#nullable disable
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Data;

public static class DBSeeder
{
    // ============================================================
    // USERS
    // ============================================================
    public static async Task SeedUsersAsync(DBContext context, Func<string, string> hashPassword)
    {
        if (await context.Users.AnyAsync()) return;

        var users = new List<(string Username, string Password, string Firstname, string Lastname, string Email, UserRoles Role)>
        {
            // Admin
            ("admin",         "Admin@123",   "Sipho",  "Ndlovu",   "sipho.ndlovu@NewtonHouse.Core.co.za",   UserRoles.Admin),

            // Teachers
            ("jsmith",        "Teacher@123", "Jane",   "Smith",    "jane.smith@NewtonHouse.Core.co.za",     UserRoles.Teacher),
            ("pjones",        "Teacher@123", "Peter",  "Jones",    "peter.jones@NewtonHouse.Core.co.za",    UserRoles.Teacher),
            ("mnaidoo",       "Teacher@123", "Priya",  "Naidoo",   "priya.naidoo@NewtonHouse.Core.co.za",   UserRoles.Teacher),
            ("dwilliams",     "Teacher@123", "David",  "Williams", "david.williams@NewtonHouse.Core.co.za", UserRoles.Teacher),
            ("lbotha",        "Teacher@123", "Lara",   "Botha",    "lara.botha@NewtonHouse.Core.co.za",     UserRoles.Teacher),

            // Students
            ("john.johnson",  "Student@123", "John",   "Johnson",  "john.johnson@NewtonHouse.Core.co.za",   UserRoles.Student),
            ("sarah.johnson", "Student@123", "Sarah",  "Johnson",  "sarah.johnson@NewtonHouse.Core.co.za",  UserRoles.Student),
            ("liam.pillay",   "Student@123", "Liam",   "Pillay",   "liam.pillay@NewtonHouse.Core.co.za",    UserRoles.Student),
            ("zoe.dlamini",   "Student@123", "Zoe",    "Dlamini",  "zoe.dlamini@NewtonHouse.Core.co.za",    UserRoles.Student),

            // Parents
            ("rsingh",        "Parent@123",  "Rajesh", "Singh",    "rajesh.singh@gmail.com",           UserRoles.Parent),
            ("mdlamini",      "Parent@123",  "Mandla", "Dlamini",  "mandla.dlamini@gmail.com",         UserRoles.Parent),
            ("sjohnson",      "Parent@123",  "Susan",  "Johnson",  "susan.johnson@gmail.com",          UserRoles.Parent)
        };

        foreach (var (Username, Password, Firstname, Lastname, Email, Role) in users)
        {
            context.Users.Add(new User
            {
                Username = Username,
                PasswordHash = hashPassword(Password),
                Firstname = Firstname,
                Lastname = Lastname,
                Email = Email,
                DateCreated = DateTime.UtcNow,
                IsActive = true,
                UserRole = Role  
            });
        }

        await context.SaveChangesAsync();
    }

    // ============================================================
    // STAFF (teachers + admin)
    // ============================================================
    public static async Task SeedStaffAsync(DBContext context)
    {
        if (await context.Staff.AnyAsync()) return;

        // username → JobRole
        var staffData = new List<(string Username, StaffMembers JobRole, string ContactNumber)>
        {
            ("admin",     StaffMembers.Administrator,            "011 555 0001"),
            ("jsmith",    StaffMembers.Teacher,          "082 555 1001"),
            ("pjones",    StaffMembers.Teacher,          "082 555 1002"),
            ("mnaidoo",   StaffMembers.HeadOfDepartment, "082 555 1003"),
            ("dwilliams", StaffMembers.Teacher,          "082 555 1004"),
            ("lbotha",    StaffMembers.Teacher,          "082 555 1005")
        };

        foreach (var (Username, JobRole, ContactNumber) in staffData)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == Username);
            if (user == null) continue;

            context.Staff.Add(new Staff
            {
                UserID = user.UserID,
                JobRole = JobRole,        // if stored as string: s.JobRole.ToString()
                ContactNumber = ContactNumber,
                CreatedAt = DateTime.UtcNow
            });
        }

        await context.SaveChangesAsync();
    }

    // ============================================================
    // PARENTS
    // ============================================================
    public static async Task SeedParentsAsync(DBContext context)
    {
        if (await context.Parents.AnyAsync()) return;

        var parentData = new List<(string Username, Relationships Relationship, string ContactNumber, string Address)>
        {
            ("rsingh",   Relationships.Father, "083 555 2001", "12 Oak Street, Johannesburg"),
            ("mdlamini", Relationships.Father, "083 555 2002", "45 Acacia Road, Soweto"),
            ("sjohnson", Relationships.Mother, "083 555 2003", "8 Maple Avenue, Pretoria")
        };

        foreach (var (Username, Relationship, ContactNumber, Address) in parentData)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == Username);
            if (user == null) continue;

            context.Parents.Add(new Parent
            {
                UserID = user.UserID,
                Relationship = Relationship,   // or .ToString() if stored as string
                ContactNumber = ContactNumber,
                Address = Address,
                CreatedAt = DateTime.UtcNow
            });
        }

        await context.SaveChangesAsync();
    }

    // ============================================================
    // GRADES (need Staff to exist first for ClassTeacherStaffID)
    // ============================================================
    public static async Task SeedGradesAsync(DBContext context)
    {
        if (await context.Grades.AnyAsync()) return;

        var grades = new List<(Grades Level, ClassSymbols Symbol, string ClassTeacherUsername)>
        {
            (Grades.Grade8,  ClassSymbols.A, "jsmith"),
            (Grades.Grade9,  ClassSymbols.A, "pjones"),
            (Grades.Grade10, ClassSymbols.A, "mnaidoo"),
            (Grades.Grade10, ClassSymbols.B, "dwilliams")
        };

        foreach (var (Level, Symbol, ClassTeacherUsername) in grades)
        {
            var teacher = await context.Staff
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.User.Username == ClassTeacherUsername);

            context.Grades.Add(new Grade
            {
                GradeLevel = Level,
                ClassSymbol = Symbol,
                ClassTeacherStaffID = teacher?.StaffID
            });
        }

        await context.SaveChangesAsync();
    }

    // ============================================================
    // STUDENTS
    // ============================================================
    public static async Task SeedStudentsAsync(DBContext context)
    {
        if (await context.Students.AnyAsync()) return;

        // username → (DOB, EnrolmentDate, gradeLevel, classSymbol)
        var studentData = new List<(string Username, string DOB, DateOnly EnrolmentDate, Grades Level, ClassSymbols Symbol)>
        {
            ("john.johnson",  "2005-05-15", new DateOnly(2023, 9, 1), Grades.Grade10, ClassSymbols.A),
            ("sarah.johnson", "2007-08-22", new DateOnly(2023, 9, 1), Grades.Grade8,  ClassSymbols.A),
            ("liam.pillay",   "2006-03-10", new DateOnly(2023, 9, 1), Grades.Grade9,  ClassSymbols.A),
            ("zoe.dlamini",   "2005-11-30", new DateOnly(2023, 9, 1), Grades.Grade10, ClassSymbols.A)
        };

        foreach (var (Username, DOB, EnrolmentDate, Level, Symbol) in studentData)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == Username);
            if (user == null) continue;

            var grade = await context.Grades
                .FirstOrDefaultAsync(g => g.GradeLevel == Level && g.ClassSymbol == Symbol);

            if (grade == null) continue;

            context.Students.Add(new Student
            {
                UserID = user.UserID,
                DOB = DateOnly.Parse(DOB),
                EnrolmentDate = EnrolmentDate,
                GradeID = grade.GradeID,
                CreatedAt = DateTime.UtcNow
            });
        }

        await context.SaveChangesAsync();
    }

    // ============================================================
    // LINK PARENTS → STUDENTS (via Parent.Students many-to-many)
    // ============================================================
    public static async Task SeedParentStudentLinksAsync(DBContext context)
    {
        // Susan Johnson → Sarah Johnson and John Johnson
        var susan = await context.Parents
            .Include(p => p.User)
            .Include(p => p.Students)
            .FirstOrDefaultAsync(p => p.User.Username == "sjohnson");

        if (susan != null && susan.Students.Count == 0)
        {
            var children = await context.Students
                .Include(s => s.User)
                .Where(s => s.User.Username == "sarah.johnson" || s.User.Username == "john.johnson")
                .ToListAsync();

            foreach (var child in children)
                susan.Students.Add(child);

            await context.SaveChangesAsync();
        }

        // Mandla Dlamini → Zoe Dlamini
        var mandla = await context.Parents
            .Include(p => p.User)
            .Include(p => p.Students)
            .FirstOrDefaultAsync(p => p.User.Username == "mdlamini");

        if (mandla != null && mandla.Students.Count == 0)
        {
            var zoe = await context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.User.Username == "zoe.dlamini");

            if (zoe != null)
            {
                mandla.Students.Add(zoe);
                await context.SaveChangesAsync();
            }
        }

        // Rajesh Singh → Liam Pillay (example)
        var rajesh = await context.Parents
            .Include(p => p.User)
            .Include(p => p.Students)
            .FirstOrDefaultAsync(p => p.User.Username == "rsingh");

        if (rajesh != null && rajesh.Students.Count == 0)
        {
            var liam = await context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.User.Username == "liam.pillay");

            if (liam != null)
            {
                rajesh.Students.Add(liam);
                await context.SaveChangesAsync();
            }
        }
    }

    // ============================================================
    // MASTER SEED (call this from Program.cs)
    // ============================================================
    public static async Task SeedAllAsync(DBContext context, Func<string, string> hashPassword)
    {
        await SeedUsersAsync(context, hashPassword);
        await SeedStaffAsync(context);
        await SeedParentsAsync(context);
        await SeedGradesAsync(context);
        await SeedStudentsAsync(context);
        await SeedParentStudentLinksAsync(context);
    }
}