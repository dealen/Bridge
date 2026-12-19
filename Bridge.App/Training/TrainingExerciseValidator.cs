namespace Bridge.App.Training;

public static class TrainingExerciseValidator
{
    private const string ValidRanks = "AKQJT98765432";

    public static IReadOnlyList<string> Validate(IEnumerable<TrainingExercise> exercises)
    {
        ArgumentNullException.ThrowIfNull(exercises);
        var errors = new List<string>();
        var ids = new HashSet<string>(StringComparer.Ordinal);

        foreach (TrainingExercise exercise in exercises)
        {
            if (exercise is null)
            {
                errors.Add("Exercise cannot be null.");
                continue;
            }

            string prefix = string.IsNullOrWhiteSpace(exercise.Id) ? "Exercise" : exercise.Id;
            if (string.IsNullOrWhiteSpace(exercise.Id))
                errors.Add("Exercise id is required.");
            else if (!ids.Add(exercise.Id))
                errors.Add($"Exercise id '{exercise.Id}' must be unique.");

            RequireText(errors, prefix, exercise.Title, "title");
            RequireText(errors, prefix, exercise.Instruction, "instruction");
            RequireText(errors, prefix, exercise.Difficulty, "difficulty");
            RequireText(errors, prefix, exercise.Explanation, "explanation");
            ValidateHand(errors, prefix, exercise.Hand);
            if (exercise.Deal is not null)
                ValidateDeal(errors, prefix, exercise.Deal);
            ValidateAnswers(errors, prefix, exercise);
        }

        return errors;
    }

    private static void RequireText(List<string> errors, string prefix, string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            errors.Add($"{prefix}: {field} is required.");
    }

    private static void ValidateHand(
        List<string> errors,
        string prefix,
        IReadOnlyDictionary<Suit, string>? hand)
    {
        if (hand is null)
        {
            errors.Add($"{prefix}: hand is required.");
            return;
        }

        int cardCount = 0;
        foreach (Suit suit in Enum.GetValues<Suit>())
        {
            if (!hand.TryGetValue(suit, out string? ranks) || ranks is null)
            {
                errors.Add($"{prefix}: missing {suit} in hand.");
                continue;
            }

            var seenRanks = new HashSet<char>();
            foreach (char rank in ranks)
            {
                cardCount++;
                if (!ValidRanks.Contains(rank))
                    errors.Add($"{prefix}: invalid rank '{rank}' in {suit}.");
                if (!seenRanks.Add(rank))
                    errors.Add($"{prefix}: duplicate card '{rank}' in {suit}.");
            }
        }

        if (cardCount != 13)
            errors.Add($"{prefix}: hand must contain 13 cards, found {cardCount}.");
    }

    private static void ValidateDeal(List<string> errors, string prefix, TrainingDeal deal)
    {
        if (deal.Hands is null || deal.Hands.Count != Enum.GetValues<Seat>().Length)
        {
            errors.Add($"{prefix}: deal must contain four hands.");
            return;
        }

        var cards = new HashSet<string>(StringComparer.Ordinal);
        foreach (TrainingHand hand in deal.Hands)
        {
            if (hand is null)
            {
                errors.Add($"{prefix}: hand cannot be null.");
                continue;
            }

            ValidateHand(errors, $"{prefix} {hand.Seat}", hand.Cards);
            if (hand.Cards is null)
                continue;

            foreach ((Suit suit, string ranks) in hand.Cards)
            {
                if (ranks is null)
                    continue;
                foreach (char rank in ranks)
                {
                    if (!cards.Add($"{suit}:{rank}"))
                        errors.Add($"{prefix}: duplicate card '{rank}' in {suit} across the deal.");
                }
            }
        }

        if (deal.Hands.Any(hand => hand is null) ||
            deal.Hands.Select(hand => hand.Seat).Distinct().Count() != Enum.GetValues<Seat>().Length)
        {
            errors.Add($"{prefix}: each seat must appear exactly once.");
        }
        if (cards.Count != 52)
            errors.Add($"{prefix}: deal must contain 52 unique cards, found {cards.Count}.");
    }

    private static void ValidateAnswers(List<string> errors, string prefix, TrainingExercise exercise)
    {
        if (exercise.Options is null || exercise.Options.Count < 2)
        {
            errors.Add($"{prefix}: at least two answer options are required.");
            return;
        }

        if (exercise.Options.Any(string.IsNullOrWhiteSpace))
            errors.Add($"{prefix}: answer options cannot be empty.");
        if (exercise.Options.Distinct(StringComparer.Ordinal).Count() != exercise.Options.Count)
            errors.Add($"{prefix}: answer options must be unique.");
        if (string.IsNullOrWhiteSpace(exercise.CorrectAnswer) ||
            !exercise.Options.Contains(exercise.CorrectAnswer))
        {
            errors.Add($"{prefix}: correct answer must be one of the available options.");
        }
    }
}
