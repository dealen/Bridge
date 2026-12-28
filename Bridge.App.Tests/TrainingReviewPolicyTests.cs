using Bridge.App.Training;

namespace Bridge.App.Tests;

public sealed class TrainingReviewPolicyTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void GetTopicStats_GroupsAttemptsAndCalculatesAccuracy()
    {
        TrainingExercise opening = TrainingSessionTests.Exercise("opening") with { Topic = "Otwarcie" };
        TrainingExercise response = TrainingSessionTests.Exercise("response") with { Topic = "Odpowiedzi" };
        var answers = new[]
        {
            Answer(opening, true, Now),
            Answer(opening, false, Now.AddMinutes(1)),
            Answer(response, true, Now.AddMinutes(2))
        };

        IReadOnlyList<TrainingTopicStats> stats = TrainingHistoryAnalyzer.GetTopicStats(answers);

        TrainingTopicStats openingStats = Assert.Single(stats, stat => stat.Topic == "Otwarcie");
        Assert.Equal(2, openingStats.Attempts);
        Assert.Equal(1, openingStats.Correct);
        Assert.Equal(50d, openingStats.AccuracyPercent);
        TrainingTopicStats responseStats = Assert.Single(stats, stat => stat.Topic == "Odpowiedzi");
        Assert.Equal(100d, responseStats.AccuracyPercent);
    }

    [Fact]
    public void GetDueExercises_IncorrectAnswerIsDueImmediately()
    {
        TrainingExercise exercise = TrainingSessionTests.Exercise();

        IReadOnlyList<TrainingExercise> due = TrainingHistoryAnalyzer.GetDueExercises(
            [exercise],
            [Answer(exercise, false, Now)],
            Now);

        Assert.Same(exercise, Assert.Single(due));
    }

    [Fact]
    public void GetDueExercises_CorrectAnswerUsesReviewInterval()
    {
        TrainingExercise exercise = TrainingSessionTests.Exercise();
        var answers = new[] { Answer(exercise, true, Now) };

        Assert.Empty(TrainingHistoryAnalyzer.GetDueExercises([exercise], answers, Now.AddHours(12)));
        Assert.Same(exercise, Assert.Single(
            TrainingHistoryAnalyzer.GetDueExercises([exercise], answers, Now.AddDays(1))));
    }

    [Fact]
    public void GetDueExercises_DoesNotIncludeUnseenExercises()
    {
        TrainingExercise exercise = TrainingSessionTests.Exercise();

        IReadOnlyList<TrainingExercise> due = TrainingHistoryAnalyzer.GetDueExercises(
            [exercise],
            [],
            Now);

        Assert.Empty(due);
    }

    private static TrainingAnswer Answer(
        TrainingExercise exercise,
        bool isCorrect,
        DateTimeOffset answeredAt) => new(exercise.Id, "Pas", isCorrect)
    {
        CatalogId = exercise.CatalogId,
        Topic = exercise.Topic,
        AnsweredAtUtc = answeredAt
    };
}
