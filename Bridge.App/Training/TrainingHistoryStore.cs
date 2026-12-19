using System.Text.Json;
using Microsoft.JSInterop;

namespace Bridge.App.Training;

public interface ITrainingHistoryStore
{
    Task<IReadOnlyList<TrainingAnswer>> LoadAsync();
    Task<IReadOnlyList<TrainingAnswer>> AddAsync(TrainingAnswer answer);
}

public sealed class TrainingHistoryStore : ITrainingHistoryStore
{
    public const string StorageKey = "bridge-training-history-v1";

    private readonly IJSRuntime _js;

    public TrainingHistoryStore(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<IReadOnlyList<TrainingAnswer>> LoadAsync()
    {
        string? json = await _js.InvokeAsync<string?>("bridgeEdit.loadFromStorage", StorageKey);
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            return JsonSerializer.Deserialize<List<TrainingAnswer>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public async Task<IReadOnlyList<TrainingAnswer>> AddAsync(TrainingAnswer answer)
    {
        ArgumentNullException.ThrowIfNull(answer);
        var history = (await LoadAsync()).ToList();
        history.Add(answer);
        string json = JsonSerializer.Serialize(history);
        await _js.InvokeVoidAsync("bridgeEdit.saveToStorage", StorageKey, json);
        return history.AsReadOnly();
    }
}
