# Zadanie 3.3 — Katalog na trzech ekranach i plik reguł

Projekt z modułu 3 (Budowa 3: reguły zamiast powtarzania): katalog własnego zbioru w Avalonia (.NET) z trzema ekranami i plikiem `AGENTS.md`.

## Co robi aplikacja

- **Lista** — wczytuje pozycje z `dane/pozycje.txt` i pokazuje je na liście.
- **Szczegóły** — pokazuje tytuł, rok i ocenę wybranej pozycji.
- **Dodaj nową** — formularz dodawania pozycji (zapis do `dane/pozycje.txt`).
- **Policz** (własną ręką) — przycisk na ekranie listy, który po kliknięciu czyta plik i pokazuje liczbę pozycji.

Dane są w formacie `tytuł;rok;ocena`, jeden wpis na linię, plik UTF-8.

## Jak uruchomić

```bash
dotnet run
```

Wymagany .NET SDK (projekt używa `net10.0` / Avalonia 12).

## Zasady projektu (`AGENTS.md`)

Plik `AGENTS.md` jest w głównym folderze repozytorium. Zasady były zbierane na bieżąco, a potem doprecyzowane po sprawdzeniu świeżą sesją.

### Liczby z ćwiczenia (świeża sesja)

- **2** reguły złamane przy pierwszym sprawdzeniu świeżą sesją (drugi ekran, bez powtarzania zasad w wiadomości): (1) „Nie używaj bibliotek” było zbyt ogólne i wymagało doprecyzowania na „bez dodatkowych bibliotek/pakietów NuGet — tylko to, co daje szablon projektu”; (2) „Kod ma być porządny” było nieweryfikowalne i zostało zastąpione konkretną regułą „Krótkie metody: jedna metoda robi jedną rzecz”.
- **0** reguł złamanych przy ostatnim sprawdzeniu, po przepisaniu tych dwóch reguł na konkretne i sprawdzalne.

Drugi i trzeci ekran były budowane w świeżej rozmowie, bez powtarzania zasad w prompcie — polegałem na `AGENTS.md`. Poprawiony `AGENTS.md` ma osobny commit.

## Własną ręką: zdarzenie

Na ekranie listy dodałem ręcznie przycisk **Policz** (`Click="OnCountClick"`) i metodę obsługi w `ListScreen.axaml.cs`, która czyta plik `dane/pozycje.txt` i wypisuje liczbę pozycji do `CountText`. To pokazuje schemat zdarzenie → obsługa (`sender`, `RoutedEventArgs`).

## Dokumentacja edytora: plik reguł (OpenCode)

Pracowałem w **OpenCode** (edytor/agent kodujący).

- **Jak nazywa się plik z zasadami projektu:** `AGENTS.md` (dodatkowo OpenCode ma fallback do `CLAUDE.md`, gdy w katalogu nie ma `AGENTS.md`).
- **Gdzie musi leżeć:** w katalogu, którego dotyczy (np. w głównym folderze repozytorium). OpenCode ładuje globalny plik `~/.config/opencode/AGENTS.md`, a potem każdy `AGENTS.md` od katalogu roboczego w górę do katalogu domowego/projektu; pliki są łączone (nie nadpisywane konfliktowo).
- **Czy czyta `AGENTS.md`:** tak — to natywny format instrukcji projektu w OpenCode.

Źródło: OpenCode Docs, *Rules / Instructions* — https://opencode.ai/docs/rules/  
Data odczytania: 2026-12-08.

**Porównanie z innym narzędziem:** w Claude Code domyślnym plikiem reguł jest `CLAUDE.md` (OpenCode też go obsługuje jako fallback), a inne narzędzia mają własne nazwy/locations. To, że `AGENTS.md` jest otwartym formatem czytanym przez wiele narzędzi, pokazuje sens uczenia się kategorii („plik reguł projektu”) zamiast jednego produktu.

## Struktura

- `AGENTS.md` — zasady projektu
- `dane/pozycje.txt` — dane katalogu
- `MainWindow.*` — okno z `ContentControl` (przełączanie ekranów)
- `ListScreen.*` — ekran listy + przycisk Policz
- `DetailsScreen.*` — ekran szczegółów
- `AddScreen.*` — ekran dodawania
- `PositionEntry.cs`, `PositionStore.cs` — model i odczyt/zapis danych

## Nazwa repozytorium (GitHub)

Sugerowana nazwa: `zadanie-3.3-katalog`.
