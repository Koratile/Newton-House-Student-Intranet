using System;
using System.Collections.Generic;
using System.Text;


    namespace NewtonHouse.Core.Data
    {
        public enum UserRoles
        {
            Admin,
            Parent,
            Student,
            Teacher,
            Staff
        }

        public enum Genders
        {
            Male,
            Female,
            Other,
            PreferNotToSay
        }

        public enum Relationships
        {
            Mother,
            Father,
            Parent,
            Guardian,
            Grandparent,
            Aunt,
            Uncle,
            Sibling,
            Stepparent,
            FosterParent,
            Other
        }

        public enum StaffMembers
        {
            General,
            Teacher,
            AssistantTeacher,
            HeadOfDepartment,
            Principal,
            VicePrincipal,
            Administrator,
            Counselor,
            Librarian,
            Coach,
            SupportStaff,
            ITSupport,
            Security,
            Nurse,
            Receptionist,
            Groundskeeper,
        }
    }
