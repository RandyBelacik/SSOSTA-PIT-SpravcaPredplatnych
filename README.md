<div align="center">

# 💳 Správca predplatných

**Prehľad o tom, za čo, koľko, kedy a čím platíte.**

Desktopová aplikácia vo Windows Forms, ktorá stráži všetky predplatné na jednom mieste –
spočíta mesačné a ročné výdavky a pripomenie platby skôr, ako prídu.

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2011-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)

![Ukážka aplikácie](docs/screenshot.png)

</div>

---

## 🤔 Prečo táto aplikácia?

Netflix, Spotify, posilňovňa, cloud, hry… Predplatné sa ľahko nazbierajú a ešte ľahšie sa na ne zabudne.
Každé sa platí inokedy, inou kartou a raz mesačne, inokedy ročne. Výsledok? Nikto presne nevie, koľko ho to
naozaj stojí, a platba za službu, ktorú už nepoužíva, ho prekvapí na výpise z účtu.

Správca predplatných tento problém rieši – stačí raz zadať predplatné a aplikácia sa postará o zvyšok.

## ✨ Funkcie

| | Funkcia | Popis |
|---|---|---|
| ➕ | **Správa predplatných** | pridanie, úprava a vymazanie (aj klávesom <kbd>Delete</kbd>) |
| 💰 | **Súčty výdavkov** | ceny sa prepočítajú na mesiac, takže sa dajú sčítať mesačné, štvrťročné aj ročné predplatné |
| 💳 | **Platobná metóda** | pri každom predplatnom je jasné, či sa platí kartou, cez Revolut, PayPal, Google Pay… |
| 🔔 | **Pripomienky** | pri spustení upozornenie na platby v najbližších 3 dňoch |
| 🎨 | **Farebné zvýraznenie** | platby do 3 dní 🟥 červené, do 7 dní 🟨 žlté |
| ⏸️ | **Pozastavenie** | predplatné sa dá pozastaviť – zostane v zozname, ale nepočíta sa do súčtov |
| 🔍 | **Vyhľadávanie** | okamžité filtrovanie podľa názvu, kategórie alebo platobnej metódy |
| 📝 | **Poznámky** | napr. „zdieľané s bratom“ – zobrazia sa po prejdení myšou nad riadkom |
| 📅 | **Automatické dátumy** | po prebehnutí platby sa dátum sám posunie na ďalšie obdobie |
| 📤 | **Export do CSV** | celý zoznam sa dá otvoriť v Exceli |
| 💾 | **Automatické ukladanie** | každá zmena sa hneď uloží, nič sa nestratí |
| ✅ | **Kontrola vstupov** | chyby sa zobrazia priamo pri políčku s vysvetlením, čo je zle |

## 🧩 Použité komponenty

| Komponent | Na čo slúži v aplikácii |
|---|---|
| `TextBox` | názov predplatného, viacriadková poznámka a vyhľadávanie |
| `ComboBox` | kategória a platobná metóda (dá sa dopísať aj vlastná), obdobie platby |
| `NumericUpDown` | cena – dovolí zadať len číslo v rozsahu 0 – 10 000 € |
| `DateTimePicker` | dátum ďalšej platby |
| `CheckBox` | pozastavenie predplatného |
| `Button` | pridať, uložiť zmeny, vymazať, vyčistiť, exportovať |
| `Label` | popisy políčok, nadpisy a hodnoty v súhrnných kartách |
| `Panel` | hlavička, ľavý formulár, súhrnné karty a panel s vyhľadávaním |
| `DataGridView` | tabuľka so všetkými predplatnými |
| `ErrorProvider` | ikona s chybou priamo pri nesprávne vyplnenom políčku |
| `ToolTip` | nápoveda po prejdení myšou nad políčkom alebo tlačidlom |
| `StatusStrip` | stavový riadok s počtom predplatných a výsledkom poslednej akcie |
| `SaveFileDialog` | výber miesta, kam sa uloží CSV export |

## ⚠️ Ošetrenie vstupov

Pred uložením sa kontroluje, či:

- názov nie je prázdny a predplatné s rovnakým názvom ešte neexistuje,
- je vyplnená kategória a platobná metóda,
- cena je väčšia ako 0 € (NumericUpDown navyše nedovolí zadať text ani zápornú hodnotu),
- dátum ďalšej platby nie je v minulosti.

Ošetrené sú aj chyby pri práci so súbormi – poškodený súbor s údajmi, chýbajúce práva na zápis alebo neúspešný export
zobrazia zrozumiteľnú správu namiesto pádu aplikácie. Pred vymazaním sa aplikácia vždy opýta na potvrdenie.

## 📁 Štruktúra projektu

```
SpravcaPredplatnych/
├── Program.cs            – spustenie aplikácie a nastavenie slovenského formátu čísel
├── Form1.cs              – logika hlavného okna (pridávanie, úprava, kontrola vstupov, tabuľka)
├── Form1.Designer.cs     – rozmiestnenie a vzhľad ovládacích prvkov
├── Predplatne.cs         – trieda s údajmi o jednom predplatnom a výpočtami
└── Ulozisko.cs           – ukladanie do JSON súboru a export do CSV
```

Údaje sa ukladajú do súboru `%APPDATA%\SpravcaPredplatnych\zoznam-predplatnych.json`.

## 🚀 Spustenie

1. Nainštalovať [.NET 11 SDK](https://dotnet.microsoft.com/download).
2. Naklonovať repozitár:
   ```
   git clone https://github.com/RandyBelacik/SSOSTA-PIT-SpravcaPredplatnych.git
   ```
3. Otvoriť `SpravcaPredplatnych.slnx` v Rideri alebo vo Visual Studiu a spustiť,
   prípadne z príkazového riadka:
   ```
   dotnet run --project SpravcaPredplatnych
   ```

---

<div align="center">

Autor: [**RandyBelacik**](https://github.com/RandyBelacik) · školský projekt

</div>
