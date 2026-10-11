#nullable disable
using AutoMapper;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Assessment;
using NewtonHouse.Core.Dtos.Attendance;
using NewtonHouse.Core.Dtos.Form;
using NewtonHouse.Core.Dtos.Grade;
using NewtonHouse.Core.Dtos.Homework;
using NewtonHouse.Core.Dtos.Location;
using NewtonHouse.Core.Dtos.Media;
using NewtonHouse.Core.Dtos.Notice;
using NewtonHouse.Core.Dtos.Parent;
using NewtonHouse.Core.Dtos.SignedForm;
using NewtonHouse.Core.Dtos.Staff;
using NewtonHouse.Core.Dtos.Student;
using NewtonHouse.Core.Dtos.Subject;
using NewtonHouse.Core.Dtos.TeacherComment;
using NewtonHouse.Core.Dtos.Timetable;
using NewtonHouse.Core.Dtos.User;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ============================================================
        // USER
        // ============================================================
        CreateMap<User, UserDto>();
        CreateMap<CreateUserDto, User>()
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.DateCreated, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Parent, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());
        CreateMap<UpdateUserDto, User>()
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.DateCreated, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Parent, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        // ============================================================
        // STUDENT
        // ============================================================
        CreateMap<Student, StudentDto>()
            // Fullname comes from User
            .ForMember(d => d.Fullname,
                o => o.MapFrom(s => s.User.Firstname + " " + s.User.Lastname))
            // Grade info via Grade navigation
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(s => s.Grade != null ? (Grades?)s.Grade.GradeLevel : null))
            .ForMember(d => d.ClassSymbol,
                o => o.MapFrom(s => s.Grade != null ? (ClassSymbols?)s.Grade.ClassSymbol : null))
            // Class teacher name comes from Grade -> Staff -> User
            .ForMember(d => d.ClassTeacher,
                o => o.MapFrom(s => s.Grade != null && s.Grade.ClassTeacherStaff != null
                    ? s.Grade.ClassTeacherStaff.User.Firstname + " " + s.Grade.ClassTeacherStaff.User.Lastname
                    : null))
            // AttendanceRate comes from the view — leave null here,
            // the service layer will set it after querying vw_StudentAttendanceRate
            .ForMember(d => d.AttendanceRate, o => o.Ignore());

        CreateMap<CreateStudentDto, Student>()
            .ForMember(d => d.UserID, o => o.Ignore())  // set in service after User is created
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateStudentDto, Student>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        // ============================================================
        // STAFF
        // ============================================================
        CreateMap<Staff, StaffDto>()
            .ForMember(d => d.Fullname,
                o => o.MapFrom(s => s.User.Firstname + " " + s.User.Lastname))
            .ForMember(d => d.Email,
                o => o.MapFrom(s => s.User.Email));

        CreateMap<CreateStaffDto, Staff>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateStaffDto, Staff>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        // ============================================================
        // PARENT
        // ============================================================
        CreateMap<Parent, ParentDto>()
            .ForMember(d => d.Fullname,
                o => o.MapFrom(p => p.User.Firstname + " " + p.User.Lastname))
            .ForMember(d => d.Email,
                o => o.MapFrom(p => p.User.Email))
            .ForMember(d => d.ChildCount,
                o => o.MapFrom(p => p.Students != null ? p.Students.Count : 0));

        CreateMap<CreateParentDto, Parent>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Students, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateParentDto, Parent>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Students, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        // ============================================================
        // GRADE
        // ============================================================
        CreateMap<Grade, GradeDto>()
            .ForMember(d => d.ClassTeacherName,
                o => o.MapFrom(g => g.ClassTeacherStaff != null
                    ? g.ClassTeacherStaff.User.Firstname + " " + g.ClassTeacherStaff.User.Lastname
                    : null))
            .ForMember(d => d.StudentCount,
                o => o.MapFrom(g => g.Students != null ? g.Students.Count : 0));

        CreateMap<CreateGradeDto, Grade>()
            .ForMember(d => d.ClassTeacherStaff, o => o.Ignore())
            .ForMember(d => d.Students, o => o.Ignore())
            .ForMember(d => d.ClassTeacherStaffID, o => o.MapFrom(s => s.ClassTeacherStaffID));

        CreateMap<UpdateGradeDto, Grade>()
            .ForMember(d => d.ClassTeacherStaff, o => o.Ignore())
            .ForMember(d => d.Students, o => o.Ignore())
            .ForMember(d => d.ClassTeacherStaffID, o => o.MapFrom(s => s.ClassTeacherStaffID));

        // ============================================================
        // SUBJECT
        // ============================================================
        CreateMap<Subject, SubjectDto>();
        CreateMap<CreateSubjectDto, Subject>();
        CreateMap<UpdateSubjectDto, Subject>();

        // ============================================================
        // ASSESSMENT
        // ============================================================
        CreateMap<Assessment, AssessmentDto>()
            .ForMember(d => d.Subject,
                o => o.MapFrom(a => a.Subject != null ? a.Subject.SubjectType : default))
            .ForMember(d => d.GradeName,
                o => o.MapFrom(a => a.Grade != null
                    ? $"{a.Grade.GradeLevel}{a.Grade.ClassSymbol}"
                    : null))
            .ForMember(d => d.CreatedByName,
                o => o.MapFrom(a => a.CreatedByStaff != null
                    ? a.CreatedByStaff.User.Firstname + " " + a.CreatedByStaff.User.Lastname
                    : null))
            .ForMember(d => d.Results, o => o.MapFrom(a => a.AssessmentResults));

        CreateMap<AssessmentResult, AssessmentResultDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(r => r.Student.User.Firstname + " " + r.Student.User.Lastname))
            .ForMember(d => d.TotalMarks,
                o => o.MapFrom(r => r.Assessment.TotalMarks));

        CreateMap<CreateAssessmentDto, Assessment>()
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.CreatedByStaff, o => o.Ignore())
            .ForMember(d => d.AssessmentResults, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateAssessmentDto, Assessment>()
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.CreatedByStaff, o => o.Ignore())
            .ForMember(d => d.AssessmentResults, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        // ============================================================
        // ATTENDANCE
        // ============================================================
        CreateMap<AttendanceRecord, AttendanceRecordDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(a => a.Student.User.Firstname + " " + a.Student.User.Lastname))
            .ForMember(d => d.RecordedByStaffName,
                o => o.MapFrom(a => a.RecordedByStaff != null
                    ? a.RecordedByStaff.User.Firstname + " " + a.RecordedByStaff.User.Lastname
                    : null));

        CreateMap<CreateAttendanceDto, AttendanceRecord>()
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.RecordedByStaff, o => o.Ignore());

        CreateMap<UpdateAttendanceDto, AttendanceRecord>()
            .ForMember(d => d.StudentID, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.AttendanceDate, o => o.Ignore())
            .ForMember(d => d.RecordedByStaffID, o => o.Ignore())
            .ForMember(d => d.RecordedByStaff, o => o.Ignore());

        // ============================================================
        // FORM
        // ============================================================
        CreateMap<Form, FormDto>()
            .ForMember(d => d.SignedCount,
                o => o.MapFrom(f => f.SignedForms != null ? f.SignedForms.Count : 0));

        CreateMap<CreateFormDto, Form>();
        CreateMap<UpdateFormDto, Form>();

        // ============================================================
        // SIGNED FORM
        // ============================================================
        CreateMap<SignedForm, SignedFormDto>()
            .ForMember(d => d.FormName,
                o => o.MapFrom(sf => sf.Form.DigitalForm))
            .ForMember(d => d.StudentName,
                o => o.MapFrom(sf => sf.Student.User.Firstname + " " + sf.Student.User.Lastname))
            .ForMember(d => d.ParentName,
                o => o.MapFrom(sf => sf.Parent.User.Firstname + " " + sf.Parent.User.Lastname));

        CreateMap<CreateSignedFormDto, SignedForm>()
            .ForMember(d => d.Form, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Parent, o => o.Ignore())
            .ForMember(d => d.SignedDate, o => o.MapFrom(_ => DateTime.UtcNow));

        // ============================================================
        // HOMEWORK
        // ============================================================
        CreateMap<Homework, HomeworkDto>()
            .ForMember(d => d.SubjectName,
                o => o.MapFrom(h => h.Subject != null ? h.Subject.Description : null))
            .ForMember(d => d.GradeName,
                o => o.MapFrom(h => h.Grade != null
                    ? $"{h.Grade.GradeLevel}{h.Grade.ClassSymbol}"
                    : null));

        CreateMap<CreateHomeworkDto, Homework>()
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.AssignedByStaff, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateHomeworkDto, Homework>()
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.AssignedByStaff, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        // ============================================================
        // LOCATION
        // ============================================================
        CreateMap<Location, LocationDto>();
        CreateMap<CreateLocationDto, Location>();

        // ============================================================
        // MEDIA
        // ============================================================
        CreateMap<Media, MediaDto>()
            .ForMember(d => d.GradeName,
                o => o.MapFrom(m => m.Grade != null
                    ? $"{m.Grade.GradeLevel}{m.Grade.ClassSymbol}"
                    : null));

        CreateMap<CreateMediaDto, Media>()
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.UploadedByStaff, o => o.Ignore())
            .ForMember(d => d.UploadedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        // ============================================================
        // NOTICE
        // ============================================================
        CreateMap<Notice, NoticeDto>()
            .ForMember(d => d.StaffName,
                o => o.MapFrom(n => n.Staff != null
                    ? n.Staff.User.Firstname + " " + n.Staff.User.Lastname
                    : null));

        CreateMap<CreateNoticeDto, Notice>()
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.DatePosted, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.UpdatedAt, o => o.Ignore());

        CreateMap<UpdateNoticeDto, Notice>()
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.DatePosted, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        // ============================================================
        // TEACHER COMMENT
        // ============================================================
        CreateMap<TeacherComment, TeacherCommentDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(tc => tc.Student.User.Firstname + " " + tc.Student.User.Lastname))
            .ForMember(d => d.StaffName,
                o => o.MapFrom(tc => tc.Staff.User.Firstname + " " + tc.Staff.User.Lastname));

        CreateMap<CreateTeacherCommentDto, TeacherComment>()
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateTeacherCommentDto, TeacherComment>()
            .ForMember(d => d.StudentID, o => o.Ignore())
            .ForMember(d => d.StaffID, o => o.Ignore())
            .ForMember(d => d.CommentDate, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        // ============================================================
        // TIMETABLE
        // ============================================================
        CreateMap<Timetable, TimetableDto>()
            .ForMember(d => d.GradeName,
                o => o.MapFrom(t => t.Grade != null
                    ? $"{t.Grade.GradeLevel}{t.Grade.ClassSymbol}"
                    : null))
            .ForMember(d => d.SubjectName,
                o => o.MapFrom(t => t.Subject != null ? t.Subject.Description : null))
            .ForMember(d => d.StaffName,
                o => o.MapFrom(t => t.Staff != null
                    ? t.Staff.User.Firstname + " " + t.Staff.User.Lastname
                    : null))
            .ForMember(d => d.LocationName,
                o => o.MapFrom(t => t.Location != null ? t.Location.LocationName : null));

        CreateMap<CreateTimetableDto, Timetable>()
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.Location, o => o.Ignore());
    }
}