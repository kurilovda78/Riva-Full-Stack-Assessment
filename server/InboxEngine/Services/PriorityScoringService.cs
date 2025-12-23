using Microsoft.Extensions.Logging;
using InboxEngine.Constants;
using InboxEngine.Models;

namespace InboxEngine.Services;

/// <summary>
/// Provides logic for calculating a priority score for incoming emails
/// based on VIP status, urgency keywords, time decay, and spam indicators.
/// </summary>
public class PriorityScoringService : IPriorityScoringService
{
    private readonly ILogger<PriorityScoringService> _logger;

    public PriorityScoringService(ILogger<PriorityScoringService> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public int CalculatePriorityScore(Email email)
    {
        if (email == null)
        {
            _logger.LogError("Email object is null. Cannot calculate priority score.");
            throw new ArgumentNullException(nameof(email));
        }

        int score = 0;

        // 1. VIP Status
        if (email.IsVIP == null)
        {
            _logger.LogWarning("Email from {Sender} has null IsVIP value. Treating as non‑VIP.", email.Sender);
        }
        else if (email.IsVIP == true)
        {
            score += Weights.VipBonus;
        }

        // 2. Urgency Keywords
        if (string.IsNullOrWhiteSpace(email.Subject))
        {
            _logger.LogWarning("Email from {Sender} has a null or empty Subject.", email.Sender);
        }
        else if (ContainsAny(email.Subject, Keywords.UrgencyKeywords))
        {
            score += Weights.UrgencyBonus;
        }

        // 3. Time Decay — only apply if ReceivedAt is valid
        if (email.ReceivedAt == default)
        {
            _logger.LogWarning("Email from {Sender} has an invalid ReceivedAt timestamp. Skipping time decay.", email.Sender);
        }
        else
        {
            var hoursPassed = (int)Math.Floor(
                (DateTime.UtcNow - email.ReceivedAt.ToUniversalTime()).TotalHours
            );

            if (hoursPassed > 0)
            {
                score += hoursPassed * Weights.TimeDecayPerHour;
            }
        }

        // 4. Spam Keywords
        if (string.IsNullOrWhiteSpace(email.Body))
        {
            _logger.LogWarning("Email from {Sender} has a null or empty Body.", email.Sender);
        }
        else if (ContainsAny(email.Body, Keywords.SpamKeywords))
        {
            score -= Weights.SpamPenalty;
        }

        // 5. Clamp using interface constants
        score = Math.Clamp(score, IPriorityScoringService.MinScore, IPriorityScoringService.MaxScore);

        email.PriorityScore = score;
        return score;
    }

    private bool ContainsAny(string text, IEnumerable<string> keywords)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;

        foreach (var keyword in keywords)
        {
            if (text.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}