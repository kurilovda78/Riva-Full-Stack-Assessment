using InboxEngine.Constants;
using InboxEngine.Models;
using InboxEngine.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace InboxEngine.Tests.Services;
public class PriorityScoringServiceTests
{
    private readonly Mock<ILogger<PriorityScoringService>> _loggerMock;
    private readonly PriorityScoringService _service;

    public PriorityScoringServiceTests()
    {
        _loggerMock = new Mock<ILogger<PriorityScoringService>>();
        _service = new PriorityScoringService(_loggerMock.Object);
    }

    [Fact]
    public void CalculatePriorityScore_AddsVipBonus_WhenEmailIsVIP()
    {
        // Arrange
        var email = new Email
        {
            IsVIP = true,
            ReceivedAt = DateTime.UtcNow
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        Assert.Equal(Weights.VipBonus, score);
    }

    [Theory]
    [InlineData("Urgent: Server Down")]
    [InlineData("ASAP - Need Response")]
    [InlineData("Error detected in logs")]
    public void CalculatePriorityScore_AddsUrgencyBonus_WhenSubjectContainsUrgencyKeyword(string subject)
    {
        // Arrange
        var email = new Email
        {
            Subject = subject,
            ReceivedAt = DateTime.UtcNow
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        Assert.Equal(Weights.UrgencyBonus, score);
    }

    [Fact]
    public void CalculatePriorityScore_SubtractsSpamPenalty_WhenBodyContainsSpamKeyword()
    {
        // Arrange
        var email = new Email
        {
            Body = "Please unsubscribe me",   // Spam → -20
            Subject = "Urgent: Please read",  // Urgency → +30
            ReceivedAt = DateTime.UtcNow
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        var expected = Weights.UrgencyBonus - Weights.SpamPenalty;

        Assert.Equal(expected, score);
    }

    [Fact]
    public void CalculatePriorityScore_AddsTimeDecayPoints_BasedOnHoursPassed()
    {
        // Arrange
        var email = new Email
        {
            ReceivedAt = DateTime.UtcNow.AddHours(-5)
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        var expected = 5 * Weights.TimeDecayPerHour;

        Assert.Equal(expected, score);
    }

    [Fact]
    public void CalculatePriorityScore_ClampsScoreToMaxScore_WhenExceedingMax()
    {
        // Arrange
        var email = new Email
        {
            IsVIP = true,
            Subject = "Urgent",
            ReceivedAt = DateTime.UtcNow.AddHours(-200)
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        Assert.Equal(IPriorityScoringService.MaxScore, score);
    }

    [Fact]
    public void CalculatePriorityScore_ClampsScoreToMinScore_WhenBelowMin()
    {
        // Arrange
        var email = new Email
        {
            Body = "unsubscribe",
            ReceivedAt = DateTime.UtcNow
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        Assert.Equal(IPriorityScoringService.MinScore, score);
    }

    [Fact]
    public void CalculatePriorityScore_CalculatesCombinedRulesCorrectly()
    {
        // Arrange
        var email = new Email
        {
            IsVIP = true,                             // +VipBonus
            Subject = "Urgent: Check ASAP",           // +UrgencyBonus
            Body = "This is a newsletter",            // -SpamPenalty
            ReceivedAt = DateTime.UtcNow.AddHours(-3) // +3 * TimeDecayPerHour
        };

        var expected =
            Weights.VipBonus +
            Weights.UrgencyBonus +
            (3 * Weights.TimeDecayPerHour) -
            Weights.SpamPenalty;

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        Assert.Equal(expected, score);
    }

    [Fact]
    public void CalculatePriorityScore_DoesNotThrow_WhenSubjectIsNull()
    {
        // Arrange
        var email = new Email
        {
            Subject = null,
            Body = "Hello",
            ReceivedAt = DateTime.UtcNow,
            IsVIP = false
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        Assert.InRange(score, IPriorityScoringService.MinScore, IPriorityScoringService.MaxScore);
    }

    [Fact]
    public void CalculatePriorityScore_DoesNotThrow_WhenBodyIsNull()
    {
        // Arrange
        var email = new Email
        {
            Subject = "Urgent",
            Body = null,
            ReceivedAt = DateTime.UtcNow,
            IsVIP = false
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        Assert.Equal(Weights.UrgencyBonus, score);
    }

    [Fact]
    public void CalculatePriorityScore_DoesNotApplyTimeDecay_WhenReceivedAtIsDefault()
    {
        // Arrange
        var email = new Email
        {
            Subject = "Urgent",
            Body = "Hello",
            ReceivedAt = default,   // Should skip time decay
            IsVIP = false
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        Assert.Equal(Weights.UrgencyBonus, score);
    }

    [Fact]
    public void CalculatePriorityScore_TreatsNullIsVIP_AsNotVIP()
    {
        // Arrange
        var email = new Email
        {
            Subject = "Urgent",
            Body = "Hello",
            ReceivedAt = DateTime.UtcNow,
            IsVIP = null   // Should NOT add VIP bonus
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        Assert.Equal(Weights.UrgencyBonus, score);
    }

    [Fact]
    public void CalculatePriorityScore_AllFieldsNullOrDefault_DoesNotThrow()
    {
        // Arrange
        var email = new Email
        {
            Subject = null,
            Body = null,
            ReceivedAt = default,
            IsVIP = null
        };

        // Act
        var score = _service.CalculatePriorityScore(email);

        // Assert
        Assert.Equal(IPriorityScoringService.MinScore, score);
    }

    [Fact]
    public void LogsError_WhenEmailIsNull()
    {
        // Arrange
        Email? email = null;

        // Act + Assert
        Assert.Throws<ArgumentNullException>(() => _service.CalculatePriorityScore(email));

        VerifyLog(_loggerMock, LogLevel.Error, "Email object is null");
    }

    [Fact]
    public void LogsWarning_WhenSubjectIsNull()
    {
        // Arrange
        var email = new Email
        {
            Subject = null,
            Body = "Hello",
            ReceivedAt = DateTime.UtcNow,
            IsVIP = false
        };

        // Act
        _service.CalculatePriorityScore(email);

        // Assert
        VerifyLog(_loggerMock, LogLevel.Warning, "Subject");
    }

    [Fact]
    public void LogsWarning_WhenBodyIsNull()
    {
        // Arrange
        var email = new Email
        {
            Subject = "Urgent",
            Body = null,
            ReceivedAt = DateTime.UtcNow,
            IsVIP = false
        };

        // Act
        _service.CalculatePriorityScore(email);

        // Assert
        VerifyLog(_loggerMock, LogLevel.Warning, "Body");
    }

    [Fact]
    public void LogsWarning_WhenReceivedAtIsDefault()
    {
        // Arrange
        var email = new Email
        {
            Subject = "Urgent",
            Body = "Hello",
            ReceivedAt = default,
            IsVIP = false
        };

        // Act
        _service.CalculatePriorityScore(email);

        // Assert
        VerifyLog(_loggerMock, LogLevel.Warning, "ReceivedAt");
    }

    [Fact]
    public void LogsWarning_WhenIsVIPIsNull()
    {
        // Arrange
        var email = new Email
        {
            Subject = "Urgent",
            Body = "Hello",
            ReceivedAt = DateTime.UtcNow,
            IsVIP = null
        };

        // Act
        _service.CalculatePriorityScore(email);

        // Assert
        VerifyLog(_loggerMock, LogLevel.Warning, "IsVIP");
    }

    private static void VerifyLog(
        Mock<ILogger<PriorityScoringService>> loggerMock,
        LogLevel level,
        string expectedMessageFragment)
    {
        loggerMock.Verify(
            x => x.Log(
                level,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString().Contains(expectedMessageFragment)),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}