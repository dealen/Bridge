using Bridge.App.Training;

namespace Bridge.App.Tests;

public sealed class TrainingDealValidatorTests
{
    [Fact]
    public void Validate_ProductionPlayCatalog_ReturnsNoErrors()
    {
        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate(TrainingCatalog.PlayAndLead);

        Assert.Empty(errors);
        Assert.NotEmpty(TrainingCatalog.PlayAndLead);
    }

    [Fact]
    public void Validate_DealWithDuplicateCard_ReturnsError()
    {
        TrainingExercise exercise = TrainingCatalog.PlayAndLead[0];
        TrainingDeal deal = exercise.Deal!;
        TrainingHand east = deal.Hands.Single(hand => hand.Seat == Seat.East);
        var cards = new Dictionary<Suit, string>(east.Cards) { [Suit.Spades] = "QJA" };
        TrainingHand changedEast = east with { Cards = cards };
        TrainingDeal changedDeal = deal with
        {
            Hands = deal.Hands.Select(hand => hand.Seat == Seat.East ? changedEast : hand).ToArray()
        };

        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate(
            [exercise with { Deal = changedDeal }]);

        Assert.Contains(errors, error => error.Contains("duplicate", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_DealWithWrongCardCount_ReturnsError()
    {
        TrainingExercise exercise = TrainingCatalog.PlayAndLead[0];
        TrainingDeal deal = exercise.Deal!;
        TrainingHand east = deal.Hands.Single(hand => hand.Seat == Seat.East);
        var cards = new Dictionary<Suit, string>(east.Cards) { [Suit.Clubs] = "7" };
        TrainingHand changedEast = east with { Cards = cards };
        TrainingDeal changedDeal = deal with
        {
            Hands = deal.Hands.Select(hand => hand.Seat == Seat.East ? changedEast : hand).ToArray()
        };

        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate(
            [exercise with { Deal = changedDeal }]);

        Assert.Contains(errors, error => error.Contains("13", StringComparison.Ordinal));
    }
}
