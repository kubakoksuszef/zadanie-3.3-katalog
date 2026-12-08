# Katalog — zasady projektu

- Interfejs po polsku, nazwy plików, klas, metod i zmiennych po angielsku.
- Jeden ekran to jeden plik `.axaml` i jeden plik `.axaml.cs` (bez łączenia ekranów w jednym pliku).
- Bez dodatkowych bibliotek/pakietów NuGet — tylko to, co daje szablon projektu.
- Dane wczytujemy i zapisujemy wyłącznie do pliku `dane/pozycje.txt`, format `tytuł;rok;ocena` (UTF-8).
- Nie zmieniaj plików, o które nie było prośby.
- Krótkie metody: jedna metoda robi jedną rzecz.
- Przełączanie ekranów: jedno okno, podmiana zawartości (`ContentControl`) w kodzie.
