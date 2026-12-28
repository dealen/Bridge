namespace Bridge.App.Training;

public static partial class TrainingCatalog
{
    private const string PlayAssumptions = "Prowadzone scenariusze na pełnym rozdaniu. Przy wiście z sekwensu wybieramy najwyższą kartę, a przy podobnych sekwensach preferujemy najdłuższy kolor. W sygnalizacji wyższa mała karta zachęca do kontynuacji koloru.";

    private static readonly TrainingDeal GuidedDeal = new(
    [
        DealHand(Seat.North, "A32", "Q532", "K32", "A32"),
        DealHand(Seat.East, "QJT", "9876", "T876", "76"),
        DealHand(Seat.South, "K54", "AK4", "A54", "KQ54"),
        DealHand(Seat.West, "9876", "JT", "QJ9", "JT98")
    ]);

    public static IReadOnlyList<TrainingExercise> PlayAndLead { get; } = Validated(
        PlayExercise(
            "play-01",
            "Rozgrywka",
            "3BA — pierwsza lewa",
            "West wistuje ♥J. Jesteś stołem (North). Którą kartę dokładasz?",
            Seat.North,
            "♥2",
            "Nie musisz wydawać ♥Q. Dołóż najmniejszą kartę, a wysoką kartą bijesz później z ręki South.",
            "♥Q", "♥2", "♥3", "♠A"),
        PlayExercise(
            "play-02",
            "Rozgrywka",
            "3BA — finisza pikowa",
            "Wist wygrywasz ♥A. Ze stołu zagrywasz małego pika, a East dołoży małego. Którą kartę kładziesz z ręki South?",
            Seat.South,
            "♠K",
            "East jest przed Tobą. Gdy nie kryje, ♠K wygrywa lewę; gdy kryje, możesz bić ♠A ze stołu.",
            "♠K", "♠5", "♠4", "♥K"),
        PlayExercise(
            "play-03",
            "Rozgrywka",
            "3BA — pewne lewy",
            "Finisza pikowa udała się. Który kolor daje teraz trzy pewne lewy od razu?",
            Seat.South,
            "♣",
            "W klubach North i South mają razem ♣A, ♣K i ♣Q. To trzy pewne lewy bez kolejnej finiszy.",
            "♠", "♥", "♦", "♣"),
        PlayExercise(
            "play-04",
            "Wist",
            "Wist przeciwko 3BA",
            "Jesteś West przeciwko kontraktowi 3BA rozgrywanemu przez South. Którą kartę wistujesz?",
            Seat.West,
            "♣J",
            "♣JT98 to najdłuższy kolor z sekwensem honorów. Zgodnie z założeniem wychodzisz najwyższą kartą: ♣J.",
            "♥J", "♦Q", "♣J", "♠9"),
        PlayExercise(
            "play-05",
            "Wist",
            "Sygnał w kolorze wistu",
            "West zagrał ♣J, a stół dołożył ♣2. Jesteś East. Którą kartę dokładasz, aby zachęcić do kontynuacji klubów?",
            Seat.East,
            "♣7",
            "Z dwóch małych klubów dołóż wyższego ♣7. Taki sygnał zachęca partnera do kontynuacji koloru.",
            "♣7", "♣6", "♦T", "♠Q"));

    private static TrainingHand DealHand(
        Seat seat,
        string spades,
        string hearts,
        string diamonds,
        string clubs) => new(seat, new Dictionary<Suit, string>
    {
        [Suit.Spades] = spades,
        [Suit.Hearts] = hearts,
        [Suit.Diamonds] = diamonds,
        [Suit.Clubs] = clubs
    });

    private static TrainingExercise PlayExercise(
        string id,
        string topic,
        string title,
        string instruction,
        Seat perspective,
        string correctAnswer,
        string explanation,
        params string[] options)
    {
        TrainingHand hand = GuidedDeal.Hands.Single(candidate => candidate.Seat == perspective);
        return new TrainingExercise
        {
            Id = id,
            CatalogId = "play",
            Topic = topic,
            Title = title,
            Instruction = instruction,
            Difficulty = "Średni",
            Hand = hand.Cards,
            Deal = GuidedDeal,
            Options = Array.AsReadOnly(options),
            CorrectAnswer = correctAnswer,
            Explanation = explanation
        };
    }
}
