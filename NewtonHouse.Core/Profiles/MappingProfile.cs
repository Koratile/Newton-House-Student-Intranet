#nullable disable
using AutoMapper;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Media;
using NewtonHouse.Core.Dtos.Operations;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ============================================================
        // USER
        // ============================================================
        CreateMap<AppUser, UserDto>();
        CreateMap<CreateUserDto, AppUser>()
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.DateCreated, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Parent, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.ModifiedAt, o => o.Ignore());
        CreateMap<UpdateUserDto, AppUser>()
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.DateCreated, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Parent, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.ModifiedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        // ============================================================
        // STUDENT
        // ============================================================
        CreateMap<Student, StudentDto>()
            .ForMember(d => d.StudentNumber,
                o => o.MapFrom(s => s.StudentNumber))  // computed column
            .ForMember(d => d.Fullname,
                o => o.MapFrom(s => s.User.FullName))
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(s => s.Class != null && s.Class.Grade != null
                    ? s.Class.Grade.GradeLevel
                    : null))
            .ForMember(d => d.ClassSymbol,
                o => o.MapFrom(s => s.Class != null ? s.Class.ClassSymbol : null))
            .ForMember(d => d.ClassTeacher,
                o => o.MapFrom(s => s.Class != null && s.Class.ClassTeacherStaff != null
                    ? s.Class.ClassTeacherStaff.User.FullName
                    : null))
            .ForMember(d => d.AttendanceRate, o => o.Ignore())
            .ForMember(d => d.Age, o => o.Ignore());

        CreateMap<CreateStudentDto, Student>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Class, o => o.Ignore())
            .ForMember(d => d.StudentSubjects, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.ModifiedAt, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.DeletedAt, o => o.Ignore());

        CreateMap<UpdateStudentDto, Student>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Class, o => o.Ignore())
            .ForMember(d => d.StudentSubjects, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.ModifiedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.IsActive, o => o.Ignore())
            .ForMember(d => d.DeletedAt, o => o.Ignore());

        // ============================================================
        // STAFF
        // ============================================================
        CreateMap<Staff, StaffDto>()
            .ForMember(d => d.Fullname, o => o.MapFrom(s => s.User.FullName))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.User.Email));

        CreateMap<CreateTeacherDto, Staff>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.ModifiedAt, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.DeletedAt, o => o.Ignore());

        CreateMap<UpdateStaffDto, Staff>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.ModifiedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.IsActive, o => o.Ignore())
            .ForMember(d => d.DeletedAt, o => o.Ignore());

        // ============================================================
        // PARENT
        // ============================================================
        CreateMap<Parent, ParentDto>()
            .ForMember(d => d.Fullname, o => o.MapFrom(p => p.User.FullName))
            .ForMember(d => d.Email, o => o.MapFrom(p => p.User.Email))
            .ForMember(d => d.ChildCount,
                o => o.MapFrom(p => p.Students != null ? p.Students.Count : 0));

        CreateMap<CreateParentDto, Parent>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Students, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.ModifiedAt, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.DeletedAt, o => o.Ignore());

        CreateMap<UpdateParentDto, Parent>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Students, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.ModifiedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.IsActive, o => o.Ignore())
            .ForMember(d => d.DeletedAt, o => o.Ignore());

        // ============================================================
        // ACADEMIC — GRADE
        // ============================================================
        CreateMap<Grade, GradeDto>()
            .ForMember(d => d.StudentCount,
                o => o.MapFrom(g => g.Classes != null
                    ? g.Classes.SelectMany(c => c.Students).Count()
                    : 0));

        CreateMap<CreateGradeDto, Grade>()
            .ForMember(d => d.GradeID, o => o.Ignore())
            .ForMember(d => d.Classes, o => o.Ignore())
            .ForMember(d => d.StaffSubjects, o => o.Ignore())
            .ForMember(d => d.Assessments, o => o.Ignore())
            .ForMember(d => d.Homeworks, o => o.Ignore())
            .ForMember(d => d.Media, o => o.Ignore())
            .ForMember(d => d.Notices, o => o.Ignore())
            .ForMember(d => d.Timetables, o => o.Ignore())
            .ForMember(d => d.Subjects, o => o.Ignore());

        CreateMap<UpdateGradeDto, Grade>()
            .ForMember(d => d.Classes, o => o.Ignore())
            .ForMember(d => d.StaffSubjects, o => o.Ignore())
            .ForMember(d => d.Assessments, o => o.Ignore())
            .ForMember(d => d.Homeworks, o => o.Ignore())
            .ForMember(d => d.Media, o => o.Ignore())
            .ForMember(d => d.Notices, o => o.Ignore())
            .ForMember(d => d.Timetables, o => o.Ignore())
            .ForMember(d => d.Subjects, o => o.Ignore());

        // ============================================================
        // ACADEMIC — CLASS (new — since the split introduced this)
        // ============================================================
        CreateMap<Class, ClassDto>()
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(c => c.Grade != null ? c.Grade.GradeLevel : null))
            .ForMember(d => d.ClassTeacherName,
                o => o.MapFrom(c => c.ClassTeacherStaff != null
                    ? c.ClassTeacherStaff.User.FullName
                    : null))
            .ForMember(d => d.StudentCount,
                o => o.MapFrom(c => c.Students != null ? c.Students.Count : 0));

        CreateMap<CreateClassDto, Class>()
            .ForMember(d => d.ClassID, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.ClassTeacherStaff, o => o.Ignore())
            .ForMember(d => d.Students, o => o.Ignore());

        CreateMap<UpdateClassDto, Class>()
            .ForMember(d => d.GradeID, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.ClassTeacherStaff, o => o.Ignore())
            .ForMember(d => d.Students, o => o.Ignore());

        // ============================================================
        // ACADEMIC — SUBJECT
        // ============================================================
        CreateMap<Subject, SubjectDto>();
        CreateMap<CreateSubjectDto, Subject>()
            .ForMember(d => d.SubjectID, o => o.Ignore())
            .ForMember(d => d.Assessments, o => o.Ignore())
            .ForMember(d => d.Homeworks, o => o.Ignore())
            .ForMember(d => d.StudentSubjects, o => o.Ignore())
            .ForMember(d => d.StaffSubjects, o => o.Ignore())   // plural
            .ForMember(d => d.Timetables, o => o.Ignore())
            .ForMember(d => d.Grades, o => o.Ignore())
            .ForMember(d => d.ReportCardSubjects, o => o.Ignore());

        CreateMap<UpdateSubjectDto, Subject>()
            .ForMember(d => d.Assessments, o => o.Ignore())
            .ForMember(d => d.Homeworks, o => o.Ignore())
            .ForMember(d => d.StudentSubjects, o => o.Ignore())
            .ForMember(d => d.StaffSubjects, o => o.Ignore())   // plural
            .ForMember(d => d.Timetables, o => o.Ignore())
            .ForMember(d => d.Grades, o => o.Ignore())
            .ForMember(d => d.ReportCardSubjects, o => o.Ignore());

        // ============================================================
        // ACADEMIC — ASSESSMENT LOOKUPS
        // ============================================================
        CreateMap<AssessmentType, AssessmentTypeDto>();
        CreateMap<AssessmentStatus, AssessmentStatusDto>();

        // ============================================================
        // ACADEMIC — ASSESSMENT
        // ============================================================
        CreateMap<Assessment, AssessmentDto>()
            .ForMember(d => d.AssessmentTypeCode,
                o => o.MapFrom(a => a.AssessmentType.Code))
            .ForMember(d => d.AssessmentTypeName,
                o => o.MapFrom(a => a.AssessmentType.DisplayName))
            .ForMember(d => d.AssessmentStatusCode,
                o => o.MapFrom(a => a.AssessmentStatus.Code))
            .ForMember(d => d.AssessmentStatusName,
                o => o.MapFrom(a => a.AssessmentStatus.DisplayName))
            .ForMember(d => d.GradeName,
                o => o.MapFrom(a => a.Grade != null ? a.Grade.GradeLevel : null))
            .ForMember(d => d.SubjectName,
                o => o.MapFrom(a => a.Subject != null ? a.Subject.Description : null))
            .ForMember(d => d.CreatedByName,
                o => o.MapFrom(a => a.CreatedByStaff != null
                    ? a.CreatedByStaff.User.FullName
                    : null))
            .ForMember(d => d.Results,
                o => o.MapFrom(a => a.AssessmentResults));

        CreateMap<AssessmentResult, AssessmentResultDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(r => r.Student.User.FullName))
            .ForMember(d => d.TotalMarks,
                o => o.MapFrom(r => r.Assessment != null ? r.Assessment.TotalMark : 0));

        CreateMap<CreateAssessmentDto, Assessment>()
            .ForMember(d => d.AssessmentID, o => o.Ignore())
            .ForMember(d => d.AssessmentType, o => o.Ignore())
            .ForMember(d => d.AssessmentStatus, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.CreatedByStaff, o => o.Ignore())
            .ForMember(d => d.AssessmentResults, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateAssessmentDto, Assessment>()
            .ForMember(d => d.AssessmentType, o => o.Ignore())
            .ForMember(d => d.AssessmentStatus, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.CreatedByStaff, o => o.Ignore())
            .ForMember(d => d.AssessmentResults, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        // ============================================================
        // ACADEMIC — TIMETABLE
        // ============================================================
        CreateMap<Timetable, TimetableDto>()
            .ForMember(d => d.GradeName,
                o => o.MapFrom(t => t.Grade != null ? t.Grade.GradeLevel : null))
            .ForMember(d => d.SubjectName,
                o => o.MapFrom(t => t.Subject != null ? t.Subject.Description : null))
            .ForMember(d => d.StaffName,
                o => o.MapFrom(t => t.Staff != null ? t.Staff.User.FullName : null))
            .ForMember(d => d.LocationName,
                o => o.MapFrom(t => t.Location != null ? t.Location.Name : null));

        CreateMap<CreateTimetableDto, Timetable>()
            .ForMember(d => d.TimetableID, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.Location, o => o.Ignore());

        // ============================================================
        // ATTENDANCE
        // ============================================================
        CreateMap<AttendanceRecord, AttendanceRecordDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(a => a.Student.User.FullName))
            .ForMember(d => d.StatusCode,
                o => o.MapFrom(a => a.Status != null ? a.Status.Code : null))
            .ForMember(d => d.StatusName,
                o => o.MapFrom(a => a.Status != null ? a.Status.DisplayName : null))
            .ForMember(d => d.RecordedByStaffName,
                o => o.MapFrom(a => a.RecordedByStaff != null
                    ? a.RecordedByStaff.User.FullName
                    : null));

        CreateMap<CreateAttendanceDto, AttendanceRecord>()
            .ForMember(d => d.AttendanceID, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.RecordedByStaff, o => o.Ignore());

        CreateMap<UpdateAttendanceDto, AttendanceRecord>()
            .ForMember(d => d.StudentID, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.AttendanceDate, o => o.Ignore())
            .ForMember(d => d.RecordedByStaffID, o => o.Ignore())
            .ForMember(d => d.RecordedByStaff, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore());

        // ============================================================
        // HOMEWORK
        // ============================================================
        CreateMap<Homework, HomeworkDto>()
            .ForMember(d => d.SubjectName,
                o => o.MapFrom(h => h.Subject != null ? h.Subject.Description : null))
            .ForMember(d => d.GradeName,
                o => o.MapFrom(h => h.Grade != null ? h.Grade.GradeLevel : null))
            .ForMember(d => d.AssignedByStaffName,
                o => o.MapFrom(h => h.Staff != null ? h.Staff.User.FullName : null));

        CreateMap<CreateHomeworkDto, Homework>()
            .ForMember(d => d.HomeworkID, o => o.Ignore())
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateHomeworkDto, Homework>()
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        // ============================================================
        // LOCATION
        // ============================================================
        CreateMap<Location, LocationDto>();
        CreateMap<CreateLocationDto, Location>()
            .ForMember(d => d.LocationID, o => o.Ignore())
            .ForMember(d => d.Timetables, o => o.Ignore());

        // ============================================================
        // MEDIA
        // ============================================================
        CreateMap<Media, MediaDto>()
            .ForMember(d => d.GradeName,
                o => o.MapFrom(m => m.Grade != null ? m.Grade.GradeLevel : null))
            .ForMember(d => d.UploadedByStaffName,
                o => o.MapFrom(m => m.UploadedByStaff != null
                    ? m.UploadedByStaff.User.FullName
                    : null));

        CreateMap<CreateMediaDto, Media>()
            .ForMember(d => d.MediaID, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.UploadedByStaff, o => o.Ignore())
            .ForMember(d => d.UploadedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        // ============================================================
        // NOTICE
        // ============================================================
        CreateMap<Notice, NoticeDto>()
            .ForMember(d => d.StaffName,
                o => o.MapFrom(n => n.Staff != null ? n.Staff.User.FullName : null));

        CreateMap<CreateNoticeDto, Notice>()
            .ForMember(d => d.NoticeID, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.DatePosted, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateNoticeDto, Notice>()
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.DatePosted, o => o.Ignore());

        // ============================================================
        // TEACHER COMMENT
        // ============================================================
        CreateMap<TeacherComment, TeacherCommentDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(tc => tc.Student.User.FullName))
            .ForMember(d => d.StaffName,
                o => o.MapFrom(tc => tc.Staff.User.FullName));

        CreateMap<CreateTeacherCommentDto, TeacherComment>()
            .ForMember(d => d.CommentID, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.CommentDate, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateTeacherCommentDto, TeacherComment>()
            .ForMember(d => d.StudentID, o => o.Ignore())
            .ForMember(d => d.StaffID, o => o.Ignore())
            .ForMember(d => d.CommentDate, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore());
    }
}