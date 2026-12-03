using System.Text.Json;
using SwagotoPortfolio.Api.Models;

namespace SwagotoPortfolio.Api.Data;

public static class DtoMapper
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public static T DeserializeOrDefault<T>(string json, T fallback)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOpts) ?? fallback;
        }
        catch
        {
            return fallback;
        }
    }

    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, JsonOpts);

    public static SiteProfileDto ToDto(this SiteProfile p) => new(
        p.FullName,
        p.RoleHeadline,
        p.Tagline,
        p.Location,
        p.AvailabilityText,
        p.ShowreelTitle,
        p.ShowreelYearRange,
        p.ShowreelRuntime,
        p.ShowreelYoutubeId,
        p.ShowreelThumbnailUrl,
        p.BioHeading,
        p.BioParagraph1,
        p.BioParagraph2,
        p.CvUrl,
        p.Email,
        p.Phone,
        p.YoutubeUrl,
        p.LinkedinUrl,
        p.FacebookUrl,
        p.DiscordUrl,
        DeserializeOrDefault(p.MarqueeItemsJson, new List<string>()),
        DeserializeOrDefault(p.MetricsJson, new List<MetricItemDto>()),
        p.BookingHeading,
        p.BookingSubtext,
        p.UpdatedAtUtc
    );

    public static ProjectDto ToDto(this ProjectItem pr) => new(
        pr.Id,
        pr.Slug,
        pr.Title,
        pr.Category,
        pr.IsFeatured,
        pr.IsFlagship,
        pr.ShowInHero,
        pr.SortOrder,
        pr.TypeLabel,
        pr.ReleaseDateLabel,
        pr.Location,
        pr.LensMeta,
        pr.AccentHex,
        pr.AccentRgb,
        pr.AtmosphereType,
        pr.ThemeKey,
        pr.Summary,
        pr.Description,
        DeserializeOrDefault(pr.ToolsJson, new List<string>()),
        DeserializeOrDefault(pr.ImagesJson, new List<string>()),
        pr.YoutubeId,
        pr.ExternalLink,
        pr.ExternalLabel,
        pr.IsPublished,
        pr.CreatedAtUtc,
        pr.UpdatedAtUtc
    );

    public static StoryboardActDto ToDto(this StoryboardAct a) => new(
        a.Id,
        a.SortOrder,
        a.ActNumber,
        a.ShortLabel,
        a.BadgeText,
        a.Title,
        a.Description,
        DeserializeOrDefault(a.ToolsJson, new List<string>()),
        a.IllustrationKey
    );

    public static CraftItemDto ToDto(this CraftItem c) => new(
        c.Id,
        c.SortOrder,
        c.Title,
        c.ToolsText,
        c.PreviewImageUrl,
        c.PreviewCaption,
        c.ThemeKey
    );

    public static ContactMessageDto ToDto(this ContactMessage m) => new(
        m.Id,
        m.Name,
        m.Email,
        m.ProjectType,
        m.Message,
        m.IsRead,
        m.CreatedAtUtc
    );
}
