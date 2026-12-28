using Bridge.App.Training;

namespace Bridge.App.Tests;

public sealed class TrainingExtendedCatalogTests
{
    [Fact]
    public void Validate_AllProductionCatalogs_ReturnsNoErrors()
    {
        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate(
            TrainingCatalog.All.SelectMany(catalog => catalog.Exercises));

        Assert.Empty(errors);
    }

    [Fact]
    public void ExtendedCatalogs_ContainExpectedTopics()
    {
        Assert.Contains(TrainingCatalog.All, catalog => catalog.Id == "responses");
        Assert.Contains(TrainingCatalog.All, catalog => catalog.Id == "rebids");
        Assert.Contains(TrainingCatalog.All, catalog => catalog.Id == "competitive");
    }

    [Fact]
    public void ExtendedBiddingExercises_IncludeAuctionHistory()
    {
        Assert.All(TrainingCatalog.ResponseBids, exercise => Assert.NotEmpty(exercise.Auction));
        Assert.All(TrainingCatalog.Rebids, exercise => Assert.NotEmpty(exercise.Auction));
        Assert.All(TrainingCatalog.CompetitiveBids, exercise => Assert.NotEmpty(exercise.Auction));
    }
}
