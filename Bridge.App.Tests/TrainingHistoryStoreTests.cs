using Bridge.App.Training;

namespace Bridge.App.Tests;

public sealed class TrainingHistoryStoreTests
{
    [Fact]
    public async Task AddAndLoad_PreservesAnswerMetadata()
    {
        var js = new FakeJSRuntime();
        var store = new TrainingHistoryStore(js);
        var answer = new TrainingAnswer("opening-01", "1BA", true)
        {
            CatalogId = "opening",
            Topic = "Otwarcie",
            AnsweredAtUtc = new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero)
        };

        await store.AddAsync(answer);
        IReadOnlyList<TrainingAnswer> loaded = await store.LoadAsync();

        TrainingAnswer saved = Assert.Single(loaded);
        Assert.Equal(answer, saved);
    }

    [Fact]
    public async Task Load_WithInvalidJson_ReturnsEmptyHistory()
    {
        var js = new FakeJSRuntime();
        js.SetStoredValue(TrainingHistoryStore.StorageKey, "{invalid");
        var store = new TrainingHistoryStore(js);

        IReadOnlyList<TrainingAnswer> loaded = await store.LoadAsync();

        Assert.Empty(loaded);
    }
}
