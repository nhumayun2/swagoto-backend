using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwagotoPortfolio.Api.Data;
using SwagotoPortfolio.Api.Models;

namespace SwagotoPortfolio.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class PortfolioController(PortfolioDbContext db) : ControllerBase
{
    [HttpGet("portfolio")]
    public async Task<ActionResult<PublicPortfolioDto>> GetPublicPortfolio()
    {
        SiteProfile? profile = await db.SiteProfiles.AsNoTracking().FirstOrDefaultAsync();
        if (profile is null) return NotFound();

        List<ProjectDto> projects = (await db.Projects
            .AsNoTracking()
            .Where(p => p.IsPublished)
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.Id)
            .ToListAsync())
            .Select(p => p.ToDto())
            .ToList();

        List<StoryboardActDto> acts = (await db.StoryboardActs
            .AsNoTracking()
            .OrderBy(a => a.SortOrder)
            .ThenBy(a => a.Id)
            .ToListAsync())
            .Select(a => a.ToDto())
            .ToList();

        List<CraftItemDto> crafts = (await db.CraftItems
            .AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Id)
            .ToListAsync())
            .Select(c => c.ToDto())
            .ToList();

        return Ok(new PublicPortfolioDto(profile.ToDto(), projects, acts, crafts));
    }

    [HttpGet("projects")]
    public async Task<ActionResult<List<ProjectDto>>> GetProjects([FromQuery] string? category = null)
    {
        var query = db.Projects.AsNoTracking().Where(p => p.IsPublished);

        if (!string.IsNullOrWhiteSpace(category))
        {
            if (category.Equals("featured", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.IsFeatured);
            }
            else if (!category.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.Category.ToLower() == category.ToLower());
            }
        }

        List<ProjectDto> items = (await query
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.Id)
            .ToListAsync())
            .Select(p => p.ToDto())
            .ToList();

        return Ok(items);
    }

    [HttpGet("projects/{slug}")]
    public async Task<ActionResult<ProjectDto>> GetProjectBySlug(string slug)
    {
        ProjectItem? project = await db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsPublished);

        return project is null ? NotFound() : Ok(project.ToDto());
    }

    [HttpPost("contact")]
    public async Task<ActionResult<ContactMessageDto>> SubmitContact([FromBody] ContactCreateRequest req)
    {
        var msg = new ContactMessage
        {
            Name = req.Name.Trim(),
            Email = req.Email.Trim(),
            ProjectType = req.ProjectType.Trim(),
            Message = req.Message.Trim(),
            IsRead = false,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.ContactMessages.Add(msg);
        await db.SaveChangesAsync();

        return Created($"/api/admin/messages/{msg.Id}", msg.ToDto());
    }
}
