namespace Bridge.App.Training;

public sealed class TrainingSession
{
    private readonly IReadOnlyList<TrainingExercise> _exercises;
    private readonly List<TrainingAnswer> _answers;
    private readonly TimeProvider _timeProvider;

    public TrainingSession(
        IReadOnlyList<TrainingExercise> exercises,
        TrainingSessionState? state = null,
        TimeProvider? timeProvider = null)
    {
        ArgumentNullException.ThrowIfNull(exercises);
        _timeProvider = timeProvider ?? TimeProvider.System;
        if (exercises.Count == 0)
            throw new ArgumentException("Training session requires at least one exercise.", nameof(exercises));

        _exercises = exercises;
        _answers = state?.Answers?.ToList() ?? [];
        CurrentIndex = state?.CurrentIndex ?? 0;
        Score = state?.Score ?? 0;
        HasAnsweredCurrent = state?.HasAnsweredCurrent ?? false;

        if (state is not null)
            ValidateRestoredState(state);
    }

    public int CurrentIndex { get; private set; }
    public int Score { get; private set; }
    public bool HasAnsweredCurrent { get; private set; }
    public int ExerciseCount => _exercises.Count;
    public bool IsCompleted => CurrentIndex >= _exercises.Count;
    public TrainingExercise? CurrentExercise => IsCompleted ? null : _exercises[CurrentIndex];
    public IReadOnlyList<TrainingAnswer> Answers => _answers.AsReadOnly();

    public TrainingAnswer AnswerCurrent(string selectedAnswer)
    {
        if (IsCompleted)
            throw new InvalidOperationException("The training session is already completed.");
        if (HasAnsweredCurrent)
            throw new InvalidOperationException("The current exercise has already been answered.");

        TrainingExercise exercise = CurrentExercise!;
        if (string.IsNullOrWhiteSpace(selectedAnswer) || !exercise.Options.Contains(selectedAnswer))
            throw new ArgumentException("Unknown answer option.", nameof(selectedAnswer));

        var answer = new TrainingAnswer(
            exercise.Id,
            selectedAnswer,
            selectedAnswer == exercise.CorrectAnswer)
        {
            CatalogId = exercise.CatalogId,
            Topic = exercise.Topic,
            AnsweredAtUtc = _timeProvider.GetUtcNow()
        };
        _answers.Add(answer);
        HasAnsweredCurrent = true;
        if (answer.IsCorrect)
            Score++;

        return answer;
    }

    public void MoveNext()
    {
        if (IsCompleted)
            throw new InvalidOperationException("The training session is already completed.");
        if (!HasAnsweredCurrent)
            throw new InvalidOperationException("Answer the current exercise before moving next.");

        CurrentIndex++;
        HasAnsweredCurrent = false;
    }

    public void Restart()
    {
        CurrentIndex = 0;
        Score = 0;
        HasAnsweredCurrent = false;
        _answers.Clear();
    }

    public TrainingSessionState CreateSnapshot() => new(
        CurrentIndex,
        Score,
        HasAnsweredCurrent,
        _answers.ToArray())
    {
        CatalogId = _exercises[0].CatalogId,
        ExerciseIds = _exercises.Select(exercise => exercise.Id).ToArray()
    };

    private void ValidateRestoredState(TrainingSessionState state)
    {
        if (state.Answers is null ||
            CurrentIndex < 0 ||
            CurrentIndex > _exercises.Count ||
            Score < 0 ||
            (IsCompleted && HasAnsweredCurrent))
        {
            throw new InvalidDataException("Invalid training session state.");
        }

        int expectedAnswerCount = CurrentIndex + (HasAnsweredCurrent ? 1 : 0);
        if (_answers.Count != expectedAnswerCount || Score != _answers.Count(answer => answer.IsCorrect))
            throw new InvalidDataException("Invalid training session state.");

        if (state.ExerciseIds is { Count: > 0 } &&
            !state.ExerciseIds.SequenceEqual(_exercises.Select(exercise => exercise.Id)))
        {
            throw new InvalidDataException("Training session exercises do not match the snapshot.");
        }

        for (int index = 0; index < _answers.Count; index++)
        {
            if (_answers[index].ExerciseId != _exercises[index].Id)
                throw new InvalidDataException("Training session answers do not match the catalog.");
        }
    }
}
