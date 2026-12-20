namespace SpravcaPredplatnych;

// hlavné okno aplikácie s formulárom vľavo, súhrnnými kartami a tabuľkou vpravo a stavovým riadkom dole.
public partial class Form1 : Form
{
    // zoznam všetkých predplatných, s ktorým aplikácia pracuje.
    private List<Predplatne> predplatne = new();

    // predplatné vybrané v tabuľke, pričom null znamená, že nie je vybrané žiadne.
    private Predplatne? vybrane;

    // počet mesiacov pre jednotlivé položky zoznamu "Obdobie" v poradí Mesačne, Štvrťročne, Ročne.
    private readonly int[] obdobiaVMesiacoch = { 1, 3, 12 };

    // farby na zvýraznenie riadkov, ktorých platba sa blíži.
    private readonly Color farbaDo3Dni = Color.FromArgb(254, 226, 226);
    private readonly Color farbaDo7Dni = Color.FromArgb(254, 243, 199);

    public Form1()
    {
        InitializeComponent();
        VycistiFormular();
    }

    // pri otvorení okna načíta uložené údaje, posunie prešlé platby a zobrazí zoznam.
    private void Form1_Load(object? sender, EventArgs e)
    {
        try
        {
            predplatne = Ulozisko.Nacitaj();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Uložené údaje sa nepodarilo načítať, začína sa s prázdnym zoznamom.\n\n" + ex.Message,
                "Chyba pri načítaní", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            predplatne = new List<Predplatne>();
        }

        // posunie dátum každej už prebehnutej platby na ďalšie obdobie a zmenu hneď uloží.
        bool niecoSaZmenilo = false;
        foreach (Predplatne p in predplatne)
        {
            if (p.AktualizujDatumPlatby())
                niecoSaZmenilo = true;
        }
        if (niecoSaZmenilo)
            UlozZmeny();

        ObnovTabulku();
    }

    // po zobrazení okna upozorní na platby v najbližších 3 dňoch.
    // beží až v udalosti Shown, aby sa správa ukázala nad už vykresleným oknom.
    private void Form1_Shown(object? sender, EventArgs e)
    {
        List<Predplatne> blizke = predplatne.Where(p => p.DniDoPlatby <= 3).OrderBy(p => p.DalsiaPlatba).ToList();
        if (blizke.Count == 0)
            return;

        string text = "Tieto predplatné sa budú čoskoro platiť:\n\n";
        foreach (Predplatne p in blizke)
        {
            string kedy = p.DniDoPlatby == 0 ? "dnes" : $"o {p.DniDoPlatby} dni";
            text += $"• {p.Nazov} – {p.Cena:N2} € ({kedy}, {p.PlatobnaMetoda})\n";
        }
        MessageBox.Show(text, "Pripomienka platieb", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // po kliknutí na "Pridať" skontroluje vstupy a pridá nové predplatné do zoznamu.
    private void btnPridat_Click(object? sender, EventArgs e)
    {
        if (!SkontrolujVstupy(null))
            return;

        var nove = new Predplatne();
        NacitajZFormulara(nove);
        predplatne.Add(nove);

        UlozZmeny();
        ObnovTabulku();
        lblStav.Text = $"Predplatné „{nove.Nazov}“ bolo pridané.";
    }

    // po kliknutí na "Uložiť zmeny" prepíše vybrané predplatné údajmi z formulára.
    private void btnUpravit_Click(object? sender, EventArgs e)
    {
        if (vybrane == null)
            return;
        if (!SkontrolujVstupy(vybrane))
            return;

        NacitajZFormulara(vybrane);
        string nazov = vybrane.Nazov;

        UlozZmeny();
        ObnovTabulku();
        lblStav.Text = $"Predplatné „{nazov}“ bolo upravené.";
    }

    // po kliknutí na "Vymazať" a potvrdení v dialógu odstráni vybrané predplatné.
    // potvrdenie chráni pred nechceným vymazaním omylom.
    private void btnVymazat_Click(object? sender, EventArgs e)
    {
        if (vybrane == null)
            return;

        DialogResult odpoved = MessageBox.Show($"Naozaj chcete vymazať predplatné „{vybrane.Nazov}“?",
            "Potvrdenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (odpoved != DialogResult.Yes)
            return;

        string nazov = vybrane.Nazov;
        predplatne.Remove(vybrane);

        UlozZmeny();
        ObnovTabulku();
        lblStav.Text = $"Predplatné „{nazov}“ bolo vymazané.";
    }

    // po kliknutí na "Vyčistiť" vyprázdni formulár a zruší výber v tabuľke.
    private void btnVycistit_Click(object? sender, EventArgs e)
    {
        dgvPredplatne.ClearSelection();
        VycistiFormular();
    }

    // po kliknutí na riadok tabuľky skopíruje údaje predplatného do formulára, aby sa dali upraviť alebo vymazať.
    private void dgvPredplatne_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        // index riadka je -1 pri kliknutí na hlavičku stĺpca, vtedy sa nič nerobí.
        if (e.RowIndex < 0)
            return;
        if (dgvPredplatne.Rows[e.RowIndex].Tag is not Predplatne p)
            return;

        vybrane = p;
        txtNazov.Text = p.Nazov;
        cmbKategoria.Text = p.Kategoria;
        cmbPlatba.Text = p.PlatobnaMetoda;
        numCena.Value = Math.Clamp(p.Cena, numCena.Minimum, numCena.Maximum);
        int index = Array.IndexOf(obdobiaVMesiacoch, p.ObdobieMesiace);
        cmbObdobie.SelectedIndex = index >= 0 ? index : 0;
        dtpDalsiaPlatba.Value = p.DalsiaPlatba;
        txtPoznamka.Text = p.Poznamka;

        lblNadpisFormulara.Text = "Úprava predplatného";
        NastavTlacidlaVyberu(true);
        errorProvider.Clear();
    }

    // skontroluje, či sú všetky povinné políčka vyplnené správne.
    // pri chybe zobrazí ErrorProvider vedľa políčka ikonu s vysvetlením a metóda vráti false.
    // parameter "upravovane" je predplatné, ktoré sa práve upravuje (pri pridávaní null),
    // aby kontrola duplicity nehlásila chybu, keď si predplatné ponechá svoj pôvodný názov.
    private bool SkontrolujVstupy(Predplatne? upravovane)
    {
        errorProvider.Clear();
        bool vsetkoOk = true;

        string nazov = txtNazov.Text.Trim();
        if (nazov == "")
        {
            errorProvider.SetError(txtNazov, "Zadajte názov predplatného.");
            vsetkoOk = false;
        }
        else if (predplatne.Any(p => p != upravovane &&
                                     string.Equals(p.Nazov, nazov, StringComparison.CurrentCultureIgnoreCase)))
        {
            errorProvider.SetError(txtNazov, "Predplatné s týmto názvom už existuje.");
            vsetkoOk = false;
        }

        if (cmbKategoria.Text.Trim() == "")
        {
            errorProvider.SetError(cmbKategoria, "Vyberte alebo napíšte kategóriu.");
            vsetkoOk = false;
        }

        if (cmbPlatba.Text.Trim() == "")
        {
            errorProvider.SetError(cmbPlatba, "Vyberte alebo napíšte, čím predplatné platíte.");
            vsetkoOk = false;
        }

        if (numCena.Value <= 0)
        {
            errorProvider.SetError(numCena, "Cena musí byť väčšia ako 0 €.");
            vsetkoOk = false;
        }

        if (cmbObdobie.SelectedIndex < 0)
        {
            errorProvider.SetError(cmbObdobie, "Vyberte, ako často sa platí.");
            vsetkoOk = false;
        }

        if (dtpDalsiaPlatba.Value.Date < DateTime.Today)
        {
            errorProvider.SetError(dtpDalsiaPlatba, "Dátum ďalšej platby nemôže byť v minulosti.");
            vsetkoOk = false;
        }

        if (!vsetkoOk)
            lblStav.Text = "Formulár obsahuje chyby – podrobnosti sa zobrazia po prejdení myšou na červenú ikonu.";

        return vsetkoOk;
    }

    // prepíše údaje z políčok formulára do zadaného predplatného.
    private void NacitajZFormulara(Predplatne p)
    {
        p.Nazov = txtNazov.Text.Trim();
        p.Kategoria = cmbKategoria.Text.Trim();
        p.PlatobnaMetoda = cmbPlatba.Text.Trim();
        p.Cena = numCena.Value;
        p.ObdobieMesiace = obdobiaVMesiacoch[cmbObdobie.SelectedIndex];
        p.DalsiaPlatba = dtpDalsiaPlatba.Value.Date;
        p.Poznamka = txtPoznamka.Text.Trim();
    }

    // uloží zoznam do súboru a pri neúspechu (napr. chýbajúce práva na zápis) zobrazí chybovú správu.
    private void UlozZmeny()
    {
        try
        {
            Ulozisko.Uloz(predplatne);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Zmeny sa nepodarilo uložiť.\n\n" + ex.Message,
                "Chyba pri ukladaní", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // znovu naplní tabuľku podľa aktuálneho zoznamu po každej zmene.
    // predplatné sú zoradené podľa dátumu platby a tie, ktorých platba sa blíži, sú farebne zvýraznené.
    private void ObnovTabulku()
    {
        dgvPredplatne.Rows.Clear();

        foreach (Predplatne p in predplatne.OrderBy(p => p.DalsiaPlatba))
        {
            string zostava = p.DniDoPlatby == 0 ? "dnes" : p.DniDoPlatby.ToString();
            int i = dgvPredplatne.Rows.Add(p.Nazov, p.Kategoria, p.PlatobnaMetoda, $"{p.Cena:N2} €",
                p.ObdobieText, $"{p.MesacnaCena:N2} €", p.DalsiaPlatba.ToString("dd.MM.yyyy"), zostava);

            // uloží predplatné do vlastnosti Tag riadka, aby sa po kliknutí na riadok dalo zistiť, ku ktorému patrí.
            DataGridViewRow riadok = dgvPredplatne.Rows[i];
            riadok.Tag = p;

            // zobrazí poznámku ako bublinu pri prejdení myšou nad riadkom, aby nezaberala miesto v tabuľke.
            if (p.Poznamka != "")
            {
                foreach (DataGridViewCell bunka in riadok.Cells)
                    bunka.ToolTipText = p.Poznamka;
            }

            // zvýrazní platby do 3 dní červenou a platby do 7 dní žltou farbou.
            if (p.DniDoPlatby <= 3)
                riadok.DefaultCellStyle.BackColor = farbaDo3Dni;
            else if (p.DniDoPlatby <= 7)
                riadok.DefaultCellStyle.BackColor = farbaDo7Dni;
        }

        dgvPredplatne.ClearSelection();
        VycistiFormular();
        AktualizujKarty();
        AktualizujStav();
    }

    // vypočíta celkovú mesačnú a ročnú sumu a nájde najbližšiu platbu pre súhrnné karty nad tabuľkou.
    private void AktualizujKarty()
    {
        decimal mesacne = predplatne.Sum(p => p.MesacnaCena);
        lblMesacneHodnota.Text = $"{mesacne:N2} €";
        lblRocneHodnota.Text = $"{mesacne * 12:N2} €";

        if (predplatne.Count == 0)
        {
            lblNajblizsiaHodnota.Text = "–";
            return;
        }

        Predplatne najblizsie = predplatne.OrderBy(p => p.DalsiaPlatba).First();
        lblNajblizsiaHodnota.Text = $"{najblizsie.Nazov} · {najblizsie.DalsiaPlatba:dd.MM.}";
    }

    // zobrazí v stavovom riadku počet predplatných alebo nápovedu, ak je zoznam prázdny.
    private void AktualizujStav()
    {
        if (predplatne.Count == 0)
            lblStav.Text = "Zatiaľ tu nie sú žiadne predplatné. Prvé sa dá pridať pomocou formulára vľavo.";
        else
            lblStav.Text = $"Počet predplatných: {predplatne.Count}. Kliknutím na riadok sa predplatné načíta na úpravu.";
    }

    // vráti formulár do počiatočného stavu, aby bol pripravený na zadanie nového predplatného.
    private void VycistiFormular()
    {
        vybrane = null;
        txtNazov.Clear();
        cmbKategoria.Text = "";
        cmbPlatba.Text = "";
        numCena.Value = 0;
        cmbObdobie.SelectedIndex = 0;
        dtpDalsiaPlatba.Value = DateTime.Today.AddMonths(1);
        txtPoznamka.Clear();

        lblNadpisFormulara.Text = "Nové predplatné";
        NastavTlacidlaVyberu(false);
        errorProvider.Clear();
    }

    // zapne alebo vypne tlačidlá, ktoré pracujú s vybraným predplatným.
    // neaktívne tlačidlá sa prefarbia na sivo, pretože plochý štýl tlačidiel inak vypnutý stav takmer nezobrazuje.
    private void NastavTlacidlaVyberu(bool povolene)
    {
        Color siva = Color.FromArgb(209, 213, 219);
        btnUpravit.Enabled = povolene;
        btnVymazat.Enabled = povolene;
        btnUpravit.BackColor = povolene ? Color.FromArgb(22, 163, 74) : siva;
        btnVymazat.BackColor = povolene ? Color.FromArgb(220, 38, 38) : siva;
    }
}
