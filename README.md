# Projekt przedstawia rozwiązanie problemu plecakowego z wykorzystaniem algorytmu zachłannego (greedy) w języku C#. Projekt realizowany w celach laboratorium Platform programistycznych .NET i Java.

## Został zrealizowany w trzech częściach:
- aplikacja konsolowa,
- testy jednostkowe,
- aplikacja GUI (Windows Forms).

## Opis działania:
### Program generuje losową instancję problemu na podstawie:
- liczby przedmiotów (n)
- ziarna losowania (seed)
### Każdy przedmiot posiada:
- wartość (value)
- wagę (weight)
### Algorytm:
1. Sortuje przedmioty malejąco według stosunku value / weight
2. Dodaje je do plecaka, dopóki mieszczą się w pojemności (capacity)

## Struktura projektu 
### Lab2_PPJN (Console App) zawiera logikę:
- Przedmiot – pojedynczy element
- Problem – generator danych + algorytm
- Wynik – wynik rozwiązania
### TestProject (MSTest) zawiera testy jednostkowe:
- poprawność generowania danych
- przypadki brzegowe (brak miejsca / duża pojemność)
- poprawność wyniku dla konkretnej instancji
- kontrola ograniczenia capacity
### WinFormsApp (Windows Forms) aplikacja okienkowa umożliwiająca:
- wprowadzenie danych (n, seed, capacity)
- wygenerowanie instancji
- wyświetlenie wyniku działania algorytmu

## Jak uruchomić
### Konsola:
1. Uruchomić projekt Lab2_PPNJ
2. Podać liczbę przedmiotów, seed oraz capacity
### Testy:
1. Otworzyć Test Explorer
2. Kliknąć Run All
### WinFormsApp (GUI):
1. Ustawić projekt WinFormsApp jako startowy
2. Kliknąć start
3. Wprowadź dane i kliknij Run

## Technologie:
- C#
- .NET 8
- Windows Forms
- MSTest
