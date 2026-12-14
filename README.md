# Symulacja automatycznego magazynu

Konsolowa symulacja magazynu napisana w C#. Klienci składają zamówienia, roboty je kompletują i rozładowują dostawy, a pracownicy naprawiają roboty i zamawiają towar

## Konfiguracje

| Nr | Nazwa | Roboty kompletujące | Roboty uzupełniające | Pracownicy | Tury |
|---|---|---|---|---|---|
| 1 | Standardowa | 2 | 1 | 1 | 50 |
| 2 | Dużo robotów | 8 | 3 | 1 | 50 |
| 3 | Dużo pracowników | 2 | 1 | 5 | 50 |
| 4 | Własna | 0–20 | 0–20 | 0–8 | 1–500 |

## Zasady symulacji

W każdej turze kolejno: nowe zamówienia, przyjazd dostaw, praca robotów, praca pracowników, raport.

- Na początku są po 25 sztuk: laptopów, monitorów, klawiatur i myszy
- Klienci składają 0–3 zamówienia na turę, po 1–6 sztuk
- Robot traci 10% baterii przy każdej pracy. Poniżej 15% ładuje się (+50%)
- Ryzyko awarii robota wynosi 12%
- Zamówienie jest odrzucane po 3 nieudanych próbach, gdy nie ma dostawy w drodze
- Pracownik naprawia do 2 robotów na turę. Jeśli nie ma napraw, zamawia 15 sztuk produktu, którego jest mniej niż 10. Dostawa trwa 3 tury

## Pliki

| Plik | Zawartość |
|---|---|
| `Program.cs` | menu, pętla symulacji, podsumowanie |
| `Ustawienia.cs` | parametry symulacji |
| `Magazyn.cs` | stany produktów, kolejki zamówień i dostaw |
| `Zlecenie.cs` | zamówienie klienta lub dostawa |
| `Robot.cs` | abstrakcyjna klasa bazowa robotów |
| `RobotKompletujacy.cs` | kompletowanie zamówień |
| `RobotUzupelniajacy.cs` | rozładunek dostaw |
| `Pracownik.cs` | naprawy i zamawianie dostaw |
| `IRaport.cs`, `INaprawa.cs` | interfejsy |
| `StanRobota.cs`, `StatusZlecenia.cs` | typy wyliczeniowe |
| `Narzedzia.cs` | losowanie |

## Elementy programowania obiektowego

Hermetyzacja, dziedziczenie, klasa abstrakcyjna, polimorfizm, interfejsy, konstruktory (`base`, `this`), właściwości, elementy statyczne, typy wyliczeniowe, nadpisywanie `ToString`, wyjątki i kolekcje (`Dictionary`, `List`, `Queue`).














