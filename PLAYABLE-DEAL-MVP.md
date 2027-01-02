# MVP: pierwsze rozdanie przeciwko trzem botom

## 1. Cel produktu

Zbudować pierwszy, w pełni grywalny fragment Bridge, w którym początkujący użytkownik może nauczyć się podstaw rozgrywki bez znajomości licytacji i bez pomocy drugiej osoby.

Użytkownik zajmuje jedno miejsce przy stole. Komputer obsługuje pozostałe trzy miejsca. Pierwsza wersja nie wymaga AI, konta, backendu ani znajomości systemu Ani.

**Decyzja produktowa:** najpierw nauka gry kartami przy ustalonym kontrakcie. Licytacja będzie kolejnym etapem, a nie warunkiem uruchomienia pierwszego rozdania.

## 2. Zakres MVP

### W zakresie

- Jedno deterministyczne, ręcznie przygotowane rozdanie.
- Użytkownik gra jako **West**, w obronie przeciwko kontraktowi **3BA rozgrywanemu przez South**.
- Komputer obsługuje **North, East i South**.
- North jest dziadkiem, a South rozgrywającym. Zgodnie z zasadami brydża strona rozgrywająca steruje kartami obu tych rąk; użytkownik steruje wyłącznie własną ręką West.
- Użytkownik wykonuje pierwszy wist. Po wiście odkrywany jest dziadek North.
- Pełne 13 lew z egzekwowaniem legalnych ruchów.
- Podstawowe podpowiedzi i wyjaśnienia w języku polskim.
- Cofanie do poprzedniej decyzji użytkownika w trybie nauki.
- Restart tego samego rozdania.
- Wynik końcowy: liczba lew stron oraz informacja, czy 3BA zostało zrealizowane.
- Interfejs mobilny i obsługa klawiatury dla podstawowych akcji.

### Poza zakresem MVP

- Licytacja i wybór kontraktu.
- Losowe rozdania i różne poziomy trudności.
- Gra online, konta i synchronizacja.
- Zaawansowana punktacja brydżowa.
- Konwencje, kontra, rekontr i gry atutowe.
- Silny lub optymalny przeciwnik AI.
- Edytor systemów licytacyjnych i powiązanie z drzewami systemów.
- Zapisywanie kariery i statystyk między sesjami.

## 3. Pierwsze rozdanie do zaimplementowania

Można wykorzystać istniejący `GuidedDeal` z `Bridge.App/Training/TrainingCatalogs.Play.cs`, wydzielając go do wspólnego katalogu rozdań bez zmiany obecnych ćwiczeń.

Poniższa tabela jest specyfikacją dla implementacji i testów. Interfejs nie może pokazywać wszystkich rąk użytkownikowi.

| Miejsce | ♠ Piki | ♥ Kiery | ♦ Kara | ♣ Trefle | Rola w pierwszym rozdaniu |
|---|---|---|---|---|---|
| North | A 3 2 | Q 5 3 2 | K 3 2 | A 3 2 | Dziadek, bot strony rozgrywającej |
| East | Q J 10 | 9 8 7 6 | 10 8 7 6 | 7 6 | Partner użytkownika, bot obrońca |
| South | K 5 4 | A K 4 | A 5 4 | K Q 5 4 | Rozgrywający, bot |
| West | 9 8 7 6 | J 10 | Q J 9 | J 10 9 8 | Użytkownik, obrońca |

`10` w tabeli odpowiada oznaczeniu `T` używanemu w obecnych danych treningowych.

### Scenariusz startowy

- Kontrakt: **3BA**, czyli 9 lew dla strony North–South.
- Rozgrywający: **South**.
- Dziadek: **North**.
- Pierwszy wist: **West — użytkownik**.
- Sugerowany przez lekcję wist: **♣J**, zgodnie z uproszczonym założeniem obecnego katalogu treningowego. Użytkownik może jednak zagrać dowolną legalną kartę.
- Cel użytkownika i bota East: zdobyć wspólnie co najmniej **5 lew**, aby obłożyć kontrakt.
- Po zakończeniu 13 lew aplikacja pokazuje wynik, np. „Rozgrywający wziął 8 lew — 3BA bez jednej” albo „Rozgrywający wziął 9 lew — kontrakt zrealizowany”.

### Dlaczego użytkownik zaczyna jako obrońca

To pozwala zachować zasadę „jedno miejsce użytkownika, trzy miejsca komputerowe”. Gdyby początkujący od razu był rozgrywającym South, musiałby jednocześnie podejmować decyzje za dziadka North, co byłoby dodatkowym obciążeniem i wyjątkiem od prostego modelu gry.

## 4. Przepływ użytkownika

1. Użytkownik otwiera `/gra` i widzi krótkie wyjaśnienie: kontrakt, swoją rolę oraz cel obrony.
2. Klika **„Zagraj pierwsze rozdanie”**.
3. Widzi własnych 13 kart, aktualną lewę, numer lewy i liczbę lew zdobytych przez każdą stronę.
4. Wykonuje wist. Aplikacja odkrywa dziadka i kolejno wykonuje ruchy botów.
5. Przy każdej swojej turze użytkownik widzi, które karty są legalne. Kliknięcie karty wykonuje ruch.
6. Panel **„Nauczyciel”** wyjaśnia bieżącą sytuację prostym językiem, np.:
   - „Musisz dołożyć do koloru wistu. Masz jeszcze trefle.”,
   - „Nie masz już kierów, więc możesz zrzucić dowolną kartę.”,
   - „Twoja karta była najwyższa w kolorze wistu, więc wygrywasz lewę.”
7. Użytkownik może użyć **„Podpowiedź”**, **„Cofnij”** i **„Od nowa”**.
8. Po 13 lewach pojawia się podsumowanie i przycisk **„Zagraj ponownie”**.

Podpowiedź nie może ujawniać ukrytych rąk ani przedstawiać się jako optymalna analiza. W MVP wystarczy regułowa sugestia, np. dołożenie najniższej karty, gdy partner wygrywa lewę.

## 5. Zasady, które musi egzekwować silnik

- Talia zawiera 52 unikalne karty; każde miejsce ma dokładnie 13 kart.
- Kolejność gry jest zgodna z kierunkiem North → East → South → West → North.
- Gracz musi dołożyć do koloru wistu, jeśli ma jeszcze kartę w tym kolorze.
- Gracz bez kart w kolorze wistu może zagrać dowolną pozostałą kartę.
- W kontrakcie bez atu lewę wygrywa najwyższa karta w kolorze wistu.
- Zwycięzca lewy rozpoczyna następną lewę.
- Po czwartej karcie lewa jest zamykana automatycznie, a stan przechodzi do kolejnej lewy.
- Rozdanie kończy się po 13 lewach; nie można zagrać karty po zakończeniu.
- Dziadek jest ukryty przed pierwszym wistem i odkrywany po jego wykonaniu.
- Boty i podpowiedzi otrzymują tylko informacje, które są legalnie dostępne dla danej strony; nie mogą „podglądać” pozostałych ukrytych rąk.
- Cofnięcie przywraca cały stan do poprzedniej tury użytkownika, łącznie z ruchami botów wykonanych po tej turze.

## 6. Zachowanie botów w MVP

Boty mają być przewidywalne, legalne i deterministyczne. Nie muszą grać optymalnie.

### Wspólne zasady

- Bot zawsze wybiera kartę z listy zwróconej przez silnik jako legalną.
- Decyzja bota zależy wyłącznie od jego ręki, odkrytego dziadka, dotychczasowych kart i bieżącej lewy.
- Ta sama sytuacja i ten sam stan dają zawsze ten sam ruch; ułatwia to testy i naukę.
- Opóźnienie ruchu jest wyłącznie elementem interfejsu, a nie logiki silnika.

### East — partner użytkownika

- Przy dokładaniu do koloru: jeśli partner wygrywa lewę, dołóż najniższą legalną kartę; w przeciwnym razie spróbuj wygrać najniższą wygrywającą kartą, a gdy to niemożliwe — dołóż najniższą.
- Przy rozpoczynaniu lewy: wybierz najniższą kartę z najdłuższego pozostałego koloru.

### South i North — strona rozgrywająca

- South podejmuje decyzje za własną rękę i za odkrytego dziadka North.
- Jeśli strona rozgrywająca aktualnie wygrywa lewę, dołóż najniższą legalną kartę.
- Jeśli przeciwnik aktualnie wygrywa, zagraj najniższą kartę, która przejmuje lewę; jeśli nie ma takiej karty, dołóż najniższą legalną.
- Przy rozpoczynaniu lewy rozgrywający wybiera najwyższą kartę z najdłuższego pozostałego koloru, aby próbować zrealizować kontrakt.

Te heurystyki są celowo proste. Ich jakość można poprawiać później bez zmiany zasad gry i interfejsu.

## 7. Proponowana struktura implementacji

Nie rozbudowywać `TrainingSession`, który obsługuje quizy jednokrotnego wyboru. Gra ciągła potrzebuje własnego stanu i maszyny stanów.

```text
Bridge.App/
├── Cards/                         # Wspólne typy Suit, Seat, Rank i Card
├── Play/
│   ├── PlayDealCatalog.cs         # Pierwsze ustalone rozdanie
│   ├── PlayDealValidator.cs       # 52 karty, 13 kart na rękę, poprawny kontrakt
│   ├── PlayState.cs               # Ręce, tura, lewa, historia i wynik
│   ├── PlayEngine.cs              # Legalne ruchy, lewy, wynik, snapshoty
│   ├── SimpleBot.cs               # Deterministyczne decyzje botów
│   ├── PlayHintService.cs         # Podpowiedzi bez ujawniania ukrytych kart
│   ├── PlayPage.razor             # Route /gra i sterowanie rozdaniem
│   ├── PlayTable.razor            # Interaktywny stół i karty
│   ├── CoachPanel.razor           # Komunikaty nauczyciela
│   └── PlayPage.razor.css
└── wwwroot/css/app.css            # Tylko wspólne style, jeśli są potrzebne

Bridge.App.Tests/
├── PlayDealValidatorTests.cs
├── PlayEngineTests.cs
├── SimpleBotTests.cs
└── PlayHintServiceTests.cs
```

Dodatkowe zmiany przy implementacji:

- Wydzielić wspólne typy kart z obecnych modeli treningowych bez zmiany zachowania istniejących ćwiczeń.
- Zarejestrować usługi gry w `Bridge.App/Program.cs`.
- Dodać link **„Zagraj z komputerem”** w `Bridge.App/Layout/NavMenu.razor`.
- Nie używać obecnego `DealView` jako stołu gry: pokazuje on wszystkie ręce i służy do statycznych ćwiczeń. Można natomiast ponownie wykorzystać sposób prezentacji kolorów z `HandView`.
- Ponieważ `Bridge.App.Tests.csproj` linkuje pliki źródłowe bezpośrednio, dodać nowe czyste pliki C# do tej listy.
- Po dodaniu route `/gra` zaktualizować README i listę route w `.github/workflows/ci.yml`, jeśli direct entry page ma być generowany tak jak dla `/trening`.

## 8. Etapy realizacji

### Etap 1 — Model i walidacja rozdania

- Wspólne typy kart i kolorów.
- Wczytanie pierwszego rozdania.
- Walidacja unikalności kart, liczby kart i ról przy stole.
- Testy danych wejściowych.

**Gotowe, gdy:** błędne rozdanie nie może uruchomić gry, a pierwsze rozdanie przechodzi walidację.

### Etap 2 — Silnik rozgrywki

- Legalne karty, kolejność tur, dokładanie do koloru.
- Rozstrzyganie lew bez atu i wybór następnego wistującego.
- Liczenie 13 lew i wyniku kontraktu 3BA.
- Snapshot do cofania i restartu.

**Gotowe, gdy:** test może rozegrać całe rozdanie bez UI i bez naruszenia zasad.

### Etap 3 — Boty i nauczyciel

- Deterministyczne boty dla East oraz strony South–North.
- Filtrowanie informacji dostępnych dla bota.
- Podpowiedzi oparte na legalnych kartach i widocznym stanie.
- Testy pełnych rozdań wykonywanych wyłącznie przez boty.

**Gotowe, gdy:** każdy ruch bota jest legalny, a kolejne uruchomienia dają identyczny przebieg.

### Etap 4 — Interfejs `/gra`

- Stół, ręka użytkownika, aktualna lewa i liczniki.
- Odkrywanie dziadka po wiście.
- Przyciski podpowiedzi, cofania i restartu.
- Komunikaty końcowe i podstawowa dostępność.

**Gotowe, gdy:** użytkownik może samodzielnie rozegrać wszystkie 13 lew na telefonie i komputerze.

### Etap 5 — Dokumentacja i weryfikacja

- Krótka instrukcja w README.
- Route w CI/GitHub Pages, jeśli wymagany.
- Pełny build, testy i ręczny smoke test.

## 9. Testy i kryteria akceptacji

### Testy automatyczne

- Każda karta występuje dokładnie raz, a każda ręka ma 13 kart.
- Gracz z kartą w kolorze wistu nie może zagrać innego koloru.
- Gracz bez koloru wistu może zagrać dowolną kartę.
- Najwyższa karta koloru wistu wygrywa lewę w 3BA.
- Zwycięzca lewy rozpoczyna następną.
- Po 13 lewach gra kończy się i blokuje kolejne ruchy.
- 9 lub więcej lew rozgrywającego oznacza realizację 3BA; 8 lub mniej oznacza obłożenie.
- Cofnięcie i restart przywracają poprawny stan.
- Bot nigdy nie wybiera karty spoza legalnych ruchów.
- Bot nie otrzymuje ukrytych rąk przeciwników.
- Podpowiedź nie ujawnia ukrytych informacji.
- Pełne rozdanie bot kontra bot kończy się deterministycznie.

### Polecenia weryfikacyjne

```bash
dotnet restore Bridge.slnx
dotnet build Bridge.slnx --no-restore --configuration Release
dotnet test Bridge.slnx --no-build --configuration Release
```

### Ręczny smoke test

1. Otwórz `/gra` i rozpocznij rozdanie.
2. Sprawdź, że przed wistem widać tylko rękę West, a po wiście odkryty zostaje North.
3. Spróbuj zagrywać nielegalne karty — interfejs nie może na to pozwolić.
4. Rozegraj wszystkie 13 lew z pomocą podpowiedzi.
5. Cofnij jedną decyzję i sprawdź, czy cofnięte są również ruchy botów po niej.
6. Uruchom restart i potwierdź identyczny stan początkowy.
7. Sprawdź widok mobilny, kontrast kolorów oraz obsługę klawiatury.

## 10. Definicja ukończenia MVP

MVP jest gotowe, gdy początkujący użytkownik może bez zewnętrznego wyjaśnienia:

- zrozumieć swój cel i rolę przy stole,
- wykonać legalny wist i kolejne zagrania,
- zobaczyć, kto wygrał każdą lewę,
- poprosić o prostą podpowiedź,
- cofnąć błąd w trybie nauki,
- dokończyć rozdanie przeciwko komputerowi,
- zobaczyć zrozumiały wynik i zagrać ponownie.

Warunkiem technicznym jest przejście wszystkich testów oraz build Release bez nowych błędów. Dopiero po spełnieniu tych kryteriów kolejnym etapem powinna być prosta licytacja z udziałem użytkownika i botów.
