namespace Bridge.App.Training;

public static class TrainingHistoryAnalyzer
{
    private static readonly int[] ReviewIntervalsDays = [0, 1, 3, 7, 14, 30];

    public static IReadOnlyList<TrainingTopicStats> GetTopicStats(IEnumerable<TrainingAnswer> answers)
    {
        ArgumentNullException.ThrowIfNull(answers);

        return answers
            .GroupBy(answer => answer.Topic)
            .Select(group => new TrainingTopicStats(
                group.Key,
                group.Count(),
                group.Count(answer => answer.IsCorrect)))
            .OrderBy(stat => stat.Topic, StringComparer.Ordinal)
            .ToArray();
    }

    public static IReadOnlyList<TrainingExercise> GetDueExercises(
        IEnumerable<TrainingExercise> exercises,
        IEnumerable<TrainingAnswer> answers,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(exercises);
        ArgumentNullException.ThrowIfNull(answers);

        var answersByExercise = answers
            .GroupBy(answer => (answer.CatalogId, answer.ExerciseId))
            .ToDictionary(group => group.Key, group => group.OrderBy(answer => answer.AnsweredAtUtc).ToArray());
        var due = new List<TrainingExercise>();

        foreach (TrainingExercise exercise in exercises)
        {
            if (!answersByExercise.TryGetValue((exercise.CatalogId, exercise.Id), out TrainingAnswer[]? history))
                continue;

            int box = 0;
            DateTimeOffset lastAnsweredAt = DateTimeOffset.UnixEpoch;
            foreach (TrainingAnswer answer in history)
            {
                box = answer.IsCorrect ? Math.Min(box + 1, ReviewIntervalsDays.Length - 1) : 0;
                lastAnsweredAt = answer.AnsweredAtUtc;
            }

            if (lastAnsweredAt.AddDays(ReviewIntervalsDays[box]) <= now)
                due.Add(exercise);
        }

        return due;
    }
}
