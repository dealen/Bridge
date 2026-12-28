namespace Bridge.App.Training;

public static partial class TrainingCatalog
{
    private static readonly IReadOnlyList<string> BidOptions = Array.AsReadOnly(new[]
    {
        "Pas", "1♣", "1♦", "1♥", "1♠", "1BA", "2BA", "2♣"
    });

    public static IReadOnlyList<TrainingExercise> OpeningBids { get; } = CreateOpeningBids();

    private static IReadOnlyList<TrainingExercise> CreateOpeningBids()
    {
        var exercises = new List<TrainingExercise>
        {
            Exercise(
                "opening-01",
                "17 PC, układ 4-3-3-3",
                "Podstawowy",
                "AK32", "QJ3", "K32", "A32",
                "1BA",
                "15–17 PC i zrównoważony układ bez pięciokartu to zakres otwarcia 1BA."),
            Exercise(
                "opening-02",
                "9 PC",
                "Podstawowy",
                "KJ32", "Q32", "J32", "Q32",
                "Pas",
                "Ta ręka jest poniżej siły otwarcia w przyjętym uproszczeniu. Wybierz pas."),
            Exercise(
                "opening-03",
                "13 PC i pięć kierów",
                "Podstawowy",
                "K32", "AQJ32", "Q32", "J3",
                "1♥",
                "Masz siłę otwarcia i pięciokart starszy. Otwórz 1♥; układ nie jest zrównoważony na 1BA."),
            Exercise(
                "opening-04",
                "13 PC i pięć pików",
                "Podstawowy",
                "AKJ32", "Q32", "K32", "32",
                "1♠",
                "Pięć pików i 13 PC wystarczają do otwarcia 1♠."),
            Exercise(
                "opening-05",
                "17 PC, pięć pików i kierów",
                "Średni",
                "AKQ32", "AKJ32", "32", "3",
                "1♠",
                "Przy dwóch pięciokartach starszych otwieramy wyższy rangą kolor, czyli 1♠."),
            Exercise(
                "opening-06",
                "20 PC, układ zrównoważony",
                "Średni",
                "AK32", "AK3", "Q32", "KJ3",
                "2BA",
                "20–21 PC i zrównoważony układ to w tym treningu zakres otwarcia 2BA."),
            Exercise(
                "opening-07",
                "23 PC, układ zrównoważony",
                "Średni",
                "AK32", "AK3", "AK3", "Q32",
                "2♣",
                "W uproszczeniu treningowym rękę z 22+ PC otwieramy sztuczną odzywką 2♣."),
            Exercise(
                "opening-08",
                "14 PC i pięć karo",
                "Podstawowy",
                "K32", "Q32", "AKQ32", "32",
                "1♦",
                "Nie masz pięciokartu starszego. Najdłuższy kolor to karo, więc otwórz 1♦."),
            Exercise(
                "opening-09",
                "15 PC i sześć trefli",
                "Średni",
                "Q3", "K3", "J32", "AKQ532",
                "1♣",
                "Układ 2-2-3-6 nie jest zrównoważony. Pokaż najpierw sześć trefli odzywką 1♣."),
            Exercise(
                "opening-10",
                "20 PC i sześć kierów",
                "Średni",
                "K3", "AKQJ32", "AK3", "32",
                "1♥",
                "Duża siła nie zamienia niezrównoważonej ręki w 2BA. Najpierw pokaż sześć kierów."),
            Exercise(
                "opening-11",
                "17 PC i pięć pików",
                "Średni",
                "AKQ32", "K32", "A32", "J3",
                "1♠",
                "1BA wymaga zrównoważonego układu. Z pięciokartem pik otwórz najpierw 1♠."),
            Exercise(
                "opening-12",
                "7 PC",
                "Podstawowy",
                "QJ32", "J32", "K32", "432",
                "Pas",
                "Siedem punktów honorowych to zdecydowanie za mało na otwarcie. Wybierz pas.")
        };

        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate(exercises);
        if (errors.Count > 0)
            throw new InvalidOperationException($"Invalid training catalog: {string.Join("; ", errors)}");

        return exercises.AsReadOnly();
    }

    private static TrainingExercise Exercise(
        string id,
        string title,
        string difficulty,
        string spades,
        string hearts,
        string diamonds,
        string clubs,
        string correctAnswer,
        string explanation) => new()
    {
        Id = id,
        Title = title,
        Instruction = "Wybierz pierwszą odzywkę.",
        Difficulty = difficulty,
        Hand = new Dictionary<Suit, string>
        {
            [Suit.Spades] = spades,
            [Suit.Hearts] = hearts,
            [Suit.Diamonds] = diamonds,
            [Suit.Clubs] = clubs
        },
        Options = BidOptions,
        CorrectAnswer = correctAnswer,
        Explanation = explanation
    };
}
