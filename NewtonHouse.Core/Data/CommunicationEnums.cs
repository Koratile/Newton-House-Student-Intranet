using System;
using System.Collections.Generic;
using System.Text;

namespace NewtonHouse.Core.Data
{
    
        // --------- Notices & Messages ------- //
        public enum NoticeTypes
        {
            General,
            Emergency,
            Weather,
            Security,
            Sports,
            Cultural,
            Academic,
            ParentEvening,
            Transport,
            Medical,
            Event,
            Urgent
        }

        public enum MessageStatus
        {
            Sent,
            Delivered,
            Read,
            Draft,
            Failed
        }

        public enum MessageTypes
        {
            General,
            ParentTeacher,
            StaffAnnouncement,
            Emergency,
            Sports,
            Cultural,
            Administrative
        }

        public enum NotificationChannels
        {
            Email,
            SMS,
            PushNotification,
            InApp,
            WhatsApp
        }

        // --- Forms & Consent ---
        public enum FormFieldKind
        {
            Text,
            Email,
            Phone,
            Number,
            Date,
            TextArea,
            Checkbox,
            Select,
            Radio
        }

        public enum Forms
        {
            Excursion,
            MedicalConsent,
            MediaConsent,
            POPIAConsent,
            Indemnity,
            SchoolPolicy,
            Transport,
            Tour,
            Production,
            GeneralConsent,
            PhotoConsent,
            CampConsent,
            AthleticsConsent
        }

        public enum FormStatus
        {
            Pending,
            Signed,
            Expired,
            Rejected,
            Draft,
            Withdrawn
        }

        public enum ConsentStatus
        {
            Pending,
            Granted,
            Denied,
            Expired,
            NotRequired
        }

    // --------- Events & Activities ----------- //
        public enum Events
        {
            Sports,
            Cultural,
            Academic,
            ParentEvening,
            Excursion,
            PublicHoliday,
            Exam,
            Assessment,
            Meeting,
            Music,
            Drama,
            Debate,
            Choir,
            Arts,
            Community
        }

        public enum EventStatus
        {
            Upcoming,
            Ongoing,
            Completed,
            Cancelled,
            Postponed
        }

        public enum Sports
        {
            Rugby,
            Netball,
            Soccer,
            Cricket,
            Hockey,
            Tennis,
            Swimming,
            Athletics,
            Chess,
            Basketball,
            Volleyball,
            Golf,
            CrossCountry,
            WaterPolo,
            Squash
        }

        public enum CulturalActivities
        {
            Drama,
            Choir,
            Debate,
            PublicSpeaking,
            Chess,
            Orchestra,
            Band,
            Dance,
            Art,
            Photography,
            Poetry,
            CreativeWriting
        }

//-----------  Wellbeing, Emergency & Transport -----------//
        public enum WellbeingCategories
        {
            MentalHealth,
            Counseling,
            LearningSupport,
            Bullying,
            CyberSafety,
            StressManagement,
            PeerSupport,
            AntiBullying,
            SubstanceAbuse,
            GriefSupport
        }

        public enum EmergencyTypes
        {
            Medical,
            Security,
            Weather,
            PowerFailure,
            WaterInterruption,
            RoadClosure,
            Fire,
            Lockdown,
            BombThreat,
            NaturalDisaster,
            General
        }

        public enum TransportStatus
        {
            OnTime,
            Delayed,
            Cancelled,
            EnRoute,
            Arrived,
            Departed
        }

        // --- Payments & Media ---
        public enum PaymentStatus
        {
            Pending,
            Paid,
            Failed,
            Refunded,
            PartiallyPaid,
            Overdue,
            Cancelled
        }

        public enum MediaTypes
        {
            Photo,
            Video,
            Podcast,
            Document,
            Slideshow
        }
    
}
