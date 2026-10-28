namespace NewtonHouse.ViewModels
{
    /// <summary>
    /// One entry on the Digital Forms page (user manual, Figure 5.7).
    /// ConsentCode links the entry to a row in dbo.ConsentType so it can be
    /// signed online; entries with no ConsentCode are listed but not yet signable.
    /// </summary>
    public class DigitalForm
    {
        public string Slug { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Icon { get; init; } = string.Empty;
        public string Category { get; init; } = string.Empty;
        public string? ConsentCode { get; init; }
    }

    public static class DigitalForms
    {
        public const string ConsentMedical = "Consent & Medical";
        public const string ActivitiesTransport = "Activities & Transport";
        public const string GeneralAdmin = "General Admin";

        // Category order, icon and tint as shown on the Digital Forms screen.
        public static readonly (string Name, string Icon, string Tint)[] Categories =
        {
            (ConsentMedical, "🩺", "nh-tint-1"),
            (ActivitiesTransport, "🚌", "nh-tint-2"),
            (GeneralAdmin, "🏛️", "nh-tint-4")
        };

        // ConsentCode values match dbo.ConsentType.Code (see DBSeeder).
        public static readonly IReadOnlyList<DigitalForm> All = new List<DigitalForm>
        {
            new() { Slug = "aftercare-indemnity", Category = ConsentMedical, Icon = "🛡️", ConsentCode = "Indemnity",
                    Title = "Aftercare Indemnity & Consent",
                    Description = "Required for learners enrolled in the Newton House Aftercare Programme." },
            new() { Slug = "media-consent", Category = ConsentMedical, Icon = "📷", ConsentCode = "Media",
                    Title = "Media Consent",
                    Description = "Permission for school-approved photos and videos to be used in newsletters and social media." },
            new() { Slug = "medical-consent", Category = ConsentMedical, Icon = "🩺", ConsentCode = "Medical",
                    Title = "Medical Consent",
                    Description = "Authorise the school to obtain emergency medical treatment if we cannot reach you in time." },
            new() { Slug = "popia-consent", Category = ConsentMedical, Icon = "🔒",
                    Title = "POPIA Consent",
                    Description = "Consent for processing of personal information in line with the Protection of Personal Information Act." },
            new() { Slug = "excursion-consent", Category = ActivitiesTransport, Icon = "🚌", ConsentCode = "Trip",
                    Title = "Excursion Consent",
                    Description = "Consent for your child to participate in an upcoming school excursion." },
            new() { Slug = "transport-consent", Category = ActivitiesTransport, Icon = "🚐",
                    Title = "Transport Consent",
                    Description = "Consent for your child to use school-arranged transport." },
            new() { Slug = "school-policy-acknowledgement", Category = GeneralAdmin, Icon = "🏛️",
                    Title = "School Policy Acknowledgement",
                    Description = "Acknowledge the school's code of conduct and key policies." }
        };

        public static DigitalForm? Find(string? slug) =>
            string.IsNullOrWhiteSpace(slug)
                ? null
                : All.FirstOrDefault(f => string.Equals(f.Slug, slug, StringComparison.OrdinalIgnoreCase));

        public static DigitalForm? ForConsentCode(string? code) =>
            string.IsNullOrWhiteSpace(code)
                ? null
                : All.FirstOrDefault(f => string.Equals(f.ConsentCode, code, StringComparison.OrdinalIgnoreCase));
    }
}
