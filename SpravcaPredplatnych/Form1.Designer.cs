namespace SpravcaPredplatnych;

partial class Form1
{
    // kontajner pre neviditeľné komponenty (ErrorProvider, ToolTip), ktorý ich pri zatvorení okna uvoľní.
    private System.ComponentModel.IContainer components = null!;

    // uvoľní prostriedky komponentov pri zatvorení okna.
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    // vytvorí a rozmiestni všetky ovládacie prvky okna a nastaví ich vzhľad.
    // tento kód upravuje aj vizuálny návrhár, preto obsahuje len nastavenia vlastností.
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle stylHlavicky = new DataGridViewCellStyle();
        DataGridViewCellStyle stylBuniek = new DataGridViewCellStyle();
        DataGridViewCellStyle stylSuma = new DataGridViewCellStyle();
        DataGridViewCellStyle stylStred = new DataGridViewCellStyle();
        pnlHlavicka = new Panel();
        lblTitulok = new Label();
        lblPodtitul = new Label();
        pnlFormular = new Panel();
        lblNadpisFormulara = new Label();
        lblNazov = new Label();
        txtNazov = new TextBox();
        lblKategoria = new Label();
        cmbKategoria = new ComboBox();
        lblPlatba = new Label();
        cmbPlatba = new ComboBox();
        lblCena = new Label();
        numCena = new NumericUpDown();
        lblObdobie = new Label();
        cmbObdobie = new ComboBox();
        lblDatum = new Label();
        dtpDalsiaPlatba = new DateTimePicker();
        chkPozastavene = new CheckBox();
        lblPoznamka = new Label();
        txtPoznamka = new TextBox();
        pnlNastroje = new Panel();
        txtHladat = new TextBox();
        btnExport = new Button();
        saveFileDialog = new SaveFileDialog();
        btnPridat = new Button();
        btnUpravit = new Button();
        btnVymazat = new Button();
        btnVycistit = new Button();
        pnlObsah = new Panel();
        dgvPredplatne = new DataGridView();
        colNazov = new DataGridViewTextBoxColumn();
        colKategoria = new DataGridViewTextBoxColumn();
        colPlatba = new DataGridViewTextBoxColumn();
        colCena = new DataGridViewTextBoxColumn();
        colObdobie = new DataGridViewTextBoxColumn();
        colMesacne = new DataGridViewTextBoxColumn();
        colDatum = new DataGridViewTextBoxColumn();
        colZostava = new DataGridViewTextBoxColumn();
        pnlKarty = new Panel();
        pnlKartaMesacne = new Panel();
        lblMesacneNadpis = new Label();
        lblMesacneHodnota = new Label();
        pnlKartaRocne = new Panel();
        lblRocneNadpis = new Label();
        lblRocneHodnota = new Label();
        pnlKartaNajblizsia = new Panel();
        lblNajblizsiaNadpis = new Label();
        lblNajblizsiaHodnota = new Label();
        statusStrip = new StatusStrip();
        lblStav = new ToolStripStatusLabel();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        pnlHlavicka.SuspendLayout();
        pnlFormular.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCena).BeginInit();
        pnlObsah.SuspendLayout();
        pnlNastroje.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPredplatne).BeginInit();
        pnlKarty.SuspendLayout();
        pnlKartaMesacne.SuspendLayout();
        pnlKartaRocne.SuspendLayout();
        pnlKartaNajblizsia.SuspendLayout();
        statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // pnlHlavicka
        //
        pnlHlavicka.BackColor = Color.FromArgb(30, 58, 95);
        pnlHlavicka.Controls.Add(lblTitulok);
        pnlHlavicka.Controls.Add(lblPodtitul);
        pnlHlavicka.Dock = DockStyle.Top;
        pnlHlavicka.Location = new Point(0, 0);
        pnlHlavicka.Name = "pnlHlavicka";
        pnlHlavicka.Size = new Size(1100, 72);
        pnlHlavicka.TabIndex = 0;
        //
        // lblTitulok
        //
        lblTitulok.AutoSize = true;
        lblTitulok.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTitulok.ForeColor = Color.White;
        lblTitulok.Location = new Point(18, 8);
        lblTitulok.Name = "lblTitulok";
        lblTitulok.Text = "Správca predplatných";
        //
        // lblPodtitul
        //
        lblPodtitul.AutoSize = true;
        lblPodtitul.ForeColor = Color.FromArgb(203, 213, 225);
        lblPodtitul.Location = new Point(22, 44);
        lblPodtitul.Name = "lblPodtitul";
        lblPodtitul.Text = "Prehľad o tom, za čo, koľko, kedy a čím platíte.";
        //
        // pnlFormular
        //
        pnlFormular.BackColor = Color.White;
        pnlFormular.Controls.Add(lblNadpisFormulara);
        pnlFormular.Controls.Add(lblNazov);
        pnlFormular.Controls.Add(txtNazov);
        pnlFormular.Controls.Add(lblKategoria);
        pnlFormular.Controls.Add(cmbKategoria);
        pnlFormular.Controls.Add(lblPlatba);
        pnlFormular.Controls.Add(cmbPlatba);
        pnlFormular.Controls.Add(lblCena);
        pnlFormular.Controls.Add(numCena);
        pnlFormular.Controls.Add(lblObdobie);
        pnlFormular.Controls.Add(cmbObdobie);
        pnlFormular.Controls.Add(lblDatum);
        pnlFormular.Controls.Add(dtpDalsiaPlatba);
        pnlFormular.Controls.Add(chkPozastavene);
        pnlFormular.Controls.Add(lblPoznamka);
        pnlFormular.Controls.Add(txtPoznamka);
        pnlFormular.Controls.Add(btnPridat);
        pnlFormular.Controls.Add(btnUpravit);
        pnlFormular.Controls.Add(btnVymazat);
        pnlFormular.Controls.Add(btnVycistit);
        pnlFormular.Dock = DockStyle.Left;
        pnlFormular.Location = new Point(0, 72);
        pnlFormular.Name = "pnlFormular";
        pnlFormular.Size = new Size(335, 554);
        pnlFormular.TabIndex = 1;
        //
        // lblNadpisFormulara
        //
        lblNadpisFormulara.AutoSize = true;
        lblNadpisFormulara.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblNadpisFormulara.ForeColor = Color.FromArgb(30, 58, 95);
        lblNadpisFormulara.Location = new Point(18, 15);
        lblNadpisFormulara.Name = "lblNadpisFormulara";
        lblNadpisFormulara.Text = "Nové predplatné";
        //
        // lblNazov
        //
        lblNazov.AutoSize = true;
        lblNazov.ForeColor = Color.FromArgb(55, 65, 81);
        lblNazov.Location = new Point(20, 55);
        lblNazov.Name = "lblNazov";
        lblNazov.Text = "Názov";
        //
        // txtNazov
        //
        txtNazov.Location = new Point(20, 75);
        txtNazov.MaxLength = 50;
        txtNazov.Name = "txtNazov";
        txtNazov.PlaceholderText = "napr. Netflix";
        txtNazov.Size = new Size(290, 25);
        txtNazov.TabIndex = 0;
        //
        // lblKategoria
        //
        lblKategoria.AutoSize = true;
        lblKategoria.ForeColor = Color.FromArgb(55, 65, 81);
        lblKategoria.Location = new Point(20, 110);
        lblKategoria.Name = "lblKategoria";
        lblKategoria.Text = "Kategória";
        //
        // cmbKategoria
        //
        cmbKategoria.Items.AddRange(new object[] { "Streamovanie", "Hudba", "Softvér", "Hry", "Cloud", "Fitness", "Noviny a časopisy", "Iné" });
        cmbKategoria.Location = new Point(20, 130);
        cmbKategoria.MaxLength = 30;
        cmbKategoria.Name = "cmbKategoria";
        cmbKategoria.Size = new Size(290, 25);
        cmbKategoria.TabIndex = 1;
        //
        // lblPlatba
        //
        lblPlatba.AutoSize = true;
        lblPlatba.ForeColor = Color.FromArgb(55, 65, 81);
        lblPlatba.Location = new Point(20, 165);
        lblPlatba.Name = "lblPlatba";
        lblPlatba.Text = "Platobná metóda";
        //
        // cmbPlatba
        //
        cmbPlatba.Items.AddRange(new object[] { "Platobná karta", "Revolut", "PayPal", "Google Pay", "Apple Pay", "Bankový prevod", "Trvalý príkaz", "Hotovosť" });
        cmbPlatba.Location = new Point(20, 185);
        cmbPlatba.MaxLength = 30;
        cmbPlatba.Name = "cmbPlatba";
        cmbPlatba.Size = new Size(290, 25);
        cmbPlatba.TabIndex = 2;
        //
        // lblCena
        //
        lblCena.AutoSize = true;
        lblCena.ForeColor = Color.FromArgb(55, 65, 81);
        lblCena.Location = new Point(20, 220);
        lblCena.Name = "lblCena";
        lblCena.Text = "Cena (€)";
        //
        // numCena
        //
        numCena.DecimalPlaces = 2;
        numCena.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numCena.Location = new Point(20, 240);
        numCena.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numCena.Name = "numCena";
        numCena.Size = new Size(125, 25);
        numCena.TabIndex = 3;
        numCena.ThousandsSeparator = true;
        //
        // lblObdobie
        //
        lblObdobie.AutoSize = true;
        lblObdobie.ForeColor = Color.FromArgb(55, 65, 81);
        lblObdobie.Location = new Point(170, 220);
        lblObdobie.Name = "lblObdobie";
        lblObdobie.Text = "Obdobie";
        //
        // cmbObdobie
        //
        cmbObdobie.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbObdobie.Items.AddRange(new object[] { "Mesačne", "Štvrťročne", "Ročne" });
        cmbObdobie.Location = new Point(170, 240);
        cmbObdobie.Name = "cmbObdobie";
        cmbObdobie.Size = new Size(140, 25);
        cmbObdobie.TabIndex = 4;
        //
        // lblDatum
        //
        lblDatum.AutoSize = true;
        lblDatum.ForeColor = Color.FromArgb(55, 65, 81);
        lblDatum.Location = new Point(20, 275);
        lblDatum.Name = "lblDatum";
        lblDatum.Text = "Dátum ďalšej platby";
        //
        // dtpDalsiaPlatba
        //
        dtpDalsiaPlatba.CustomFormat = "dd.MM.yyyy";
        dtpDalsiaPlatba.Format = DateTimePickerFormat.Custom;
        dtpDalsiaPlatba.Location = new Point(20, 295);
        dtpDalsiaPlatba.Name = "dtpDalsiaPlatba";
        dtpDalsiaPlatba.Size = new Size(290, 25);
        dtpDalsiaPlatba.TabIndex = 5;
        //
        // chkPozastavene
        //
        chkPozastavene.AutoSize = true;
        chkPozastavene.ForeColor = Color.FromArgb(55, 65, 81);
        chkPozastavene.Location = new Point(20, 332);
        chkPozastavene.Name = "chkPozastavene";
        chkPozastavene.TabIndex = 6;
        chkPozastavene.Text = "Pozastavené (nepočíta sa do súčtov)";
        chkPozastavene.UseVisualStyleBackColor = true;
        //
        // lblPoznamka
        //
        lblPoznamka.AutoSize = true;
        lblPoznamka.ForeColor = Color.FromArgb(55, 65, 81);
        lblPoznamka.Location = new Point(20, 362);
        lblPoznamka.Name = "lblPoznamka";
        lblPoznamka.Text = "Poznámka (nepovinné)";
        //
        // txtPoznamka
        //
        txtPoznamka.Location = new Point(20, 382);
        txtPoznamka.MaxLength = 200;
        txtPoznamka.Multiline = true;
        txtPoznamka.Name = "txtPoznamka";
        txtPoznamka.PlaceholderText = "napr. zdieľané s bratom, zľava do marca";
        txtPoznamka.ScrollBars = ScrollBars.Vertical;
        txtPoznamka.Size = new Size(290, 60);
        txtPoznamka.TabIndex = 7;
        //
        // btnPridat
        //
        btnPridat.BackColor = Color.FromArgb(37, 99, 235);
        btnPridat.Cursor = Cursors.Hand;
        btnPridat.FlatAppearance.BorderSize = 0;
        btnPridat.FlatStyle = FlatStyle.Flat;
        btnPridat.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnPridat.ForeColor = Color.White;
        btnPridat.Location = new Point(20, 458);
        btnPridat.Name = "btnPridat";
        btnPridat.Size = new Size(140, 36);
        btnPridat.TabIndex = 8;
        btnPridat.Text = "+  Pridať";
        btnPridat.UseVisualStyleBackColor = false;
        btnPridat.Click += btnPridat_Click;
        //
        // btnUpravit
        //
        btnUpravit.BackColor = Color.FromArgb(22, 163, 74);
        btnUpravit.Cursor = Cursors.Hand;
        btnUpravit.FlatAppearance.BorderSize = 0;
        btnUpravit.FlatStyle = FlatStyle.Flat;
        btnUpravit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnUpravit.ForeColor = Color.White;
        btnUpravit.Location = new Point(170, 458);
        btnUpravit.Name = "btnUpravit";
        btnUpravit.Size = new Size(140, 36);
        btnUpravit.TabIndex = 9;
        btnUpravit.Text = "Uložiť zmeny";
        btnUpravit.UseVisualStyleBackColor = false;
        btnUpravit.Click += btnUpravit_Click;
        //
        // btnVymazat
        //
        btnVymazat.BackColor = Color.FromArgb(220, 38, 38);
        btnVymazat.Cursor = Cursors.Hand;
        btnVymazat.FlatAppearance.BorderSize = 0;
        btnVymazat.FlatStyle = FlatStyle.Flat;
        btnVymazat.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnVymazat.ForeColor = Color.White;
        btnVymazat.Location = new Point(20, 502);
        btnVymazat.Name = "btnVymazat";
        btnVymazat.Size = new Size(140, 36);
        btnVymazat.TabIndex = 10;
        btnVymazat.Text = "Vymazať";
        btnVymazat.UseVisualStyleBackColor = false;
        btnVymazat.Click += btnVymazat_Click;
        //
        // btnVycistit
        //
        btnVycistit.BackColor = Color.FromArgb(229, 231, 235);
        btnVycistit.Cursor = Cursors.Hand;
        btnVycistit.FlatAppearance.BorderSize = 0;
        btnVycistit.FlatStyle = FlatStyle.Flat;
        btnVycistit.ForeColor = Color.FromArgb(31, 41, 55);
        btnVycistit.Location = new Point(170, 502);
        btnVycistit.Name = "btnVycistit";
        btnVycistit.Size = new Size(140, 36);
        btnVycistit.TabIndex = 11;
        btnVycistit.Text = "Vyčistiť";
        btnVycistit.UseVisualStyleBackColor = false;
        btnVycistit.Click += btnVycistit_Click;
        //
        // pnlObsah
        //
        pnlObsah.Controls.Add(dgvPredplatne);
        pnlObsah.Controls.Add(pnlNastroje);
        pnlObsah.Controls.Add(pnlKarty);
        pnlObsah.Dock = DockStyle.Fill;
        pnlObsah.Location = new Point(335, 72);
        pnlObsah.Name = "pnlObsah";
        pnlObsah.Padding = new Padding(16);
        pnlObsah.Size = new Size(765, 554);
        pnlObsah.TabIndex = 2;
        //
        // pnlNastroje
        //
        pnlNastroje.Controls.Add(txtHladat);
        pnlNastroje.Controls.Add(btnExport);
        pnlNastroje.Dock = DockStyle.Top;
        pnlNastroje.Location = new Point(16, 112);
        pnlNastroje.Name = "pnlNastroje";
        pnlNastroje.Size = new Size(733, 46);
        pnlNastroje.TabIndex = 1;
        //
        // txtHladat
        //
        txtHladat.Location = new Point(0, 7);
        txtHladat.Name = "txtHladat";
        txtHladat.PlaceholderText = "Hľadať podľa názvu, kategórie alebo platby…";
        txtHladat.Size = new Size(330, 25);
        txtHladat.TabIndex = 0;
        txtHladat.TextChanged += txtHladat_TextChanged;
        //
        // btnExport
        //
        btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExport.BackColor = Color.White;
        btnExport.Cursor = Cursors.Hand;
        btnExport.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.ForeColor = Color.FromArgb(31, 41, 55);
        btnExport.Location = new Point(563, 4);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(170, 32);
        btnExport.TabIndex = 1;
        btnExport.Text = "Exportovať do CSV";
        btnExport.UseVisualStyleBackColor = false;
        btnExport.Click += btnExport_Click;
        //
        // saveFileDialog
        //
        saveFileDialog.DefaultExt = "csv";
        saveFileDialog.Filter = "CSV súbor (*.csv)|*.csv";
        saveFileDialog.Title = "Exportovať zoznam predplatných";
        //
        // pnlKarty
        //
        pnlKarty.Controls.Add(pnlKartaMesacne);
        pnlKarty.Controls.Add(pnlKartaRocne);
        pnlKarty.Controls.Add(pnlKartaNajblizsia);
        pnlKarty.Dock = DockStyle.Top;
        pnlKarty.Location = new Point(16, 16);
        pnlKarty.Name = "pnlKarty";
        pnlKarty.Size = new Size(733, 96);
        pnlKarty.TabIndex = 0;
        //
        // pnlKartaMesacne
        //
        pnlKartaMesacne.BackColor = Color.White;
        pnlKartaMesacne.Controls.Add(lblMesacneNadpis);
        pnlKartaMesacne.Controls.Add(lblMesacneHodnota);
        pnlKartaMesacne.Location = new Point(0, 0);
        pnlKartaMesacne.Name = "pnlKartaMesacne";
        pnlKartaMesacne.Size = new Size(220, 80);
        //
        // lblMesacneNadpis
        //
        lblMesacneNadpis.AutoSize = true;
        lblMesacneNadpis.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        lblMesacneNadpis.ForeColor = Color.FromArgb(107, 114, 128);
        lblMesacneNadpis.Location = new Point(14, 12);
        lblMesacneNadpis.Name = "lblMesacneNadpis";
        lblMesacneNadpis.Text = "MESAČNE SPOLU";
        //
        // lblMesacneHodnota
        //
        lblMesacneHodnota.AutoEllipsis = true;
        lblMesacneHodnota.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblMesacneHodnota.ForeColor = Color.FromArgb(37, 99, 235);
        lblMesacneHodnota.Location = new Point(12, 34);
        lblMesacneHodnota.Name = "lblMesacneHodnota";
        lblMesacneHodnota.Size = new Size(200, 36);
        lblMesacneHodnota.Text = "0,00 €";
        //
        // pnlKartaRocne
        //
        pnlKartaRocne.BackColor = Color.White;
        pnlKartaRocne.Controls.Add(lblRocneNadpis);
        pnlKartaRocne.Controls.Add(lblRocneHodnota);
        pnlKartaRocne.Location = new Point(232, 0);
        pnlKartaRocne.Name = "pnlKartaRocne";
        pnlKartaRocne.Size = new Size(220, 80);
        //
        // lblRocneNadpis
        //
        lblRocneNadpis.AutoSize = true;
        lblRocneNadpis.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        lblRocneNadpis.ForeColor = Color.FromArgb(107, 114, 128);
        lblRocneNadpis.Location = new Point(14, 12);
        lblRocneNadpis.Name = "lblRocneNadpis";
        lblRocneNadpis.Text = "ROČNE SPOLU";
        //
        // lblRocneHodnota
        //
        lblRocneHodnota.AutoEllipsis = true;
        lblRocneHodnota.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblRocneHodnota.ForeColor = Color.FromArgb(30, 58, 95);
        lblRocneHodnota.Location = new Point(12, 34);
        lblRocneHodnota.Name = "lblRocneHodnota";
        lblRocneHodnota.Size = new Size(200, 36);
        lblRocneHodnota.Text = "0,00 €";
        //
        // pnlKartaNajblizsia
        //
        pnlKartaNajblizsia.BackColor = Color.White;
        pnlKartaNajblizsia.Controls.Add(lblNajblizsiaNadpis);
        pnlKartaNajblizsia.Controls.Add(lblNajblizsiaHodnota);
        pnlKartaNajblizsia.Location = new Point(464, 0);
        pnlKartaNajblizsia.Name = "pnlKartaNajblizsia";
        pnlKartaNajblizsia.Size = new Size(265, 80);
        //
        // lblNajblizsiaNadpis
        //
        lblNajblizsiaNadpis.AutoSize = true;
        lblNajblizsiaNadpis.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        lblNajblizsiaNadpis.ForeColor = Color.FromArgb(107, 114, 128);
        lblNajblizsiaNadpis.Location = new Point(14, 12);
        lblNajblizsiaNadpis.Name = "lblNajblizsiaNadpis";
        lblNajblizsiaNadpis.Text = "NAJBLIŽŠIA PLATBA";
        //
        // lblNajblizsiaHodnota
        //
        lblNajblizsiaHodnota.AutoEllipsis = true;
        lblNajblizsiaHodnota.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblNajblizsiaHodnota.ForeColor = Color.FromArgb(220, 38, 38);
        lblNajblizsiaHodnota.Location = new Point(12, 36);
        lblNajblizsiaHodnota.Name = "lblNajblizsiaHodnota";
        lblNajblizsiaHodnota.Size = new Size(245, 32);
        lblNajblizsiaHodnota.Text = "–";
        //
        // dgvPredplatne
        //
        stylHlavicky.Alignment = DataGridViewContentAlignment.MiddleLeft;
        stylHlavicky.BackColor = Color.FromArgb(249, 250, 251);
        stylHlavicky.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        stylHlavicky.ForeColor = Color.FromArgb(75, 85, 99);
        stylHlavicky.Padding = new Padding(6, 0, 0, 0);
        stylHlavicky.SelectionBackColor = Color.FromArgb(249, 250, 251);
        stylHlavicky.SelectionForeColor = Color.FromArgb(75, 85, 99);
        stylBuniek.BackColor = Color.White;
        stylBuniek.Font = new Font("Segoe UI", 9.75F);
        stylBuniek.ForeColor = Color.FromArgb(31, 41, 55);
        stylBuniek.Padding = new Padding(6, 0, 0, 0);
        stylBuniek.SelectionBackColor = Color.FromArgb(219, 234, 254);
        stylBuniek.SelectionForeColor = Color.FromArgb(31, 41, 55);
        stylSuma.Alignment = DataGridViewContentAlignment.MiddleRight;
        stylSuma.Padding = new Padding(0, 0, 8, 0);
        stylStred.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvPredplatne.AllowUserToAddRows = false;
        dgvPredplatne.AllowUserToDeleteRows = false;
        dgvPredplatne.AllowUserToResizeRows = false;
        dgvPredplatne.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPredplatne.BackgroundColor = Color.White;
        dgvPredplatne.BorderStyle = BorderStyle.None;
        dgvPredplatne.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvPredplatne.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvPredplatne.ColumnHeadersDefaultCellStyle = stylHlavicky;
        dgvPredplatne.ColumnHeadersHeight = 38;
        dgvPredplatne.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvPredplatne.Columns.AddRange(new DataGridViewColumn[] { colNazov, colKategoria, colPlatba, colCena, colObdobie, colMesacne, colDatum, colZostava });
        dgvPredplatne.DefaultCellStyle = stylBuniek;
        dgvPredplatne.Dock = DockStyle.Fill;
        dgvPredplatne.EnableHeadersVisualStyles = false;
        dgvPredplatne.GridColor = Color.FromArgb(229, 231, 235);
        dgvPredplatne.Location = new Point(16, 112);
        dgvPredplatne.MultiSelect = false;
        dgvPredplatne.Name = "dgvPredplatne";
        dgvPredplatne.ReadOnly = true;
        dgvPredplatne.RowHeadersVisible = false;
        dgvPredplatne.RowTemplate.Height = 34;
        dgvPredplatne.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPredplatne.Size = new Size(733, 396);
        dgvPredplatne.TabIndex = 1;
        dgvPredplatne.SelectionChanged += dgvPredplatne_SelectionChanged;
        dgvPredplatne.KeyDown += dgvPredplatne_KeyDown;
        //
        // colNazov
        //
        colNazov.FillWeight = 130F;
        colNazov.HeaderText = "Názov";
        colNazov.Name = "colNazov";
        colNazov.ReadOnly = true;
        colNazov.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colKategoria
        //
        colKategoria.FillWeight = 110F;
        colKategoria.HeaderText = "Kategória";
        colKategoria.Name = "colKategoria";
        colKategoria.ReadOnly = true;
        colKategoria.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colPlatba
        //
        colPlatba.FillWeight = 110F;
        colPlatba.HeaderText = "Platba cez";
        colPlatba.Name = "colPlatba";
        colPlatba.ReadOnly = true;
        colPlatba.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colCena
        //
        colCena.DefaultCellStyle = stylSuma;
        colCena.FillWeight = 85F;
        colCena.HeaderText = "Cena";
        colCena.Name = "colCena";
        colCena.ReadOnly = true;
        colCena.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colObdobie
        //
        colObdobie.FillWeight = 90F;
        colObdobie.HeaderText = "Obdobie";
        colObdobie.Name = "colObdobie";
        colObdobie.ReadOnly = true;
        colObdobie.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colMesacne
        //
        colMesacne.DefaultCellStyle = stylSuma;
        colMesacne.FillWeight = 85F;
        colMesacne.HeaderText = "Za mesiac";
        colMesacne.Name = "colMesacne";
        colMesacne.ReadOnly = true;
        colMesacne.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colDatum
        //
        colDatum.FillWeight = 95F;
        colDatum.HeaderText = "Ďalšia platba";
        colDatum.Name = "colDatum";
        colDatum.ReadOnly = true;
        colDatum.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colZostava
        //
        colZostava.DefaultCellStyle = stylStred;
        colZostava.FillWeight = 75F;
        colZostava.HeaderText = "Dní";
        colZostava.Name = "colZostava";
        colZostava.ReadOnly = true;
        colZostava.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // statusStrip
        //
        statusStrip.BackColor = Color.White;
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStav });
        statusStrip.Location = new Point(0, 596);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1100, 24);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 3;
        //
        // lblStav
        //
        lblStav.ForeColor = Color.FromArgb(75, 85, 99);
        lblStav.Name = "lblStav";
        lblStav.Size = new Size(1085, 19);
        lblStav.Spring = true;
        lblStav.TextAlign = ContentAlignment.MiddleLeft;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        //
        // toolTip
        //
        toolTip.SetToolTip(txtNazov, "Názov služby, napr. Netflix, Spotify, Xbox Game Pass.");
        toolTip.SetToolTip(cmbKategoria, "Kategória zo zoznamu alebo vlastná napísaná kategória.");
        toolTip.SetToolTip(cmbPlatba, "Karta alebo služba, cez ktorú sa predplatné platí. Dá sa napísať aj vlastná.");
        toolTip.SetToolTip(numCena, "Suma, ktorá sa zaplatí za jedno obdobie.");
        toolTip.SetToolTip(cmbObdobie, "Ako často sa platba opakuje.");
        toolTip.SetToolTip(dtpDalsiaPlatba, "Dátum, kedy budú najbližšie strhnuté peniaze.");
        toolTip.SetToolTip(txtPoznamka, "Poznámka sa zobrazí po prejdení myšou nad riadkom v tabuľke.");
        toolTip.SetToolTip(btnPridat, "Pridá nové predplatné do zoznamu.");
        toolTip.SetToolTip(btnUpravit, "Uloží zmeny predplatného vybraného v tabuľke.");
        toolTip.SetToolTip(btnVymazat, "Vymaže predplatné vybrané v tabuľke.");
        toolTip.SetToolTip(btnVycistit, "Vyprázdni formulár a zruší výber.");
        toolTip.SetToolTip(chkPozastavene, "Pozastavené predplatné zostane v zozname, ale nezapočíta sa do súčtov ani pripomienok.");
        toolTip.SetToolTip(txtHladat, "Tabuľka sa filtruje priebežne počas písania.");
        toolTip.SetToolTip(btnExport, "Uloží celý zoznam do súboru, ktorý sa dá otvoriť v Exceli.");
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(243, 244, 246);
        ClientSize = new Size(1100, 650);
        Controls.Add(pnlObsah);
        Controls.Add(pnlFormular);
        Controls.Add(pnlHlavicka);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9.75F);
        MinimumSize = new Size(1080, 690);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Správca predplatných";
        Load += Form1_Load;
        Shown += Form1_Shown;
        pnlHlavicka.ResumeLayout(false);
        pnlHlavicka.PerformLayout();
        pnlFormular.ResumeLayout(false);
        pnlFormular.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numCena).EndInit();
        pnlObsah.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPredplatne).EndInit();
        pnlNastroje.ResumeLayout(false);
        pnlNastroje.PerformLayout();
        pnlKarty.ResumeLayout(false);
        pnlKartaMesacne.ResumeLayout(false);
        pnlKartaMesacne.PerformLayout();
        pnlKartaRocne.ResumeLayout(false);
        pnlKartaRocne.PerformLayout();
        pnlKartaNajblizsia.ResumeLayout(false);
        pnlKartaNajblizsia.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHlavicka;
    private Label lblTitulok;
    private Label lblPodtitul;
    private Panel pnlFormular;
    private Label lblNadpisFormulara;
    private Label lblNazov;
    private TextBox txtNazov;
    private Label lblKategoria;
    private ComboBox cmbKategoria;
    private Label lblPlatba;
    private ComboBox cmbPlatba;
    private Label lblCena;
    private NumericUpDown numCena;
    private Label lblObdobie;
    private ComboBox cmbObdobie;
    private Label lblDatum;
    private DateTimePicker dtpDalsiaPlatba;
    private Label lblPoznamka;
    private TextBox txtPoznamka;
    private Button btnPridat;
    private Button btnUpravit;
    private Button btnVymazat;
    private Button btnVycistit;
    private Panel pnlObsah;
    private DataGridView dgvPredplatne;
    private DataGridViewTextBoxColumn colNazov;
    private DataGridViewTextBoxColumn colKategoria;
    private DataGridViewTextBoxColumn colPlatba;
    private DataGridViewTextBoxColumn colCena;
    private DataGridViewTextBoxColumn colObdobie;
    private DataGridViewTextBoxColumn colMesacne;
    private DataGridViewTextBoxColumn colDatum;
    private DataGridViewTextBoxColumn colZostava;
    private Panel pnlKarty;
    private Panel pnlKartaMesacne;
    private Label lblMesacneNadpis;
    private Label lblMesacneHodnota;
    private Panel pnlKartaRocne;
    private Label lblRocneNadpis;
    private Label lblRocneHodnota;
    private Panel pnlKartaNajblizsia;
    private Label lblNajblizsiaNadpis;
    private Label lblNajblizsiaHodnota;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStav;
    private ErrorProvider errorProvider;
    private ToolTip toolTip;
    private CheckBox chkPozastavene;
    private Panel pnlNastroje;
    private TextBox txtHladat;
    private Button btnExport;
    private SaveFileDialog saveFileDialog;
}
