namespace InboxEngine.Models;

/// <summary>
/// Represents an email message used by the Smart Inbox priority‑scoring system.
/// This model contains the metadata and content required to calculate a
/// <see cref="PriorityScore"/> based on urgency, sender importance, timing,
/// and spam indicators.
/// </summary>
public class Email
{
    /// <summary>
    /// The email address of the sender. May be null if the sender is unknown.
    /// </summary>
    public string? Sender { get; set; }

    /// <summary>
    /// The subject line of the email. Used to detect urgency keywords.
    /// May be null for malformed or incomplete messages.
    /// </summary>
    public string? Subject { get; set; }

    /// <summary>
    /// The body content of the email. Used to detect spam‑related keywords.
    /// May be null if the message body is missing.
    /// </summary>
    public string? Body { get; set; }

    /// <summary>
    /// The timestamp indicating when the email was received.
    /// If set to <c>default(DateTime)</c>, time‑decay scoring is skipped.
    /// </summary>
    public DateTime ReceivedAt { get; set; }

    /// <summary>
    /// Indicates whether the sender is considered a VIP.
    /// A null value is treated as non‑VIP for scoring purposes.
    /// </summary>
    public bool? IsVIP { get; set; }

    /// <summary>
    /// The computed priority score assigned by the scoring engine.
    /// This value is populated by <c>PriorityScoringService</c>.
    /// </summary>
    public int PriorityScore { get; set; }
}