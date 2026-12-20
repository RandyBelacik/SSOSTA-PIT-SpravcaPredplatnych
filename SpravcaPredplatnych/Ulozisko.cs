using System.Text.Json;

namespace SpravcaPredplatnych;

// trieda ukladá a načítava zoznam predplatných zo súboru, aby sa údaje nestratili po zatvorení aplikácie.
// údaje sa ukladajú vo formáte JSON do priečinka používateľa v AppData.
public static class Ulozisko
{
    // cesta k priečinku, napr. C:\Users\meno\AppData\Roaming\SpravcaPredplatnych.
    private static readonly string Priecinok = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SpravcaPredplatnych");

    private static readonly string CestaSuboru = Path.Combine(Priecinok, "zoznam-predplatnych.json");

    // načíta predplatné zo súboru a pri prvom spustení, keď súbor ešte neexistuje, vráti prázdny zoznam.
    // prípadné chyby (napr. poškodený súbor) zachytáva formulár, ktorý túto metódu volá.
    public static List<Predplatne> Nacitaj()
    {
        if (!File.Exists(CestaSuboru))
            return new List<Predplatne>();

        string json = File.ReadAllText(CestaSuboru);
        List<Predplatne> zoznam = JsonSerializer.Deserialize<List<Predplatne>>(json) ?? new List<Predplatne>();

        // odstráni záznamy s nezmyselnými hodnotami, ak by bol súbor upravený ručne.
        // obdobie 0 by napríklad pri prepočte na mesačnú cenu spôsobilo delenie nulou.
        zoznam.RemoveAll(p => p.ObdobieMesiace <= 0 || string.IsNullOrWhiteSpace(p.Nazov));
        return zoznam;
    }

    // uloží celý zoznam do súboru a priečinok vytvorí, ak ešte neexistuje.
    public static void Uloz(List<Predplatne> zoznam)
    {
        Directory.CreateDirectory(Priecinok);
        var moznosti = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(CestaSuboru, JsonSerializer.Serialize(zoznam, moznosti));
    }
}
