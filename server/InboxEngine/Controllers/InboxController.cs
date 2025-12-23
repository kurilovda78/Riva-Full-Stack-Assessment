using Microsoft.AspNetCore.Mvc;
using InboxEngine.Models;
using InboxEngine.Services;

namespace InboxEngine.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InboxController : ControllerBase
{
    private readonly IPriorityScoringService _scoringService;
    private readonly ILogger<InboxController> _logger;

    public InboxController(IPriorityScoringService scoringService, ILogger<InboxController> logger)
    {
        _scoringService = scoringService;
        _logger = logger;
    }

    [HttpPost("sort")]
    public IActionResult SortEmails([FromBody] List<Email> emails)
    {
        // 1. Validate input
        if (emails == null || emails.Count == 0)
        {
            _logger.LogWarning("SortEmails called with null or empty email list.");
            return BadRequest("Email list cannot be null or empty.");
        }

        // 2. Calculate priority score for each email
        foreach (var email in emails)
        {
            email.PriorityScore = _scoringService.CalculatePriorityScore(email);
        }

        // 3. Sort by PriorityScore (descending)
        var sortedEmails = emails
            .OrderByDescending(e => e.PriorityScore)
            .ToList();

        // 4. Return sorted list
        return Ok(sortedEmails);
    }
}
