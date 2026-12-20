# Správca predplatných

Aplikácia vo Windows Forms (C#), ktorá pomáha mať prehľad o predplatných
(Netflix, Spotify, posilňovňa, cloud...). Ukazuje, koľko za ne mesačne a ročne odchádza,
čím sa jednotlivé predplatné platia a upozorní na platby, ktoré sa blížia.

## Funkcie
- pridanie, úprava a vymazanie predplatného
- pri každom predplatnom sa eviduje kategória, platobná metóda (karta, Revolut, PayPal...), cena, obdobie, dátum ďalšej platby a poznámka
- súhrnné karty: mesačný súčet, ročný súčet a najbližšia platba
- tabuľka zoradená podľa najbližšej platby, platby do 3 dní sú červené, do 7 dní žlté
- poznámka sa zobrazí po prejdení myšou nad riadkom tabuľky
- pripomienka pri spustení, ak sa niečo platí v najbližších 3 dňoch
- automatický posun dátumu platby na ďalšie obdobie, keď platba prebehne
- ukladanie do súboru `%APPDATA%\SpravcaPredplatnych\zoznam-predplatnych.json`
- kontrola vstupov (prázdny alebo duplicitný názov, chýbajúca kategória či platobná metóda, nulová cena, dátum v minulosti)

## Použité komponenty
| Komponent | Využitie |
|---|---|
| TextBox | názov predplatného a viacriadková poznámka |
| ComboBox | kategória a platobná metóda (dá sa dopísať aj vlastná), obdobie platby |
| NumericUpDown | cena – dovolí zadať len číslo v rozsahu 0 – 10 000 € |
| DateTimePicker | dátum ďalšej platby |
| Button | pridať, uložiť zmeny, vymazať, vyčistiť |
| Label | popisy políčok, nadpisy a hodnoty v súhrnných kartách |
| Panel | hlavička, ľavý formulár a súhrnné karty |
| DataGridView | tabuľka so všetkými predplatnými |
| ErrorProvider | ukáže chybu priamo pri nesprávne vyplnenom políčku |
| ToolTip | nápoveda po prejdení myšou nad políčkom alebo tlačidlom |
| StatusStrip | stavový riadok s počtom predplatných a výsledkom poslednej akcie |

## Spustenie
Otvoriť `SpravcaPredplatnych.slnx` v Rideri alebo Visual Studiu a spustiť (vyžaduje .NET 11 SDK).
