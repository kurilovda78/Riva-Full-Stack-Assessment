using InboxEngine.Models;

namespace InboxEngine.Services;

/// <summary>
/// Defines the contract for services that calculate a priority score
/// for incoming emails based on urgency, sender importance, timing,
/// and spam indicators.
/// </summary>
public interface IPriorityScoringService
{
    /// <summary>
    /// The minimum allowed priority score for any email.
    /// Implementations must clamp results to this value or higher.
    /// </summary>
    public const int MinScore = 0;

    /// <summary>
    /// The maximum allowed priority score for any email.
    /// Implementations must clamp results to this value or lower.
    /// </summary>
    public const int MaxScore = 100;

    /// <summary>
    /// Calculates a priority score for the specified <see cref="Email"/> instance.
    /// The score reflects how important or time‑sensitive the email is,
    /// based on predefined weighting rules.
    /// </summary>
    /// <param name="email">
    /// The email to evaluate. Must not be null. Individual fields may be null,
    /// in which case the scoring service applies defensive logic.
    /// </param>
    /// <returns>
    /// An integer value representing the computed priority score,
    /// clamped between <c>MinScore</c> and <c>MaxScore</c>.
    /// </returns>
    int CalculatePriorityScore(Email email);
}