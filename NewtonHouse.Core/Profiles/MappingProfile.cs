#nullable disable
using AutoMapper;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Consent;
using NewtonHouse.Core.Dtos.Dashboard;
using NewtonHouse.Core.Dtos.Media;
using NewtonHouse.Core.Dtos.Operations;
using NewtonHouse.Core.Dtos.Payments;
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
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.FullName, o => o.Ignore())       // computed column
            .ForMember(d => d.DateCreated, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.ModifiedAt, o => o.Ignore())
            .ForMember(d => d.DeletedAt, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Parent, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore());

        CreateMap<UpdateUserDto, AppUser>()
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.FullName, o => o.Ignore())
            .ForMember(d => d.DateCreated, o => o.Ignore())
            .ForMember(d => d.DeletedAt, o => o.Ignore())
            .ForMember(d => d.ModifiedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Parent, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore());

        // ============================================================
        // STUDENT
        // ============================================================
        CreateMap<Student, StudentDto>()
            .ForMember(d => d.Fullname, o => o.MapFrom(s => s.User != null ? s.User.FullName : null))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.User != null ? s.User.Email : null))
            .ForMember(d => d.ClassID, o => o.MapFrom(s => s.ClassID))
            .ForMember(d => d.ClassSymbol,
                o => o.MapFrom(s => s.Class != null ? s.Class.ClassSymbol : null))
            .ForMember(d => d.GradeID,
                o => o.MapFrom(s => s.Class != null ? s.Class.GradeID : 0))
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(s => s.Class != null && s.Class.Grade != null
                    ? s.Class.Grade.GradeLevel
                    : null))
            .ForMember(d => d.ClassTeacher,
                o => o.MapFrom(s => s.Class != null
                    && s.Class.ClassTeacherStaff != null
                    && s.Class.ClassTeacherStaff.User != null
                    ? s.Class.ClassTeacherStaff.User.FullName
                    : null))
            .ForMember(d => d.AttendanceRate, o => o.Ignore())   // comes from vw_StudentAttendanceRate
            .ForMember(d => d.Age, o => o.Ignore())   // computed
            .ForMember(d => d.Addresses,
                o => o.MapFrom(s => s.StudentAddresses != null
                    ? s.StudentAddresses.Select(sa => sa.Address).ToList()
                    : new List<ParentAddress>()));

        CreateMap<CreateStudentDto, Student>()
            .ForMember(d => d.StudentID, o => o.Ignore())
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.StudentNumber, o => o.Ignore())   // computed column
            .ForMember(d => d.Class, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.ModifiedAt, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.DeletedAt, o => o.Ignore())
            .ForMember(d => d.WellnessFlag, o => o.Ignore())
            .ForMember(d => d.MedicalAlert, o => o.Ignore())
            .ForMember(d => d.EmergencyName, o => o.Ignore())
            .ForMember(d => d.EmergencyPhone, o => o.Ignore())
            .ForMember(d => d.AssessmentResults, o => o.Ignore())
            .ForMember(d => d.AttendanceRecords, o => o.Ignore())
            .ForMember(d => d.Incidents, o => o.Ignore())
            .ForMember(d => d.Invoices, o => o.Ignore())
            .ForMember(d => d.ReportCards, o => o.Ignore())
            .ForMember(d => d.StudentAddresses, o => o.Ignore())
            .ForMember(d => d.StudentConsents, o => o.Ignore())
            .ForMember(d => d.StudentSubjects, o => o.Ignore())
            .ForMember(d => d.SupportNotes, o => o.Ignore())
            .ForMember(d => d.TeacherComments, o => o.Ignore())
            .ForMember(d => d.WellnessCheckins, o => o.Ignore())
            .ForMember(d => d.Parents, o => o.Ignore());

        CreateMap<UpdateStudentDto, Student>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.StudentNumber, o => o.Ignore())
            .ForMember(d => d.Class, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.ModifiedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.DeletedAt, o => o.Ignore())
            .ForMember(d => d.AssessmentResults, o => o.Ignore())
            .ForMember(d => d.AttendanceRecords, o => o.Ignore())
            .ForMember(d => d.Incidents, o => o.Ignore())
            .ForMember(d => d.Invoices, o => o.Ignore())
            .ForMember(d => d.ReportCards, o => o.Ignore())
            .ForMember(d => d.StudentAddresses, o => o.Ignore())
            .ForMember(d => d.StudentConsents, o => o.Ignore())
            .ForMember(d => d.StudentSubjects, o => o.Ignore())
            .ForMember(d => d.SupportNotes, o => o.Ignore())
            .ForMember(d => d.TeacherComments, o => o.Ignore())
            .ForMember(d => d.WellnessCheckins, o => o.Ignore())
            .ForMember(d => d.Parents, o => o.Ignore());

        // ============================================================
        // STAFF
        // ============================================================
        CreateMap<Staff, StaffDto>()
            .ForMember(d => d.Fullname, o => o.MapFrom(s => s.User != null ? s.User.FullName : null))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.User != null ? s.User.Email : null))
            .ForMember(d => d.UserRole, o => o.MapFrom(s => s.User != null ? s.User.UserRole : null));

        CreateMap<CreateTeacherDto, Staff>()
            .ForMember(d => d.StaffID, o => o.Ignore())
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.ModifiedAt, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.DeletedAt, o => o.Ignore())
            .ForMember(d => d.Classes, o => o.Ignore())
            .ForMember(d => d.Assessments, o => o.Ignore())
            .ForMember(d => d.AttendanceRecords, o => o.Ignore())
            .ForMember(d => d.Homeworks, o => o.Ignore())
            .ForMember(d => d.Incidents, o => o.Ignore())
            .ForMember(d => d.Media, o => o.Ignore())
            .ForMember(d => d.Notices, o => o.Ignore())
            .ForMember(d => d.Payments, o => o.Ignore())
            .ForMember(d => d.StaffSubjects, o => o.Ignore())
            .ForMember(d => d.SupportNotes, o => o.Ignore())
            .ForMember(d => d.TeacherComments, o => o.Ignore())
            .ForMember(d => d.Timetables, o => o.Ignore());

        CreateMap<UpdateStaffDto, Staff>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.ModifiedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.DeletedAt, o => o.Ignore())
            .ForMember(d => d.Classes, o => o.Ignore())
            .ForMember(d => d.Assessments, o => o.Ignore())
            .ForMember(d => d.AttendanceRecords, o => o.Ignore())
            .ForMember(d => d.Homeworks, o => o.Ignore())
            .ForMember(d => d.Incidents, o => o.Ignore())
            .ForMember(d => d.Media, o => o.Ignore())
            .ForMember(d => d.Notices, o => o.Ignore())
            .ForMember(d => d.Payments, o => o.Ignore())
            .ForMember(d => d.StaffSubjects, o => o.Ignore())
            .ForMember(d => d.SupportNotes, o => o.Ignore())
            .ForMember(d => d.TeacherComments, o => o.Ignore())
            .ForMember(d => d.Timetables, o => o.Ignore());

        // ============================================================
        // PARENT
        // ============================================================
        CreateMap<Parent, ParentDto>()
            .ForMember(d => d.Fullname, o => o.MapFrom(p => p.User != null ? p.User.FullName : null))
            .ForMember(d => d.Email, o => o.MapFrom(p => p.User != null ? p.User.Email : null))
            .ForMember(d => d.ChildCount,
                o => o.MapFrom(p => p.Students != null ? p.Students.Count : 0))
            .ForMember(d => d.StudentIDs,
                o => o.MapFrom(p => p.Students != null
                    ? p.Students.Select(s => s.StudentID).ToList()
                    : new List<int>()))
            .ForMember(d => d.Addresses,
                o => o.MapFrom(p => p.ParentAddresses));

        CreateMap<CreateParentDto, Parent>()
            .ForMember(d => d.ParentID, o => o.Ignore())
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Students, o => o.Ignore())
            .ForMember(d => d.ParentAddresses, o => o.Ignore())
            .ForMember(d => d.StudentConsents, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.ModifiedAt, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.DeletedAt, o => o.Ignore());

        CreateMap<UpdateParentDto, Parent>()
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Students, o => o.Ignore())
            .ForMember(d => d.ParentAddresses, o => o.Ignore())
            .ForMember(d => d.StudentConsents, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.ModifiedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.DeletedAt, o => o.Ignore());

        CreateMap<ParentAddress, ParentAddressDto>();
        CreateMap<ParentAddress, StudentAddressDto>();
        CreateMap<ParentAddressDto, ParentAddress>()
            .ForMember(d => d.Parent, o => o.Ignore())
            .ForMember(d => d.ModifiedAt, o => o.Ignore())
            .ForMember(d => d.StudentAddresses, o => o.Ignore());

        // ============================================================
        // ACADEMIC — GRADE
        // ============================================================
        CreateMap<Grade, GradeDto>()
            .ForMember(d => d.StudentCount,
                o => o.MapFrom(g => g.Classes != null
                    ? g.Classes.SelectMany(c => c.Students).Count()
                    : 0))
            .ForMember(d => d.Classes, o => o.MapFrom(g => g.Classes));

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
        // ACADEMIC — CLASS
        // ============================================================
        CreateMap<Class, ClassDto>()
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(c => c.Grade != null ? c.Grade.GradeLevel : null))
            .ForMember(d => d.ClassTeacherName,
                o => o.MapFrom(c => c.ClassTeacherStaff != null
                    && c.ClassTeacherStaff.User != null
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
            .ForMember(d => d.StaffSubjects, o => o.Ignore())
            .ForMember(d => d.Timetables, o => o.Ignore())
            .ForMember(d => d.Grades, o => o.Ignore())
            .ForMember(d => d.ReportCardSubjects, o => o.Ignore());

        CreateMap<UpdateSubjectDto, Subject>()
            .ForMember(d => d.Assessments, o => o.Ignore())
            .ForMember(d => d.Homeworks, o => o.Ignore())
            .ForMember(d => d.StudentSubjects, o => o.Ignore())
            .ForMember(d => d.StaffSubjects, o => o.Ignore())
            .ForMember(d => d.Timetables, o => o.Ignore())
            .ForMember(d => d.Grades, o => o.Ignore())
            .ForMember(d => d.ReportCardSubjects, o => o.Ignore());

        // StudentSubjects
        CreateMap<StudentSubject, StudentSubjectDto>()
            .ForMember(d => d.SubjectDescription,
                o => o.MapFrom(s => s.Subject != null ? s.Subject.Description : null))
            .ForMember(d => d.SubjectType,
                o => o.MapFrom(s => s.Subject != null ? s.Subject.SubjectType : null));

        CreateMap<StudentSubject, SubjectDto>()
            .ForMember(d => d.SubjectID, o => o.MapFrom(s => s.SubjectID))
            .ForMember(d => d.Description,
                o => o.MapFrom(s => s.Subject != null ? s.Subject.Description : null))
            .ForMember(d => d.SubjectType,
                o => o.MapFrom(s => s.Subject != null ? s.Subject.SubjectType : null));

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
                o => o.MapFrom(a => a.AssessmentType != null ? a.AssessmentType.Code : null))
            .ForMember(d => d.AssessmentTypeName,
                o => o.MapFrom(a => a.AssessmentType != null ? a.AssessmentType.DisplayName : null))
            .ForMember(d => d.AssessmentStatusCode,
                o => o.MapFrom(a => a.AssessmentStatus != null ? a.AssessmentStatus.Code : null))
            .ForMember(d => d.AssessmentStatusName,
                o => o.MapFrom(a => a.AssessmentStatus != null ? a.AssessmentStatus.DisplayName : null))
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(a => a.Grade != null ? a.Grade.GradeLevel : null))
            .ForMember(d => d.SubjectName,
                o => o.MapFrom(a => a.Subject != null ? a.Subject.Description : null))
            .ForMember(d => d.CreatedByName,
                o => o.MapFrom(a => a.CreatedByStaff != null
                    && a.CreatedByStaff.User != null
                    ? a.CreatedByStaff.User.FullName
                    : null))
            .ForMember(d => d.Results,
                o => o.MapFrom(a => a.AssessmentResults));

        CreateMap<Assessment, AssessmentItemDto>()
            .ForMember(d => d.Subject,
                o => o.MapFrom(a => a.Subject != null ? a.Subject.Description : null))
            .ForMember(d => d.Type,
                o => o.MapFrom(a => a.AssessmentType != null ? a.AssessmentType.DisplayName : null))
            .ForMember(d => d.IsCompleted,
                o => o.MapFrom(a => a.AssessmentStatus != null &&
                    a.AssessmentStatus.Code == "Completed"));

        CreateMap<AssessmentResult, AssessmentResultDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(r => r.Student != null && r.Student.User != null
                    ? r.Student.User.FullName
                    : null))
            .ForMember(d => d.TotalMark,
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

        CreateMap<CreateAssessmentResultDto, AssessmentResult>()
            .ForMember(d => d.AssessmentResultID, o => o.Ignore())
            .ForMember(d => d.Assessment, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore());

        // ============================================================
        // ACADEMIC — TIMETABLE  (Option A — Location nav resolved)
        // ============================================================
        CreateMap<Timetable, TimetableDto>()
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(t => t.Grade != null ? t.Grade.GradeLevel : null))
            .ForMember(d => d.SubjectName,
                o => o.MapFrom(t => t.Subject != null ? t.Subject.Description : null))
            .ForMember(d => d.StaffName,
                o => o.MapFrom(t => t.Staff != null && t.Staff.User != null
                    ? t.Staff.User.FullName
                    : null))
            .ForMember(d => d.LocationName,
                o => o.MapFrom(t => t.Location != null ? t.Location.Name : null));

        CreateMap<CreateTimetableDto, Timetable>()
            .ForMember(d => d.TimetableID, o => o.Ignore())
            .ForMember(d => d.Grade, o => o.Ignore())
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.Location, o => o.Ignore());   // 👈 added

        // ============================================================
        // ATTENDANCE
        // ============================================================
        CreateMap<AttendanceRecord, AttendanceRecordDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(a => a.Student != null && a.Student.User != null
                    ? a.Student.User.FullName
                    : null))
            .ForMember(d => d.StatusCode,
                o => o.MapFrom(a => a.Status != null ? a.Status.Code : null))
            .ForMember(d => d.StatusName,
                o => o.MapFrom(a => a.Status != null ? a.Status.DisplayName : null))
            .ForMember(d => d.RecordedByStaffName,
                o => o.MapFrom(a => a.RecordedByStaff != null && a.RecordedByStaff.User != null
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
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(h => h.Grade != null ? h.Grade.GradeLevel : null))
            .ForMember(d => d.StaffName,
                o => o.MapFrom(h => h.Staff != null && h.Staff.User != null
                    ? h.Staff.User.FullName
                    : null));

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
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(m => m.Grade != null ? m.Grade.GradeLevel : null))
            .ForMember(d => d.UploadedByStaffName,
                o => o.MapFrom(m => m.UploadedByStaff != null && m.UploadedByStaff.User != null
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
                o => o.MapFrom(n => n.Staff != null && n.Staff.User != null
                    ? n.Staff.User.FullName
                    : null))
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(n => n.Grade != null ? n.Grade.GradeLevel : null));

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
        // CALENDAR EVENT
        // ============================================================
        CreateMap<CalendarEvent, EventDto>()
            .ForMember(d => d.CreatedByStaffName,
                o => o.MapFrom(e => e.CreatedByStaff != null && e.CreatedByStaff.User != null
                    ? e.CreatedByStaff.User.FullName
                    : null));

        CreateMap<CreateEventDto, CalendarEvent>()
            .ForMember(d => d.EventID, o => o.Ignore())
            .ForMember(d => d.CreatedByStaff, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        // ============================================================
        // TEACHER COMMENT
        // ============================================================
        CreateMap<TeacherComment, TeacherCommentDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(tc => tc.Student != null && tc.Student.User != null
                    ? tc.Student.User.FullName
                    : null))
            .ForMember(d => d.StaffName,
                o => o.MapFrom(tc => tc.Staff != null && tc.Staff.User != null
                    ? tc.Staff.User.FullName
                    : null));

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

        // ============================================================
        // SUPPORT NOTE (Learning Support)
        // ============================================================
        CreateMap<SupportNote, LearningSupportUpdateDto>()
            .ForMember(d => d.UpdateID, o => o.MapFrom(sn => sn.NoteID))
            .ForMember(d => d.Title, o => o.MapFrom(sn => sn.Category))
            .ForMember(d => d.CategoryID, o => o.MapFrom(_ => (byte)0))
            .ForMember(d => d.CategoryName, o => o.MapFrom(sn => sn.Category))
            .ForMember(d => d.Update, o => o.MapFrom(sn => sn.Note))
            .ForMember(d => d.NextSteps, o => o.Ignore())
            .ForMember(d => d.SupportStaff, o => o.MapFrom(sn => sn.Staff != null && sn.Staff.User != null
                                                                ? sn.Staff.User.FullName
                                                                : null))
            .ForMember(d => d.DatePosted, o => o.MapFrom(sn => sn.CreatedAt));

        CreateMap<CreateLearningSupportUpdateDto, SupportNote>()
            .ForMember(d => d.NoteID, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        // ============================================================
        // WELLNESS
        // ============================================================
        CreateMap<WellnessCategory, WellnessSummaryDto>()
            .ForMember(d => d.StudentID, o => o.Ignore())
            .ForMember(d => d.StudentName, o => o.Ignore())
            .ForMember(d => d.WellnessFlag, o => o.Ignore())
            .ForMember(d => d.HasMedicalAlert, o => o.Ignore())
            .ForMember(d => d.OpenIncidents, o => o.Ignore())
            .ForMember(d => d.LatestMoodScore, o => o.Ignore())
            .ForMember(d => d.LastCheckinAt, o => o.Ignore());

        CreateMap<WellnessCheckin, WellnessCheckinDto>()
            .ForMember(d => d.CategoryName,
                o => o.MapFrom(w => w.Category != null ? w.Category.DisplayName : null))
            .ForMember(d => d.MoodLabel, o => o.MapFrom(w => MoodLabelFor(w.MoodScore)));

        CreateMap<CreateWellnessCheckinDto, WellnessCheckin>()
            .ForMember(d => d.CheckinID, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.RecordedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        // ============================================================
        // INCIDENT
        // ============================================================
        CreateMap<Incident, IncidentDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(i => i.Student != null && i.Student.User != null
                    ? i.Student.User.FullName
                    : null))
            .ForMember(d => d.StaffName,
                o => o.MapFrom(i => i.Staff != null && i.Staff.User != null
                    ? i.Staff.User.FullName
                    : null));

        CreateMap<CreateIncidentDto, Incident>()
            .ForMember(d => d.IncidentID, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore())
            .ForMember(d => d.Status, o => o.MapFrom(_ => "Open"));

        CreateMap<UpdateIncidentDto, Incident>()
            .ForMember(d => d.StudentID, o => o.Ignore())
            .ForMember(d => d.StaffID, o => o.Ignore())
            .ForMember(d => d.OccurredAt, o => o.Ignore())
            .ForMember(d => d.Severity, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Staff, o => o.Ignore());

        // ============================================================
        // CONSENT
        // ============================================================
        CreateMap<StudentConsent, ConsentDto>()
            .ForMember(d => d.ConsentCode,
                o => o.MapFrom(c => c.ConsentType != null ? c.ConsentType.Code : null))
            .ForMember(d => d.ConsentName,
                o => o.MapFrom(c => c.ConsentType != null ? c.ConsentType.DisplayName : null))
            .ForMember(d => d.SignedByParentName,
                o => o.MapFrom(c => c.SignedByParent != null && c.SignedByParent.User != null
                    ? c.SignedByParent.User.FullName
                    : null));

        CreateMap<vw_StudentConsentCurrent, ConsentCurrentDto>();
        CreateMap<vw_StudentPendingConsent, ConsentCurrentDto>();

        CreateMap<vw_StudentConsentCurrent, ConsentDto>()
            .ForMember(d => d.ConsentID, o => o.Ignore())
            .ForMember(d => d.SignedByParentID, o => o.Ignore())
            .ForMember(d => d.SignedByParentName, o => o.Ignore())
            .ForMember(d => d.IpAddress, o => o.Ignore())
            .ForMember(d => d.Notes, o => o.Ignore())
            .ForMember(d => d.RevokedAt, o => o.Ignore());

        // ============================================================
        // FINANCE — INVOICE / PAYMENT
        // ============================================================
        CreateMap<Invoice, InvoiceSummaryDto>()
            .ForMember(d => d.InvoiceNumber, o => o.Ignore())
            .ForMember(d => d.StudentName,
                o => o.MapFrom(i => i.Student != null && i.Student.User != null
                    ? i.Student.User.FullName
                    : null))
            .ForMember(d => d.GradeName,
                o => o.MapFrom(i => i.Student != null
                    && i.Student.Class != null
                    && i.Student.Class.Grade != null
                    ? i.Student.Class.Grade.GradeLevel
                    : null))
            .ForMember(d => d.FeeTypeName, o => o.Ignore())
            .ForMember(d => d.Balance, o => o.MapFrom(i => i.Amount - i.AmountPaid))
            .ForMember(d => d.AcademicYear,
                o => o.MapFrom(i => (short)i.IssueDate.Year))
            .ForMember(d => d.Term, o => o.Ignore())
            .ForMember(d => d.StatusCode,
                o => o.MapFrom(i => i.Status != null ? i.Status.Code : null))
            .ForMember(d => d.StatusName,
                o => o.MapFrom(i => i.Status != null ? i.Status.DisplayName : null))
            .ForMember(d => d.IsOverdue,
                o => o.MapFrom(i => i.DueDate.HasValue && i.DueDate.Value < DateOnly.FromDateTime(DateTime.UtcNow)
                    && i.AmountPaid < i.Amount));

        CreateMap<vw_InvoiceSummary, InvoiceSummaryDto>();

        CreateMap<CreateInvoiceDto, Invoice>()
            .ForMember(d => d.InvoiceID, o => o.Ignore())
            .ForMember(d => d.AmountPaid, o => o.MapFrom(_ => 0m))
            .ForMember(d => d.Student, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.Payments, o => o.Ignore());

        CreateMap<Payment, PaymentHistoryDto>()
            .ForMember(d => d.MethodName,
                o => o.MapFrom(p => p.Method != null ? p.Method.DisplayName : null))
            .ForMember(d => d.StatusCode,
                o => o.MapFrom(p => p.Status != null ? p.Status.Code : null))
            .ForMember(d => d.StatusName,
                o => o.MapFrom(p => p.Status != null ? p.Status.DisplayName : null))
            .ForMember(d => d.ProofFilePath,
                o => o.MapFrom(p => p.ProofOfPayments != null && p.ProofOfPayments.Any()
                    ? p.ProofOfPayments.First().FilePath
                    : null));

        CreateMap<ProofOfPayment, ProofOfPaymentDto>();

        // ============================================================
        // VIEW / DASHBOARD
        // ============================================================
        CreateMap<vw_StudentBalance, StudentBalanceDto>();
        CreateMap<vw_StudentAttendanceRate, StudentAttendanceRateDto>();
        CreateMap<vw_StudentWellnessSummary, WellnessSummaryDto>();
        CreateMap<vw_ReportCardSummary, ReportCardSummaryDto>();

        // ============================================================
        // REPORT CARD
        // ============================================================
        CreateMap<ReportCard, ReportCardSummaryDto>()
            .ForMember(d => d.StudentName,
                o => o.MapFrom(r => r.Student != null && r.Student.User != null
                    ? r.Student.User.FullName
                    : null))
            .ForMember(d => d.GradeLevel,
                o => o.MapFrom(r => r.Student != null
                    && r.Student.Class != null
                    && r.Student.Class.Grade != null
                    ? r.Student.Class.Grade.GradeLevel
                    : null))
            .ForMember(d => d.ClassTeacherName,
                o => o.MapFrom(r => r.Student != null
                    && r.Student.Class != null
                    && r.Student.Class.ClassTeacherStaff != null
                    && r.Student.Class.ClassTeacherStaff.User != null
                    ? r.Student.Class.ClassTeacherStaff.User.FullName
                    : null))
            .ForMember(d => d.StatusCode,
                o => o.MapFrom(r => r.Status != null ? r.Status.Code : null));
    }

    // ----------------------------------------------------------------
    // Helper
    // ----------------------------------------------------------------
    private static string MoodLabelFor(byte score) => score switch
    {
        1 => "Very Low",
        2 => "Low",
        3 => "Neutral",
        4 => "Good",
        5 => "Excellent",
        _ => "Unknown"
    };
}