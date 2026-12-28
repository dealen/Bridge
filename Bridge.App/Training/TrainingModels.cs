using System.Text.Json.Serialization;

namespace Bridge.App.Training;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Suit
{
    Clubs,
    Diamonds,
    Hearts,
    Spades
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Seat
{
    North,
    East,
    South,
    West
}

public sealed record TrainingHand(Seat Seat, IReadOnlyDictionary<Suit, string> Cards);

public sealed record TrainingDeal(IReadOnlyList<TrainingHand> Hands);

public sealed record TrainingExercise
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Instruction { get; init; }
    public required string Difficulty { get; init; }
    public required IReadOnlyDictionary<Suit, string> Hand { get; init; }
    public required IReadOnlyList<string> Options { get; init; }
    public required string CorrectAnswer { get; init; }
    public required string Explanation { get; init; }
    public string CatalogId { get; init; } = "opening";
    public string Topic { get; init; } = "Otwarcie";
    public IReadOnlyList<string> Auction { get; init; } = [];
    public TrainingDeal? Deal { get; init; }
}

public sealed record TrainingAnswer(string ExerciseId, string SelectedAnswer, bool IsCorrect)
{
    public string CatalogId { get; init; } = "opening";
    public string Topic { get; init; } = "Otwarcie";
    public DateTimeOffset AnsweredAtUtc { get; init; } = DateTimeOffset.UnixEpoch;
}

public sealed record TrainingSessionState(
    int CurrentIndex,
    int Score,
    bool HasAnsweredCurrent,
    IReadOnlyList<TrainingAnswer> Answers)
{
    public string CatalogId { get; init; } = "opening";
    public IReadOnlyList<string> ExerciseIds { get; init; } = [];
}

public sealed record TrainingCatalogInfo(
    string Id,
    string Name,
    string Description,
    string Assumptions,
    IReadOnlyList<TrainingExercise> Exercises);

public sealed record TrainingTopicStats(string Topic, int Attempts, int Correct)
{
    public double AccuracyPercent => Attempts == 0 ? 0 : 100d * Correct / Attempts;
}
