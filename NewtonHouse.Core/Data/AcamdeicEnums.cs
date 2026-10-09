using System;
using System.Collections.Generic;
using System.Text;

    namespace NewtonHouse.Core.Data
    {
        public enum AttendanceStatus
        {
            Present,
            Absent,
            Late,
            Excused
        }

        public enum Assessments
        {
            Test,
            Project,
            Exam,
            Assignment,
            Practical,
            Presentation,
            Essay,
            Research,
            Quiz
        }

        public enum AssessmentStatus
        {
            Pending,
            InProgress,
            Published,
            Completed,
            Overdue,
            Graded,
            Reviewed,
            Submitted,
            NotSubmitted
        }

        public enum Grades
        {
            PreSchool,
            Grade1,
            Grade2,
            Grade3,
            Grade4,
            Grade5,
            Grade6,
            Grade7,
            Grade8,
            Grade9,
            Grade10,
            Grade11,
            Grade12,
            Aftercare
        }

        public enum Subjects
        {
            Mathematics,
            Science,
            English,
            History,
            Geography,
            PhysicalEducation,
            Art,
            Music,
            Drama,
            ComputerScience,
            Economics,
            BusinessStudies,
            Afrikaans,
            LifeOrientation,
            Technology,
            Accounting,
            LifeSciences,
            ComputerApplicationsTechnology,
            ConsumerStudies,
            EngineeringGraphicsDesign,
            SocialSciences,
            PhysicalSciences,

        }

        public enum ClassSymbols { A, B, C, D, E, F }

        public enum AcademicTerms {Term1, Term2, Term3, Term4}
        

        public enum ReportCardStatus { Draft,Published,Archived, Reviewed, SentToParents}

        public enum Locations
        {
            Classroom,
            Laboratory,
            SportsField,
            Hall,
            Office,
            Other
        }

        public enum DaysOfWeek
        {
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }
    }

