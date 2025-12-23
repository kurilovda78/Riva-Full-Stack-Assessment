namespace InboxEngine.Constants;

/// <summary>
/// Provides collections of keyword groups used by the priority‑scoring engine
/// to detect urgency indicators and spam‑related content within emails.
/// </summary>
public static class Keywords
{
    /// <summary>
    /// A list of keywords that indicate an email may require urgent attention.
    /// These are matched against the email subject in a case‑insensitive manner.
    /// </summary>
    public static readonly List<string> UrgencyKeywords = new()
    {
        "urgent",
        "asap",
        "error"
    };

    /// <summary>
    /// A list of keywords commonly associated with spam or low‑priority messages.
    /// These are matched against the email body in a case‑insensitive manner.
    /// </summary>
    public static readonly List<string> SpamKeywords = new()
    {
        "unsubscribe",
        "newsletter"
    };
}
