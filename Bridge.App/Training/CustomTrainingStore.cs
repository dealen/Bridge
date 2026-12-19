using System.Text.Json;
using Microsoft.JSInterop;

namespace Bridge.App.Training;

public interface ICustomTrainingStore
{
    Task<IReadOnlyList<TrainingExercise>> LoadAsync();
    Task SaveAsync(IReadOnlyList<TrainingExercise> exercises);
}

public sealed class CustomTrainingStore : ICustomTrainingStore
{
    public const string StorageKey = "bridge-training-custom-v1";

    private readonly IJSRuntime _js;

    public CustomTrainingStore(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<IReadOnlyList<TrainingExercise>> LoadAsync()
    {
        string? json = await _js.InvokeAsync<string?>("bridgeEdit.loadFromStorage", StorageKey);
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            return CustomTrainingSerializer.Deserialize(json);
        }
        catch (InvalidDataException)
        {
            return [];
        }
    }

    public async Task SaveAsync(IReadOnlyList<TrainingExercise> exercises)
    {
        string json = CustomTrainingSerializer.Serialize(exercises);
        await _js.InvokeVoidAsync("bridgeEdit.saveToStorage", StorageKey, json);
    }
}

public static class CustomTrainingSerializer
{
    public static string Serialize(IReadOnlyList<TrainingExercise> exercises)
    {
        ArgumentNullException.ThrowIfNull(exercises);
        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate(exercises);
        if (errors.Count > 0)
            throw new InvalidDataException(string.Join("; ", errors));

        return JsonSerializer.Serialize(exercises, new JsonSerializerOptions { WriteIndented = true });
    }

    public static IReadOnlyList<TrainingExercise> Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidDataException("Training set is empty.");

        List<TrainingExercise>? exercises;
        try
        {
            exercises = JsonSerializer.Deserialize<List<TrainingExercise>>(json);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Invalid training set JSON.", ex);
        }

        if (exercises is null)
            throw new InvalidDataException("Training set is empty.");

        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate(exercises);
        if (errors.Count > 0)
            throw new InvalidDataException(string.Join("; ", errors));

        return exercises.AsReadOnly();
    }
}
