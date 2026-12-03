using System.ComponentModel.DataAnnotations;

namespace SwagotoPortfolio.Api.Models;

public sealed record MetricItemDto(string Value, string Label, string AccentColor);

public sealed record SiteProfileDto(
    string FullName,
    string RoleHeadline,
    string Tagline,
    string Location,
    string AvailabilityText,
    string ShowreelTitle,
    string ShowreelYearRange,
    string ShowreelRuntime,
    string ShowreelYoutubeId,
    string ShowreelThumbnailUrl,
    string BioHeading,
    string BioParagraph1,
    string BioParagraph2,
    string CvUrl,
    string Email,
    string Phone,
    string YoutubeUrl,
    string LinkedinUrl,
    string FacebookUrl,
    string DiscordUrl,
    List<string> MarqueeItems,
    List<MetricItemDto> Metrics,
    string BookingHeading,
    string BookingSubtext,
    DateTime UpdatedAtUtc
);

public sealed record ProjectDto(
    int Id,
    string Slug,
    string Title,
    string Category,
    bool IsFeatured,
    bool IsFlagship,
    bool ShowInHero,
    int SortOrder,
    string TypeLabel,
    string ReleaseDateLabel,
    string Location,
    string LensMeta,
    string AccentHex,
    string AccentRgb,
    string AtmosphereType,
    string ThemeKey,
    string Summary,
    string Description,
    List<string> Tools,
    List<string> Images,
    string? YoutubeId,
    string? ExternalLink,
    string? ExternalLabel,
    bool IsPublished,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc
);

public sealed record StoryboardActDto(
    int Id,
    int SortOrder,
    string ActNumber,
    string ShortLabel,
    string BadgeText,
    string Title,
    string Description,
    List<string> Tools,
    string IllustrationKey
);

public sealed record CraftItemDto(
    int Id,
    int SortOrder,
    string Title,
    string ToolsText,
    string PreviewImageUrl,
    string PreviewCaption,
    string ThemeKey
);

public sealed record PublicPortfolioDto(
    SiteProfileDto Profile,
    List<ProjectDto> Projects,
    List<StoryboardActDto> StoryboardActs,
    List<CraftItemDto> CraftItems
);

public sealed class ProjectUpsertRequest
{
    [Required, MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(180)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string Category { get; set; } = "Personal";

    public bool IsFeatured { get; set; }
    public bool IsFlagship { get; set; }
    public bool ShowInHero { get; set; }
    public int SortOrder { get; set; }

    [Required, MaxLength(120)]
    public string TypeLabel { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string ReleaseDateLabel { get; set; } = string.Empty;

    [MaxLength(120)]
    public string Location { get; set; } = "Dhaka, Bangladesh";

    [MaxLength(120)]
    public string LensMeta { get; set; } = "35MM ANAMORPHIC • f/1.4 • ISO 800";

    [MaxLength(20)]
    public string AccentHex { get; set; } = "#e63946";

    [MaxLength(30)]
    public string AccentRgb { get; set; } = "230, 57, 70";

    [MaxLength(30)]
    public string AtmosphereType { get; set; } = "dust";

    [MaxLength(40)]
    public string ThemeKey { get; set; } = "dhaka";

    [Required, MaxLength(400)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public List<string> Tools { get; set; } = [];
    public List<string> Images { get; set; } = [];
    public string? YoutubeId { get; set; }
    public string? ExternalLink { get; set; }
    public string? ExternalLabel { get; set; }
    public bool IsPublished { get; set; } = true;
}

public sealed class StoryboardActUpsertRequest
{
    public int SortOrder { get; set; }

    [Required, MaxLength(16)]
    public string ActNumber { get; set; } = "01.";

    [Required, MaxLength(32)]
    public string ShortLabel { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string BadgeText { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public List<string> Tools { get; set; } = [];

    [MaxLength(40)]
    public string IllustrationKey { get; set; } = "modeling";
}

public sealed class CraftItemUpsertRequest
{
    public int SortOrder { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(240)]
    public string ToolsText { get; set; } = string.Empty;

    [MaxLength(500)]
    public string PreviewImageUrl { get; set; } = string.Empty;

    [MaxLength(200)]
    public string PreviewCaption { get; set; } = string.Empty;

    [MaxLength(40)]
    public string ThemeKey { get; set; } = "dhaka";
}

public sealed class ContactCreateRequest
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string ProjectType { get; set; } = string.Empty;

    [Required, MaxLength(3000)]
    public string Message { get; set; } = string.Empty;
}

public sealed record ContactMessageDto(
    int Id,
    string Name,
    string Email,
    string ProjectType,
    string Message,
    bool IsRead,
    DateTime CreatedAtUtc
);

public sealed class LoginRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public sealed record AdminUserDto(
    int Id,
    string Username,
    string DisplayName,
    string Email,
    DateTime UpdatedAtUtc
);

public sealed record LoginResponse(
    string Token,
    DateTime ExpiresAtUtc,
    AdminUserDto User
);

public sealed class ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;
}

public sealed class MarkReadRequest
{
    public bool IsRead { get; set; }
}

public sealed record DashboardSummaryDto(
    int TotalProjects,
    int PublishedProjects,
    int FeaturedProjects,
    int TotalMessages,
    int UnreadMessages,
    int StoryboardActsCount,
    int CraftItemsCount,
    List<ContactMessageDto> RecentMessages
);
