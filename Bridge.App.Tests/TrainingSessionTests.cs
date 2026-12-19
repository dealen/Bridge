using Bridge.App.Training;

namespace Bridge.App.Tests;

public sealed class TrainingSessionTests
{
    [Fact]
    public void Session_CorrectAndIncorrectAnswers_TracksScoreAndCompletion()
    {
        var session = new TrainingSession([Exercise("ex1"), Exercise("ex2")]);

        TrainingAnswer correct = session.AnswerCurrent("1♥");
        session.MoveNext();
        TrainingAnswer incorrect = session.AnswerCurrent("Pas");
        session.MoveNext();

        Assert.True(correct.IsCorrect);
        Assert.False(incorrect.IsCorrect);
        Assert.Equal(1, session.Score);
        Assert.Equal(2, session.Answers.Count);
        Assert.True(session.IsCompleted);
        Assert.Null(session.CurrentExercise);
    }

    [Fact]
    public void AnswerCurrent_WhenAlreadyAnswered_Throws()
    {
        var session = new TrainingSession([Exercise()]);
        session.AnswerCurrent("1♥");

        Assert.Throws<InvalidOperationException>(() => session.AnswerCurrent("Pas"));
        Assert.Equal(1, session.Score);
        Assert.Single(session.Answers);
    }

    [Fact]
    public void MoveNext_WithoutAnswer_Throws()
    {
        var session = new TrainingSession([Exercise()]);

        Assert.Throws<InvalidOperationException>(() => session.MoveNext());
        Assert.Equal(0, session.CurrentIndex);
    }

    [Fact]
    public void AnswerCurrent_WithUnknownOption_Throws()
    {
        var session = new TrainingSession([Exercise()]);

        Assert.Throws<ArgumentException>(() => session.AnswerCurrent("2BA"));
        Assert.False(session.HasAnsweredCurrent);
        Assert.Empty(session.Answers);
    }

    [Fact]
    public void Snapshot_Restore_PreservesCurrentQuestionAndScore()
    {
        TrainingExercise[] exercises = [Exercise("ex1"), Exercise("ex2")];
        var session = new TrainingSession(exercises);
        session.AnswerCurrent("1♥");
        session.MoveNext();
        session.AnswerCurrent("Pas");

        var restored = new TrainingSession(exercises, session.CreateSnapshot());

        Assert.Equal(1, restored.CurrentIndex);
        Assert.Equal(1, restored.Score);
        Assert.True(restored.HasAnsweredCurrent);
        Assert.Equal(session.Answers, restored.Answers);
        restored.MoveNext();
        Assert.True(restored.IsCompleted);
    }

    [Fact]
    public void Constructor_WithInconsistentSnapshot_Throws()
    {
        var state = new TrainingSessionState(0, 1, false, []);

        Assert.Throws<InvalidDataException>(() => new TrainingSession([Exercise()], state));
    }

    [Fact]
    public void Restart_ClearsProgress()
    {
        var session = new TrainingSession([Exercise()]);
        session.AnswerCurrent("1♥");
        session.MoveNext();

        session.Restart();

        Assert.Equal(0, session.CurrentIndex);
        Assert.Equal(0, session.Score);
        Assert.False(session.HasAnsweredCurrent);
        Assert.False(session.IsCompleted);
        Assert.Empty(session.Answers);
    }

    internal static TrainingExercise Exercise(string id = "ex1") => new()
    {
        Id = id,
        Title = "Test",
        Instruction = "Wybierz otwarcie",
        Difficulty = "Podstawowy",
        Hand = new Dictionary<Suit, string>
        {
            [Suit.Spades] = "AKQ",
            [Suit.Hearts] = "AKQ",
            [Suit.Diamonds] = "AKQ",
            [Suit.Clubs] = "AKQJ"
        },
        Options = ["Pas", "1♥", "1BA"],
        CorrectAnswer = "1♥",
        Explanation = "Testowe wyjaśnienie"
    };
}
