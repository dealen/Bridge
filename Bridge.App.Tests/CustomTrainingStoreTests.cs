using Bridge.App.Training;

namespace Bridge.App.Tests;

public sealed class CustomTrainingStoreTests
{
    [Fact]
    public async Task SaveAndLoad_RoundTripsCustomExercises()
    {
        var js = new FakeJSRuntime();
        var store = new CustomTrainingStore(js);
        TrainingExercise exercise = CustomExercise();

        await store.SaveAsync([exercise]);
        IReadOnlyList<TrainingExercise> loaded = await store.LoadAsync();

        TrainingExercise saved = Assert.Single(loaded);
        Assert.Equal(exercise.Id, saved.Id);
        Assert.Equal(exercise.Topic, saved.Topic);
        Assert.Equal(exercise.Auction, saved.Auction);
        AssertHandEqual(exercise, saved);
    }

    [Fact]
    public void Serializer_RoundTripsSharedExercise()
    {
        TrainingExercise exercise = CustomExercise();

        string json = CustomTrainingSerializer.Serialize([exercise]);
        TrainingExercise loaded = Assert.Single(CustomTrainingSerializer.Deserialize(json));

        Assert.Equal(exercise.Id, loaded.Id);
        Assert.Equal(exercise.CorrectAnswer, loaded.CorrectAnswer);
        Assert.Equal(exercise.Explanation, loaded.Explanation);
        AssertHandEqual(exercise, loaded);
    }

    [Fact]
    public void Serializer_RejectsInvalidExercise()
    {
        TrainingExercise exercise = CustomExercise() with { CorrectAnswer = "2BA" };

        Assert.Throws<InvalidDataException>(() => CustomTrainingSerializer.Serialize([exercise]));
    }

    [Fact]
    public void Serializer_RejectsMalformedJson()
    {
        Assert.Throws<InvalidDataException>(() => CustomTrainingSerializer.Deserialize("{invalid"));
    }

    private static void AssertHandEqual(TrainingExercise expected, TrainingExercise actual)
    {
        Assert.Equal(expected.Hand.Count, actual.Hand.Count);
        Assert.All(expected.Hand, pair => Assert.Equal(pair.Value, actual.Hand[pair.Key]));
    }

    private static TrainingExercise CustomExercise() => TrainingSessionTests.Exercise("custom-01") with
    {
        CatalogId = "custom",
        Topic = "Moje zadania",
        Auction = ["1♥", "Pas"]
    };
}
