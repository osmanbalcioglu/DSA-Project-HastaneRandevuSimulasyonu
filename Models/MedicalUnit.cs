namespace HastaneRandevuSimulasyonu.Models
{
    public class MedicalUnitSection
    {
        public string Title { get; init; } = string.Empty;
        public string Text { get; init; } = string.Empty;
    }

    public class MedicalUnit
    {
        public string Name { get; init; } = string.Empty;
        public string Slug { get; init; } = string.Empty;
        public string Tagline { get; init; } = string.Empty;
        public string Summary { get; init; } = string.Empty;
        public List<MedicalUnitSection> Sections { get; init; } = new();
    }
}
