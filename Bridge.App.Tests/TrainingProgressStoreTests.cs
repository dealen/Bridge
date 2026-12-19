using Bridge.App.Training;

namespace Bridge.App.Tests;

public sealed class TrainingProgressStoreTests
{
    [Fact]
    public async Task SaveAndLoad_RoundTripsSessionState()
    {
        var js = new FakeJSRuntime();
        var store = new TrainingProgressStore(js);
        var state = new TrainingSessionState(
            1,
            1,
            true,
            [new TrainingAnswer("ex1", "1♥", true)]);

        await store.SaveAsync(state);
        TrainingSessionState? loaded = await store.LoadAsync();

        Assert.NotNull(loaded);
        Assert.Equal(state.CurrentIndex, loaded.CurrentIndex);
        Assert.Equal(state.Score, loaded.Score);
        Assert.Equal(state.HasAnsweredCurrent, loaded.HasAnsweredCurrent);
        Assert.Equal(state.Answers, loaded.Answers);
    }

    [Fact]
    public async Task Load_WithInvalidJson_ReturnsNull()
    {
        var js = new FakeJSRuntime();
        js.SetStoredValue(TrainingProgressStore.StorageKey, "{invalid");
        var store = new TrainingProgressStore(js);

        TrainingSessionState? loaded = await store.LoadAsync();

        Assert.Null(loaded);
    }
}
