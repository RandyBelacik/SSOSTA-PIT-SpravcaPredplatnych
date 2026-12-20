using System.Text.Json.Serialization;

namespace SpravcaPredplatnych;

// trieda predstavuje jedno predplatné (napr. Netflix alebo Spotify) a uchováva všetky jeho údaje.
public class Predplatne
{
    public string Nazov { get; set; } = "";
    public string Kategoria { get; set; } = "";

    // platobná metóda (napr. karta, PayPal, Revolut), aby bolo jasné, odkiaľ sa peniaze strhávajú.
    public string PlatobnaMetoda { get; set; } = "";

    // cena za jedno obdobie, teda za mesiac, štvrťrok alebo rok.
    public decimal Cena { get; set; }

    // dĺžka obdobia v mesiacoch, kde 1 znamená mesačne, 3 štvrťročne a 12 ročne.
    public int ObdobieMesiace { get; set; } = 1;

    // dátum najbližšej platby.
    public DateTime DalsiaPlatba { get; set; }

    // voliteľná poznámka, napr. s kým sa predplatné zdieľa alebo dokedy platí zľava.
    public string Poznamka { get; set; } = "";

    // označuje dočasne pozastavené predplatné, ktoré zostáva v zozname, ale nepočíta sa do súčtov ani pripomienok.
    public bool Pozastavene { get; set; }

    // nasledujúce vlastnosti sa dopočítavajú z ostatných údajov, preto sa neukladajú do súboru ([JsonIgnore]).

    // prepočíta cenu na jeden mesiac, aby sa dali sčítať predplatné s rôznym obdobím.
    // napr. ročné predplatné za 60 € vychádza na 5 € mesačne.
    [JsonIgnore]
    public decimal MesacnaCena => Cena / ObdobieMesiace;

    // vráti počet dní do najbližšej platby, pričom 0 znamená, že sa platí dnes.
    [JsonIgnore]
    public int DniDoPlatby => (DalsiaPlatba.Date - DateTime.Today).Days;

    // vráti obdobie ako čitateľný text pre tabuľku.
    [JsonIgnore]
    public string ObdobieText => ObdobieMesiace switch
    {
        1 => "Mesačne",
        3 => "Štvrťročne",
        12 => "Ročne",
        _ => $"Každé {ObdobieMesiace} mes."
    };

    // posunie dátum platby o celé obdobia dopredu, ak už prešiel (napr. keď aplikácia dlho nebola spustená).
    // vráti true, ak sa dátum zmenil, aby volajúci kód vedel, že treba zmeny uložiť.
    public bool AktualizujDatumPlatby()
    {
        bool zmenene = false;
        while (DalsiaPlatba.Date < DateTime.Today)
        {
            DalsiaPlatba = DalsiaPlatba.AddMonths(ObdobieMesiace);
            zmenene = true;
        }
        return zmenene;
    }
}
