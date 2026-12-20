using System.Globalization;

namespace SpravcaPredplatnych;

static class Program
{
    // vstupný bod aplikácie, ktorý sa spustí ako prvý po otvorení programu.
    [STAThread]
    static void Main()
    {
        // nastaví predvolené vlastnosti aplikácie (napr. vzhľad a správanie pri vysokom rozlíšení).
        ApplicationConfiguration.Initialize();

        // nastaví slovenské formátovanie čísel a dátumov (desatinná čiarka, dátum 20.12.2026),
        // aby aplikácia vyzerala rovnako bez ohľadu na jazyk systému.
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("sk-SK");
        CultureInfo.CurrentCulture = new CultureInfo("sk-SK");

        // otvorí hlavné okno a nechá aplikáciu bežať, kým ho používateľ nezatvorí.
        Application.Run(new Form1());
    }
}
