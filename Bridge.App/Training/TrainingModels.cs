namespace Bridge.App.Training;

public enum Suit
{
    Clubs,
    Diamonds,
    Hearts,
    Spades
}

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
}

public sealed record TrainingAnswer(string ExerciseId, string SelectedAnswer, bool IsCorrect);

public sealed record TrainingSessionState(
    int CurrentIndex,
    int Score,
    bool HasAnsweredCurrent,
    IReadOnlyList<TrainingAnswer> Answers);
