namespace SwagotoPortfolio.Api.Models;

public sealed class AdminUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class SiteProfile
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string RoleHeadline { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string AvailabilityText { get; set; } = string.Empty;
    public string ShowreelTitle { get; set; } = string.Empty;
    public string ShowreelYearRange { get; set; } = string.Empty;
    public string ShowreelRuntime { get; set; } = string.Empty;
    public string ShowreelYoutubeId { get; set; } = string.Empty;
    public string ShowreelThumbnailUrl { get; set; } = string.Empty;
    public string BioHeading { get; set; } = string.Empty;
    public string BioParagraph1 { get; set; } = string.Empty;
    public string BioParagraph2 { get; set; } = string.Empty;
    public string CvUrl { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string YoutubeUrl { get; set; } = string.Empty;
    public string LinkedinUrl { get; set; } = string.Empty;
    public string FacebookUrl { get; set; } = string.Empty;
    public string DiscordUrl { get; set; } = string.Empty;
    public string MarqueeItemsJson { get; set; } = "[]";
    public string MetricsJson { get; set; } = "[]";
    public string BookingHeading { get; set; } = string.Empty;
    public string BookingSubtext { get; set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class ProjectItem
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "Personal";
    public bool IsFeatured { get; set; }
    public bool IsFlagship { get; set; }
    public bool ShowInHero { get; set; }
    public int SortOrder { get; set; }
    public string TypeLabel { get; set; } = string.Empty;
    public string ReleaseDateLabel { get; set; } = string.Empty;
    public string Location { get; set; } = "Dhaka, Bangladesh";
    public string LensMeta { get; set; } = "35MM ANAMORPHIC • f/1.4 • ISO 800";
    public string AccentHex { get; set; } = "#e63946";
    public string AccentRgb { get; set; } = "230, 57, 70";
    public string AtmosphereType { get; set; } = "dust";
    public string ThemeKey { get; set; } = "dhaka";
    public string Summary { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ToolsJson { get; set; } = "[]";
    public string ImagesJson { get; set; } = "[]";
    public string? YoutubeId { get; set; }
    public string? ExternalLink { get; set; }
    public string? ExternalLabel { get; set; }
    public bool IsPublished { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class StoryboardAct
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
    public string ActNumber { get; set; } = "01.";
    public string ShortLabel { get; set; } = "Model";
    public string BadgeText { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ToolsJson { get; set; } = "[]";
    public string IllustrationKey { get; set; } = "modeling";
}

public sealed class CraftItem
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ToolsText { get; set; } = string.Empty;
    public string PreviewImageUrl { get; set; } = string.Empty;
    public string PreviewCaption { get; set; } = string.Empty;
    public string ThemeKey { get; set; } = "dhaka";
}

public sealed class ContactMessage
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ProjectType { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
