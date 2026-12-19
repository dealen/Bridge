using Bridge.App.Training;

namespace Bridge.App.Tests;

public sealed class TrainingExerciseValidatorTests
{
    [Fact]
    public void Validate_ProductionCatalog_ReturnsNoErrors()
    {
        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate(TrainingCatalog.OpeningBids);

        Assert.Empty(errors);
        Assert.NotEmpty(TrainingCatalog.OpeningBids);
    }

    [Fact]
    public void Validate_HandWithDuplicateCard_ReturnsError()
    {
        TrainingExercise original = TrainingSessionTests.Exercise();
        var hand = new Dictionary<Suit, string>(original.Hand) { [Suit.Spades] = "AAK" };
        TrainingExercise exercise = original with { Hand = hand };

        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate([exercise]);

        Assert.Contains(errors, error => error.Contains("duplicate", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_HandWithout13Cards_ReturnsError()
    {
        TrainingExercise original = TrainingSessionTests.Exercise();
        var hand = new Dictionary<Suit, string>(original.Hand) { [Suit.Clubs] = "AKQ" };
        TrainingExercise exercise = original with { Hand = hand };

        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate([exercise]);

        Assert.Contains(errors, error => error.Contains("13", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CorrectAnswerMissingFromOptions_ReturnsError()
    {
        TrainingExercise exercise = TrainingSessionTests.Exercise() with { CorrectAnswer = "2BA" };

        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate([exercise]);

        Assert.Contains(errors, error => error.Contains("correct answer", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_DuplicateExerciseIds_ReturnsError()
    {
        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate(
        [
            TrainingSessionTests.Exercise("same-id"),
            TrainingSessionTests.Exercise("same-id")
        ]);

        Assert.Contains(errors, error => error.Contains("unique", StringComparison.OrdinalIgnoreCase));
    }
}
