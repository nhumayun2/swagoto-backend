using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwagotoPortfolio.Api.Data;
using SwagotoPortfolio.Api.Models;

namespace SwagotoPortfolio.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/admin")]
public sealed partial class AdminController(PortfolioDbContext db, IWebHostEnvironment env) : ControllerBase
{
    private static readonly HashSet<string> AllowedUploadExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif", ".pdf"
    };

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex SlugRegex();

    private static string ToSlug(string raw)
    {
        string lower = raw.Trim().ToLowerInvariant();
        string slug = SlugRegex().Replace(lower, "-").Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? $"film-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}" : slug;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardSummaryDto>> GetDashboard()
    {
        int totalProjects = await db.Projects.CountAsync();
        int publishedProjects = await db.Projects.CountAsync(p => p.IsPublished);
        int featuredProjects = await db.Projects.CountAsync(p => p.IsFeatured);
        int totalMessages = await db.ContactMessages.CountAsync();
        int unreadMessages = await db.ContactMessages.CountAsync(m => !m.IsRead);
        int actsCount = await db.StoryboardActs.CountAsync();
        int craftCount = await db.CraftItems.CountAsync();

        List<ContactMessageDto> recent = (await db.ContactMessages
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedAtUtc)
            .Take(5)
            .ToListAsync())
            .Select(m => m.ToDto())
            .ToList();

        return Ok(new DashboardSummaryDto(
            totalProjects,
            publishedProjects,
            featuredProjects,
            totalMessages,
            unreadMessages,
            actsCount,
            craftCount,
            recent));
    }

    [HttpPut("profile")]
    public async Task<ActionResult<SiteProfileDto>> UpdateProfile([FromBody] SiteProfileDto dto)
    {
        SiteProfile? profile = await db.SiteProfiles.FirstOrDefaultAsync();
        if (profile is null) return NotFound();

        profile.FullName = dto.FullName.Trim();
        profile.RoleHeadline = dto.RoleHeadline.Trim();
        profile.Tagline = dto.Tagline.Trim();
        profile.Location = dto.Location.Trim();
        profile.AvailabilityText = dto.AvailabilityText.Trim();
        profile.ShowreelTitle = dto.ShowreelTitle.Trim();
        profile.ShowreelYearRange = dto.ShowreelYearRange.Trim();
        profile.ShowreelRuntime = dto.ShowreelRuntime.Trim();
        profile.ShowreelYoutubeId = dto.ShowreelYoutubeId.Trim();
        profile.ShowreelThumbnailUrl = dto.ShowreelThumbnailUrl.Trim();
        profile.BioHeading = dto.BioHeading.Trim();
        profile.BioParagraph1 = dto.BioParagraph1.Trim();
        profile.BioParagraph2 = dto.BioParagraph2.Trim();
        profile.CvUrl = dto.CvUrl.Trim();
        profile.Email = dto.Email.Trim();
        profile.Phone = dto.Phone.Trim();
        profile.YoutubeUrl = dto.YoutubeUrl.Trim();
        profile.LinkedinUrl = dto.LinkedinUrl.Trim();
        profile.FacebookUrl = dto.FacebookUrl.Trim();
        profile.DiscordUrl = dto.DiscordUrl.Trim();
        profile.MarqueeItemsJson = DtoMapper.Serialize(dto.MarqueeItems ?? []);
        profile.MetricsJson = DtoMapper.Serialize(dto.Metrics ?? []);
        profile.BookingHeading = dto.BookingHeading.Trim();
        profile.BookingSubtext = dto.BookingSubtext.Trim();
        profile.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(profile.ToDto());
    }

    [HttpGet("projects")]
    public async Task<ActionResult<List<ProjectDto>>> GetAllProjects()
    {
        List<ProjectDto> items = (await db.Projects
            .AsNoTracking()
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.Id)
            .ToListAsync())
            .Select(p => p.ToDto())
            .ToList();

        return Ok(items);
    }

    [HttpPost("projects")]
    public async Task<ActionResult<ProjectDto>> CreateProject([FromBody] ProjectUpsertRequest req)
    {
        string baseSlug = ToSlug(string.IsNullOrWhiteSpace(req.Slug) ? req.Title : req.Slug);
        string slug = baseSlug;
        int suffix = 2;
        while (await db.Projects.AnyAsync(p => p.Slug == slug))
        {
            slug = $"{baseSlug}-{suffix++}";
        }

        var item = new ProjectItem
        {
            Slug = slug,
            Title = req.Title.Trim(),
            Category = req.Category.Trim(),
            IsFeatured = req.IsFeatured,
            IsFlagship = req.IsFlagship,
            ShowInHero = req.ShowInHero,
            SortOrder = req.SortOrder,
            TypeLabel = req.TypeLabel.Trim(),
            ReleaseDateLabel = req.ReleaseDateLabel.Trim(),
            Location = req.Location.Trim(),
            LensMeta = req.LensMeta.Trim(),
            AccentHex = req.AccentHex.Trim(),
            AccentRgb = req.AccentRgb.Trim(),
            AtmosphereType = req.AtmosphereType.Trim(),
            ThemeKey = req.ThemeKey.Trim(),
            Summary = req.Summary.Trim(),
            Description = req.Description.Trim(),
            ToolsJson = DtoMapper.Serialize(req.Tools ?? []),
            ImagesJson = DtoMapper.Serialize(req.Images ?? []),
            YoutubeId = string.IsNullOrWhiteSpace(req.YoutubeId) ? null : req.YoutubeId.Trim(),
            ExternalLink = string.IsNullOrWhiteSpace(req.ExternalLink) ? null : req.ExternalLink.Trim(),
            ExternalLabel = string.IsNullOrWhiteSpace(req.ExternalLabel) ? null : req.ExternalLabel.Trim(),
            IsPublished = req.IsPublished,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        db.Projects.Add(item);
        await db.SaveChangesAsync();
        return Created($"/api/projects/{item.Slug}", item.ToDto());
    }

    [HttpPut("projects/{id:int}")]
    public async Task<ActionResult<ProjectDto>> UpdateProject(int id, [FromBody] ProjectUpsertRequest req)
    {
        ProjectItem? item = await db.Projects.FirstOrDefaultAsync(p => p.Id == id);
        if (item is null) return NotFound();

        string requestedSlug = ToSlug(string.IsNullOrWhiteSpace(req.Slug) ? req.Title : req.Slug);
        if (requestedSlug != item.Slug && await db.Projects.AnyAsync(p => p.Slug == requestedSlug && p.Id != id))
        {
            return Conflict(new { message = $"Slug '{requestedSlug}' is already in use." });
        }

        item.Slug = requestedSlug;
        item.Title = req.Title.Trim();
        item.Category = req.Category.Trim();
        item.IsFeatured = req.IsFeatured;
        item.IsFlagship = req.IsFlagship;
        item.ShowInHero = req.ShowInHero;
        item.SortOrder = req.SortOrder;
        item.TypeLabel = req.TypeLabel.Trim();
        item.ReleaseDateLabel = req.ReleaseDateLabel.Trim();
        item.Location = req.Location.Trim();
        item.LensMeta = req.LensMeta.Trim();
        item.AccentHex = req.AccentHex.Trim();
        item.AccentRgb = req.AccentRgb.Trim();
        item.AtmosphereType = req.AtmosphereType.Trim();
        item.ThemeKey = req.ThemeKey.Trim();
        item.Summary = req.Summary.Trim();
        item.Description = req.Description.Trim();
        item.ToolsJson = DtoMapper.Serialize(req.Tools ?? []);
        item.ImagesJson = DtoMapper.Serialize(req.Images ?? []);
        item.YoutubeId = string.IsNullOrWhiteSpace(req.YoutubeId) ? null : req.YoutubeId.Trim();
        item.ExternalLink = string.IsNullOrWhiteSpace(req.ExternalLink) ? null : req.ExternalLink.Trim();
        item.ExternalLabel = string.IsNullOrWhiteSpace(req.ExternalLabel) ? null : req.ExternalLabel.Trim();
        item.IsPublished = req.IsPublished;
        item.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(item.ToDto());
    }

    [HttpDelete("projects/{id:int}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        ProjectItem? item = await db.Projects.FirstOrDefaultAsync(p => p.Id == id);
        if (item is null) return NotFound();

        db.Projects.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("storyboard")]
    public async Task<ActionResult<List<StoryboardActDto>>> GetStoryboardActs()
    {
        List<StoryboardActDto> items = (await db.StoryboardActs
            .AsNoTracking()
            .OrderBy(a => a.SortOrder)
            .ThenBy(a => a.Id)
            .ToListAsync())
            .Select(a => a.ToDto())
            .ToList();
        return Ok(items);
    }

    [HttpPost("storyboard")]
    public async Task<ActionResult<StoryboardActDto>> CreateStoryboardAct([FromBody] StoryboardActUpsertRequest req)
    {
        var act = new StoryboardAct
        {
            SortOrder = req.SortOrder,
            ActNumber = req.ActNumber.Trim(),
            ShortLabel = req.ShortLabel.Trim(),
            BadgeText = req.BadgeText.Trim(),
            Title = req.Title.Trim(),
            Description = req.Description.Trim(),
            ToolsJson = DtoMapper.Serialize(req.Tools ?? []),
            IllustrationKey = req.IllustrationKey.Trim()
        };
        db.StoryboardActs.Add(act);
        await db.SaveChangesAsync();
        return Ok(act.ToDto());
    }

    [HttpPut("storyboard/{id:int}")]
    public async Task<ActionResult<StoryboardActDto>> UpdateStoryboardAct(int id, [FromBody] StoryboardActUpsertRequest req)
    {
        StoryboardAct? act = await db.StoryboardActs.FirstOrDefaultAsync(a => a.Id == id);
        if (act is null) return NotFound();

        act.SortOrder = req.SortOrder;
        act.ActNumber = req.ActNumber.Trim();
        act.ShortLabel = req.ShortLabel.Trim();
        act.BadgeText = req.BadgeText.Trim();
        act.Title = req.Title.Trim();
        act.Description = req.Description.Trim();
        act.ToolsJson = DtoMapper.Serialize(req.Tools ?? []);
        act.IllustrationKey = req.IllustrationKey.Trim();

        await db.SaveChangesAsync();
        return Ok(act.ToDto());
    }

    [HttpDelete("storyboard/{id:int}")]
    public async Task<IActionResult> DeleteStoryboardAct(int id)
    {
        StoryboardAct? act = await db.StoryboardActs.FirstOrDefaultAsync(a => a.Id == id);
        if (act is null) return NotFound();

        db.StoryboardActs.Remove(act);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("craft")]
    public async Task<ActionResult<List<CraftItemDto>>> GetCraftItems()
    {
        List<CraftItemDto> items = (await db.CraftItems
            .AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Id)
            .ToListAsync())
            .Select(c => c.ToDto())
            .ToList();
        return Ok(items);
    }

    [HttpPost("craft")]
    public async Task<ActionResult<CraftItemDto>> CreateCraftItem([FromBody] CraftItemUpsertRequest req)
    {
        var item = new CraftItem
        {
            SortOrder = req.SortOrder,
            Title = req.Title.Trim(),
            ToolsText = req.ToolsText.Trim(),
            PreviewImageUrl = req.PreviewImageUrl.Trim(),
            PreviewCaption = req.PreviewCaption.Trim(),
            ThemeKey = req.ThemeKey.Trim()
        };
        db.CraftItems.Add(item);
        await db.SaveChangesAsync();
        return Ok(item.ToDto());
    }

    [HttpPut("craft/{id:int}")]
    public async Task<ActionResult<CraftItemDto>> UpdateCraftItem(int id, [FromBody] CraftItemUpsertRequest req)
    {
        CraftItem? item = await db.CraftItems.FirstOrDefaultAsync(c => c.Id == id);
        if (item is null) return NotFound();

        item.SortOrder = req.SortOrder;
        item.Title = req.Title.Trim();
        item.ToolsText = req.ToolsText.Trim();
        item.PreviewImageUrl = req.PreviewImageUrl.Trim();
        item.PreviewCaption = req.PreviewCaption.Trim();
        item.ThemeKey = req.ThemeKey.Trim();

        await db.SaveChangesAsync();
        return Ok(item.ToDto());
    }

    [HttpDelete("craft/{id:int}")]
    public async Task<IActionResult> DeleteCraftItem(int id)
    {
        CraftItem? item = await db.CraftItems.FirstOrDefaultAsync(c => c.Id == id);
        if (item is null) return NotFound();

        db.CraftItems.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("messages")]
    public async Task<ActionResult<List<ContactMessageDto>>> GetMessages()
    {
        List<ContactMessageDto> messages = (await db.ContactMessages
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedAtUtc)
            .ToListAsync())
            .Select(m => m.ToDto())
            .ToList();

        return Ok(messages);
    }

    [HttpPatch("messages/{id:int}/read")]
    public async Task<ActionResult<ContactMessageDto>> ToggleMessageRead(int id, [FromBody] MarkReadRequest req)
    {
        ContactMessage? msg = await db.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
        if (msg is null) return NotFound();

        msg.IsRead = req.IsRead;
        await db.SaveChangesAsync();
        return Ok(msg.ToDto());
    }

    [HttpDelete("messages/{id:int}")]
    public async Task<IActionResult> DeleteMessage(int id)
    {
        ContactMessage? msg = await db.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
        if (msg is null) return NotFound();

        db.ContactMessages.Remove(msg);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("uploads")]
    [RequestSizeLimit(15 * 1024 * 1024)]
    public async Task<ActionResult<object>> UploadMedia([FromForm] IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { message = "No file was uploaded." });
        }

        string ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedUploadExtensions.Contains(ext))
        {
            return BadRequest(new { message = "Only .jpg, .jpeg, .png, .webp, .gif, and .pdf files are supported." });
        }

        string webRoot = string.IsNullOrWhiteSpace(env.WebRootPath)
            ? Path.Combine(env.ContentRootPath, "wwwroot")
            : env.WebRootPath;
        string uploadsDir = Path.Combine(webRoot, "uploads");
        Directory.CreateDirectory(uploadsDir);

        string safeName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        string fullPath = Path.Combine(uploadsDir, safeName);

        await using FileStream stream = System.IO.File.Create(fullPath);
        await file.CopyToAsync(stream);

        return Ok(new { url = $"/uploads/{safeName}" });
    }
}
