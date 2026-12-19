namespace Bridge.App.Training;

public static partial class TrainingCatalog
{
    private const string OpeningAssumptions = "Uproszczony system naturalny: otwarcie w kolor od 12 PC, 1BA = 15–17 PC, 2BA = 20–21 PC, 2♣ = 22+ PC. Otwarcia w kolor wymagają odpowiedniej długości, a 1BA i 2BA zrównoważonego układu.";
    private const string ResponseAssumptions = "Po 1BA partnera (15–17 PC): 2♣ = Stayman, 2♦ = transfer na kiery, 2♥ = transfer na piki. Z ręką inwitacyjną lub silniejszą szukamy końcówki.";
    private const string RebidAssumptions = "Naturalne rebidy: z ręką minimalną powtarzamy pięciokart na poziomie 2. Odzywka 2BA po odpowiedzi partnera pokazuje 18–19 PC i układ zrównoważony.";
    private const string CompetitiveAssumptions = "Prosta licytacja naturalna: wejście w kolor wymaga siły otwarcia i pięciokartu, 1BA = 15–18 PC ze zatrzymaniem. Nowy kolor na poziomie 1 po otwarciu partnera pokazuje około 8+ PC.";

    private static readonly IReadOnlyList<string> ResponseOptions = Array.AsReadOnly(new[]
    {
        "Pas", "2♣", "2♦", "2♥", "2♠", "2BA", "3BA"
    });

    private static readonly IReadOnlyList<string> RebidOptions = Array.AsReadOnly(new[]
    {
        "Pas", "2♣", "2♦", "2♥", "2♠", "2BA", "3♦", "3♥", "3♠"
    });

    private static readonly IReadOnlyList<string> CompetitiveOptions = Array.AsReadOnly(new[]
    {
        "Pas", "1♣", "1♦", "1♥", "1♠", "1BA", "2♣", "2♦", "2♥", "2♠"
    });

    public static IReadOnlyList<TrainingExercise> ResponseBids { get; } = Validated(
        ExtendedExercise("responses", "Odpowiedzi", "response-01", "8 PC i cztery kiery", "Średni",
            "1BA", "K32", "Q532", "J32", "Q32", "2♣",
            "Stayman 2♣ pyta otwierającego o czterokart starszy i pozwala znaleźć ewentualny fit kierowy."),
        ExtendedExercise("responses", "Odpowiedzi", "response-02", "Słaba ręka z pięcioma kierami", "Średni",
            "1BA", "32", "Q5432", "J32", "432", "2♦",
            "2♦ przenosi licytację na kiery. Ze słabą ręką po 2♥ otwierającego wybierzemy pas."),
        ExtendedExercise("responses", "Odpowiedzi", "response-03", "10 PC i pięć pików", "Średni",
            "1BA", "AK432", "32", "Q32", "J32", "2♥",
            "2♥ jest transferem na piki. Otwierający zgłosi 2♠, a my opiszemy dalej siłę naszej ręki."),
        ExtendedExercise("responses", "Odpowiedzi", "response-04", "10 PC bez dłuższego koloru", "Podstawowy",
            "1BA", "K432", "Q32", "K32", "Q32", "3BA",
            "Razem z otwarciem 15–17 PC mamy zwykle wystarczająco siły na końcówkę. Bez fitsu starszego zgłoś 3BA."));

    public static IReadOnlyList<TrainingExercise> Rebids { get; } = Validated(
        ExtendedExercise("rebids", "Rebidy", "rebid-01", "Minimum po odpowiedzi 1♠", "Podstawowy",
            "1♥|Pas|1♠|Pas", "32", "AKQ32", "K32", "Q32", "2♥",
            "Z ręką minimalną i pięciokartem kier powtarzamy kolor na najniższym poziomie: 2♥."),
        ExtendedExercise("rebids", "Rebidy", "rebid-02", "18 PC po odpowiedzi 1♥", "Średni",
            "1♦|Pas|1♥|Pas", "K32", "Q32", "AKQ32", "A3", "2BA",
            "Dodatkowa siła i zrównoważony układ pozwalają opisać rękę odzywką 2BA."),
        ExtendedExercise("rebids", "Rebidy", "rebid-03", "Minimum po odpowiedzi 2♣", "Podstawowy",
            "1♠|Pas|2♣|Pas", "AKQ32", "K32", "Q32", "32", "2♠",
            "Nie mamy dodatkowej siły ani dodatkowej długości. Najprostszy rebid to 2♠."));

    public static IReadOnlyList<TrainingExercise> CompetitiveBids { get; } = Validated(
        ExtendedExercise("competitive", "Licytacja dwustronna", "competitive-01", "Wejście po otwarciu 1♥", "Podstawowy",
            "1♥", "AKQ32", "32", "K32", "Q32", "1♠",
            "Mamy siłę otwarcia i solidny pięciokart pik. Naturalne wejście to 1♠."),
        ExtendedExercise("competitive", "Licytacja dwustronna", "competitive-02", "Słaba ręka po otwarciu 1♠", "Podstawowy",
            "1♠", "Q432", "J32", "K32", "432", "Pas",
            "Bez siły i bez długiego koloru nie ma podstaw do wejścia. Wybierz pas."),
        ExtendedExercise("competitive", "Licytacja dwustronna", "competitive-03", "Odpowiedź po wejściu przeciwnika", "Średni",
            "1♦|1♥", "KQ32", "32", "J32", "Q432", "1♠",
            "Mamy około 8 PC i czterokart pik. Nowy kolor na poziomie 1 pokazuje siłę odpowiedzi."),
        ExtendedExercise("competitive", "Licytacja dwustronna", "competitive-04", "16 PC po otwarciu 1♣", "Średni",
            "1♣", "AK32", "K32", "Q32", "A32", "1BA",
            "Zrównoważone 15–18 PC i zatrzymania w kolorach przeciwników pozwalają zgłosić 1BA."));

    public static IReadOnlyList<TrainingCatalogInfo> All =>
    [
        new("opening", "Otwarcie", "Pierwsza odzywka z własną ręką.", OpeningAssumptions, OpeningBids),
        new("responses", "Odpowiedzi", "Reakcja na otwarcie 1BA partnera.", ResponseAssumptions, ResponseBids),
        new("rebids", "Rebidy", "Druga odzywka otwierającego.", RebidAssumptions, Rebids),
        new("competitive", "Dwustronna", "Wejścia i odpowiedzi po odzywkach przeciwników.", CompetitiveAssumptions, CompetitiveBids),
        new("play", "Rozgrywka i wist", "Prowadzone decyzje na pełnym rozdaniu.", PlayAssumptions, PlayAndLead)
    ];

    public static TrainingCatalogInfo? Get(string id) =>
        All.FirstOrDefault(catalog => catalog.Id == id);

    private static TrainingExercise ExtendedExercise(
        string catalogId,
        string topic,
        string id,
        string title,
        string difficulty,
        string auction,
        string spades,
        string hearts,
        string diamonds,
        string clubs,
        string correctAnswer,
        string explanation) => new()
    {
        Id = id,
        CatalogId = catalogId,
        Topic = topic,
        Title = title,
        Instruction = "Wybierz kolejną odzywkę.",
        Difficulty = difficulty,
        Auction = auction.Split('|'),
        Hand = new Dictionary<Suit, string>
        {
            [Suit.Spades] = spades,
            [Suit.Hearts] = hearts,
            [Suit.Diamonds] = diamonds,
            [Suit.Clubs] = clubs
        },
        Options = catalogId switch
        {
            "responses" => ResponseOptions,
            "rebids" => RebidOptions,
            "competitive" => CompetitiveOptions,
            _ => throw new ArgumentOutOfRangeException(nameof(catalogId))
        },
        CorrectAnswer = correctAnswer,
        Explanation = explanation
    };

    private static IReadOnlyList<TrainingExercise> Validated(params TrainingExercise[] exercises)
    {
        IReadOnlyList<string> errors = TrainingExerciseValidator.Validate(exercises);
        if (errors.Count > 0)
            throw new InvalidOperationException($"Invalid training catalog: {string.Join("; ", errors)}");

        return Array.AsReadOnly(exercises);
    }
}
