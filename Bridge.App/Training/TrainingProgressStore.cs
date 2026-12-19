using System.Text.Json;
using Microsoft.JSInterop;

namespace Bridge.App.Training;

public interface ITrainingProgressStore
{
    Task<TrainingSessionState?> LoadAsync();
    Task SaveAsync(TrainingSessionState state);
}

public sealed class TrainingProgressStore : ITrainingProgressStore
{
    public const string StorageKey = "bridge-training-progress-v1";

    private readonly IJSRuntime _js;

    public TrainingProgressStore(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<TrainingSessionState?> LoadAsync()
    {
        string? json = await _js.InvokeAsync<string?>("bridgeEdit.loadFromStorage", StorageKey);
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            return JsonSerializer.Deserialize<TrainingSessionState>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public async Task SaveAsync(TrainingSessionState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        string json = JsonSerializer.Serialize(state);
        await _js.InvokeVoidAsync("bridgeEdit.saveToStorage", StorageKey, json);
    }
}
