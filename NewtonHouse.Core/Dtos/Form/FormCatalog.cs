using Microsoft.AspNetCore.Http;
using NewtonHouse.Core.Data;
using System.Collections.Generic;

namespace NewtonHouse.Core.Dtos.Form;

public static class FormCatalog
{
    public static readonly IReadOnlyList<FormCatalogEntry> All = new List<FormCatalogEntry>
    {
        // ── Consent & Medical ───────────────────────────────────────
        new()
        {
            Slug = "medical-consent",
            Title = "Medical Consent",
            Description = "Authorise the school to obtain emergency medical treatment if we cannot reach you in time.",
            Icon = "🩺",
            Category = "Consent & Medical",
            FormType = Forms.MedicalConsent,
            Fields = new[]
            {
                new FormField { Name = "ParentFullName", Label = "Parent / Guardian Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "ParentIdNumber", Label = "ID Number", Kind = FormFieldKind.Text, Required = true, MaxLength = 20 },
                new FormField { Name = "ContactNumber", Label = "Contact Number", Kind = FormFieldKind.Phone, Required = true, MaxLength = 20 },
                new FormField { Name = "LearnerFullName", Label = "Learner Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerGrade", Label = "Grade / Class", Kind = FormFieldKind.Text, Required = true, MaxLength = 50 },
                new FormField { Name = "MedicalAidName", Label = "Medical Aid (optional)", Kind = FormFieldKind.Text, MaxLength = 100 },
                new FormField { Name = "MedicalAidNumber", Label = "Medical Aid Number (optional)", Kind = FormFieldKind.Text, MaxLength = 50 },
                new FormField { Name = "Allergies", Label = "Known Allergies", Kind = FormFieldKind.TextArea, MaxLength = 500 },
                new FormField { Name = "MedicalConditions", Label = "Medical Conditions", Kind = FormFieldKind.TextArea, MaxLength = 500 },
                new FormField {
                    Name = "ConsentGiven",
                    Label = "I authorise emergency medical treatment",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                }
            }
        },

        new()
        {
            Slug = "media-consent",
            Title = "Media Consent",
            Description = "Permission for school-approved photos and videos to be used in newsletters and social media.",
            Icon = "📸",
            Category = "Consent & Medical",
            FormType = Forms.MediaConsent,
            Fields = new[]
            {
                new FormField { Name = "ParentFullName", Label = "Parent / Guardian Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerFullName", Label = "Learner Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerGrade", Label = "Grade / Class", Kind = FormFieldKind.Text, Required = true, MaxLength = 50 },
                new FormField {
                    Name = "ConsentLevel",
                    Label = "Level of consent",
                    Kind = FormFieldKind.Radio,
                    Required = true,
                    Options = new[] {
                        "Allow photos and videos on social media",
                        "Allow photos only in internal newsletters",
                        "No media use at all"
                    }
                },
                new FormField { Name = "Notes", Label = "Additional notes", Kind = FormFieldKind.TextArea, MaxLength = 500 }
            }
        },

        new()
        {
            Slug = "popia-consent",
            Title = "POPIA Consent",
            Description = "Consent for processing of personal information in line with the Protection of Personal Information Act.",
            Icon = "🔐",
            Category = "Consent & Medical",
            FormType = Forms.POPIAConsent,
            Fields = new[]
            {
                new FormField { Name = "ParentFullName", Label = "Parent / Guardian Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerFullName", Label = "Learner Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerGrade", Label = "Grade / Class", Kind = FormFieldKind.Text, Required = true, MaxLength = 50 },
                new FormField {
                    Name = "ConsentGiven",
                    Label = "I consent to Newton House processing my child's personal information for educational and administrative purposes",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                },
                new FormField {
                    Name = "MarketingConsent",
                    Label = "I also consent to receiving marketing communications from Newton House",
                    Kind = FormFieldKind.Checkbox
                }
            }
        },

        new()
        {
            Slug = "aftercare-indemnity",
            Title = "Aftercare Indemnity & Consent",
            Description = "Required for learners enrolled in the Newton House Aftercare Programme.",
            Icon = "🛡️",
            Category = "Consent & Medical",
            FormType = Forms.Indemnity,
            Fields = new[]
            {
                new FormField { Name = "ParentFullName", Label = "Parent / Guardian Full Name(s)", Kind = FormFieldKind.Text, Required = true, MaxLength = 200 },
                new FormField { Name = "ParentIdNumber", Label = "ID Number", Kind = FormFieldKind.Text, Required = true, MaxLength = 20 },
                new FormField { Name = "ContactNumber", Label = "Contact Number(s)", Kind = FormFieldKind.Phone, Required = true, MaxLength = 50 },
                new FormField { Name = "LearnerFullName", Label = "Learner Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerGrade", Label = "Grade / Class", Kind = FormFieldKind.Text, Required = true, MaxLength = 50 },
                new FormField {
                    Name = "MedicalConsent",
                    Label = "I authorise emergency medical treatment in loco parentis",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                },
                new FormField {
                    Name = "RiskAcknowledgement",
                    Label = "I acknowledge the inherent risks of aftercare activities (playground equipment, jungle gyms, trampolines, climbing frames, and recreational facilities)",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                },
                new FormField {
                    Name = "IndemnityAccepted",
                    Label = "I indemnify Newton House School, its Board, management, employees, agents, and volunteers against claims except where caused by proven gross negligence",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                },
                new FormField {
                    Name = "RulesAccepted",
                    Label = "I undertake to ensure my child complies with all safety rules and instructions issued by staff",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                },
                new FormField { Name = "SignedAt", Label = "Signed at", Kind = FormFieldKind.Text, Required = true, MaxLength = 100, Default = "Randburg" }
            }
        },

        // ── Activities & Transport ──────────────────────────────────
        new()
        {
            Slug = "excursion-consent",
            Title = "Excursion Consent",
            Description = "Consent for your child to participate in an upcoming school excursion.",
            Icon = "🚌",
            Category = "Activities & Transport",
            FormType = Forms.Excursion,
            Fields = new[]
            {
                new FormField { Name = "ParentFullName", Label = "Parent / Guardian Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerFullName", Label = "Learner Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerGrade", Label = "Grade / Class", Kind = FormFieldKind.Text, Required = true, MaxLength = 50 },
                new FormField { Name = "ExcursionName", Label = "Excursion name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "ExcursionDate", Label = "Excursion date", Kind = FormFieldKind.Date, Required = true },
                new FormField { Name = "EmergencyContact", Label = "Emergency contact number on the day", Kind = FormFieldKind.Phone, Required = true, MaxLength = 20 },
                new FormField {
                    Name = "ConsentGiven",
                    Label = "I give permission for my child to attend this excursion",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                }
            }
        },

        new()
        {
            Slug = "transport-consent",
            Title = "Transport Consent",
            Description = "Consent for your child to use school-arranged transport.",
            Icon = "🚐",
            Category = "Activities & Transport",
            FormType = Forms.Transport,
            Fields = new[]
            {
                new FormField { Name = "ParentFullName", Label = "Parent / Guardian Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerFullName", Label = "Learner Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerGrade", Label = "Grade / Class", Kind = FormFieldKind.Text, Required = true, MaxLength = 50 },
                new FormField { Name = "Route", Label = "Route / Bus number", Kind = FormFieldKind.Text, Required = true, MaxLength = 100 },
                new FormField {
                    Name = "Direction",
                    Label = "Transport required for",
                    Kind = FormFieldKind.Select,
                    Required = true,
                    Options = new[] { "Morning only", "Afternoon only", "Both morning and afternoon" }
                },
                new FormField { Name = "PickupAddress", Label = "Pickup address", Kind = FormFieldKind.TextArea, Required = true, MaxLength = 250 },
                new FormField {
                    Name = "ConsentGiven",
                    Label = "I consent to my child using school transport",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                }
            }
        },

        // ── General Administration ──────────────────────────────────
        new()
        {
            Slug = "school-policy-acknowledgement",
            Title = "School Policy Acknowledgement",
            Description = "Acknowledge the school's code of conduct and key policies.",
            Icon = "🏛️",
            Category = "General Admin",
            FormType = Forms.SchoolPolicy,
            Fields = new[]
            {
                new FormField { Name = "ParentFullName", Label = "Parent / Guardian Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerFullName", Label = "Learner Full Name", Kind = FormFieldKind.Text, Required = true, MaxLength = 150 },
                new FormField { Name = "LearnerGrade", Label = "Grade / Class", Kind = FormFieldKind.Text, Required = true, MaxLength = 50 },
                new FormField {
                    Name = "CodeOfConductAccepted",
                    Label = "I have read and accept the Code of Conduct",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                },
                new FormField {
                    Name = "UniformPolicyAccepted",
                    Label = "I have read and accept the Uniform Policy",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                },
                new FormField {
                    Name = "FeesPolicyAccepted",
                    Label = "I have read and accept the Fees Policy",
                    Kind = FormFieldKind.Checkbox,
                    Required = true
                }
            }
        }
    };

    public static FormCatalogEntry? Find(string slug)
        => All.FirstOrDefault(f => string.Equals(f.Slug, slug, System.StringComparison.OrdinalIgnoreCase));
}