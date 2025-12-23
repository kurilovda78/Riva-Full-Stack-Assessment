namespace InboxEngine.Constants;

/// <summary>
/// Defines the scoring weights used by the priority‑scoring engine.
/// These values determine how different email attributes influence
/// the final <c>PriorityScore</c>.
/// </summary>
public static class Weights
{
    /// <summary>
    /// The number of points awarded when an email is marked as VIP.
    /// </summary>
    public const int VipBonus = 50;

    /// <summary>
    /// The number of points awarded when the subject contains
    /// urgency‑related keywords (e.g., “urgent”, “asap”, “error”).
    /// </summary>
    public const int UrgencyBonus = 30;

    /// <summary>
    /// The number of points added for each hour that has passed
    /// since the email was received, representing time‑based priority.
    /// </summary>
    public const int TimeDecayPerHour = 1;

    /// <summary>
    /// The number of points subtracted when the email body contains
    /// spam‑related keywords (e.g., “unsubscribe”, “newsletter”).
    /// </summary>
    public const int SpamPenalty = 20;
}
