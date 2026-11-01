namespace NewtonHouse.Core.Dtos.Consent;

/// <summary>
/// One consent form shown on the Consent Forms page.
/// ConsentCode links the entry to a row in dbo.ConsentType so it can be signed online.
/// </summary>
public class ConsentFormDto
{
    public string Slug { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string? ConsentCode { get; init; }

    // NEW: The fields the parent must fill in
    public List<FormFieldDto> Fields { get; init; } = new();
}

/// <summary>
/// Represents a single input field on a consent form.
/// </summary>
public class FormFieldDto
{
    public string FieldName { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public string Type { get; init; } = "text"; // "text", "date", "checkbox", "textarea"
    public bool IsRequired { get; init; }
    public string? Placeholder { get; init; }
    public string? HelpText { get; init; }
}

/// <summary>The fixed list of consent forms shown on the Consent Forms page.</summary>
public static class ConsentForms
{
    public const string ConsentMedical = "Consent & Medical";
    public const string ActivitiesTransport = "Activities & Transport";
    public const string GeneralAdmin = "General Admin";

    // Category order, icon and tint as shown on the Consent Forms screen.
    public static readonly (string Name, string Icon, string Tint)[] Categories =
    [
        (ConsentMedical, "🩺", "nh-tint-1"),
        (ActivitiesTransport, "🚌", "nh-tint-2"),
        (GeneralAdmin, "🏛️", "nh-tint-4")
    ];

    // ConsentCode values match dbo.ConsentType.Code (see DBSeeder).
    public static readonly IReadOnlyList<ConsentFormDto> All = new List<ConsentFormDto>
    {
        // ==========================================
        // MEDICAL & INDEMNITY
        // ==========================================
        new()
        {
            Slug = "aftercare-indemnity",
            Category = ConsentMedical,
            Icon = "🛡️",
            ConsentCode = "Indemnity",
            Title = "Aftercare Indemnity & Consent",
            Description = "Required for learners enrolled in the Newton House Aftercare Programme.",
            Fields = new()
            {
                new() { FieldName = "MedicalConsent", Label = "I authorise emergency medical treatment", Type = "checkbox", IsRequired = true },
                new() { FieldName = "RiskIndemnity", Label = "I accept the risks of aftercare activities", Type = "checkbox", IsRequired = true },
                new() { FieldName = "Rules", Label = "I agree to the rules and supervision policy", Type = "checkbox", IsRequired = true }
            }
        },
        new()
        {
            Slug = "medical-info",
            Category = ConsentMedical,
            Icon = "🩺",
            ConsentCode = "Medical",
            Title = "Medical Information (Confidential)",
            Description = "Please provide updated medical details for emergencies.",
            Fields = new()
            {
                new() { FieldName = "MedicalAid", Label = "Medical Aid Scheme", Type = "text", IsRequired = false },
                new() { FieldName = "MedicalNumber", Label = "Medical Aid Number", Type = "text", IsRequired = false },
                new() { FieldName = "BloodType", Label = "Blood EventType", Type = "text", IsRequired = true },
                new() { FieldName = "Allergies", Label = "Allergies (e.g. Aspirin, bee stings)", Type = "textarea", IsRequired = false },
                new() { FieldName = "Medication", Label = "Permanent Medication (EventType & Reason)", Type = "textarea", IsRequired = false },
                new() { FieldName = "OtherHealthInfo", Label = "Other health information the school needs to know", Type = "textarea", IsRequired = false }
            }
        },
        new()
        {
            Slug = "popia-consent",
            Category = ConsentMedical,
            Icon = "🔒",
            ConsentCode = "POPIA",
            Title = "POPIA Consent",
            Description = "Consent for processing of personal information in line with the Protection of Personal Information Act.",
            Fields = new()
            {
                new() { FieldName = "POPIAAccepted", Label = "I understand and accept the POPIA policy", Type = "checkbox", IsRequired = true }
            }
        },

        // ==========================================
        // ACTIVITIES & TRANSPORT
        // ==========================================
        new()
        {
            Slug = "transport-indemnity",
            Category = ActivitiesTransport,
            Icon = "🚐",
            ConsentCode = "Transport",
            Title = "Transport Service Indemnity",
            Description = "Permission for your child to travel using the school transport service.",
            Fields = new()
            {
                new() { FieldName = "TransportAccepted", Label = "I give permission for my child to use school transport", Type = "checkbox", IsRequired = true },
                new() { FieldName = "CellFather", Label = "Cell No. Father / Guardian", Type = "text", IsRequired = false },
                new() { FieldName = "CellMother", Label = "Cell No. Mother / Guardian", Type = "text", IsRequired = false }
            }
        },
        new()
        {
            Slug = "excursion-consent",
            Category = ActivitiesTransport,
            Icon = "🚌",
            ConsentCode = "Trip",
            Title = "Excursion Consent",
            Description = "Consent for your child to participate in an upcoming school excursion.",
            Fields = new()
            {
                new() { FieldName = "ExcursionAccepted", Label = "I give permission for my child to attend", Type = "checkbox", IsRequired = true }
            }
        },

        // ==========================================
        // GENERAL ADMIN & MEDIA
        // ==========================================
        new()
        {
            Slug = "media-release",
            Category = GeneralAdmin,
            Icon = "📷",
            ConsentCode = "Media",
            Title = "Pupil Release Form (Media Consent)",
            Description = "Consent for use of photos, videos, and audio.",
            Fields = new()
            {
                new() { FieldName = "MediaConsent", Label = "I consent to photos/videos being used for school marketing", Type = "checkbox", IsRequired = true },
                new() { FieldName = "ParentName", Label = "Printed Name of Parent/Legal Guardian", Type = "text", IsRequired = true },
                new() { FieldName = "ParentAddress", Label = "Address of Parent/Legal Guardian", Type = "textarea", IsRequired = false }
            }
        },
        new()
        {
            Slug = "code-of-conduct",
            Category = GeneralAdmin,
            Icon = "🏛️",
            ConsentCode = "CodeOfConduct",
            Title = "School Policy Acknowledgement",
            Description = "Acknowledge the school's code of conduct and key policies.",
            Fields = new()
            {
                new() { FieldName = "CodeAccepted", Label = "I have read and agree to the Student Code of Conduct and Ethics", Type = "checkbox", IsRequired = true }
            }
        }
    };

    public static ConsentFormDto? Find(string? slug) =>
        string.IsNullOrWhiteSpace(slug)
            ? null
            : All.FirstOrDefault(f => string.Equals(f.Slug, slug, StringComparison.OrdinalIgnoreCase));

    public static ConsentFormDto? ForConsentCode(string? code) =>
        string.IsNullOrWhiteSpace(code)
            ? null
            : All.FirstOrDefault(f => string.Equals(f.ConsentCode, code, StringComparison.OrdinalIgnoreCase));
}