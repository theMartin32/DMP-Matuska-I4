using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminZahrady.xaml
    /// </summary>
    public partial class AdminZahrady : Window
    {
        public AdminZahrady()
        {
            InitializeComponent(); // Inicializace UI prvků

            // Načtení dat z databáze
            NacistData();
            NacistOsady();
            NacistNajemce();
            NacistPodnajemce();
            NacistUsekare();

            // Ve výchozím stavu je výběr podnájemce skrytý
            Podnajemce.Visibility = Visibility.Hidden;
            cbPodnajemci.Visibility = Visibility.Hidden;

            // Napojení dat na DataGrid
            dgData.ItemsSource = data;
            dgData.SetValue(Grid.ColumnSpanProperty, 1);

            // Nastavení okna podle zvolené funkce
            if (Admin.Funkce == "Pridat")
            {
                btnProvest.Content = "Přidat";
            }
            else if (Admin.Funkce == "Zobrazit")
            {
                // V režimu Zobrazit se schovají všechny vstupní prvky
                Id.Visibility = Visibility.Hidden;
                tbIdZahrady.Visibility = Visibility.Hidden;

                pocetClenu.Visibility = Visibility.Hidden;
                tbPocetClenu.Visibility = Visibility.Hidden;

                rozloha.Visibility = Visibility.Hidden;
                tbRozloha.Visibility = Visibility.Hidden;

                vodaPocatek.Visibility = Visibility.Hidden;
                tbVodaPocatek.Visibility = Visibility.Hidden;

                vodaKonec.Visibility = Visibility.Hidden;
                tbVodaKonec.Visibility = Visibility.Hidden;

                preplatky.Visibility = Visibility.Hidden;
                tbPreplatky.Visibility = Visibility.Hidden;

                nedoplatky.Visibility = Visibility.Hidden;
                tbNedoplatky.Visibility = Visibility.Hidden;

                Osada.Visibility = Visibility.Hidden;
                cbOsady.Visibility = Visibility.Hidden;

                Najemce.Visibility = Visibility.Hidden;
                cbNajemci.Visibility = Visibility.Hidden;

                JePodnajemce.Visibility = Visibility.Hidden;
                cbJePodnajemce.Visibility = Visibility.Hidden;
                cbPodnajemci.Visibility = Visibility.Hidden;

                Podnajemce.Visibility = Visibility.Hidden;
                cbPodnajemci.Visibility = Visibility.Hidden;

                Usekar.Visibility = Visibility.Hidden;
                cbUsekari.Visibility = Visibility.Hidden;

                btnProvest.Visibility = Visibility.Hidden;

                // DataGrid zabere oba sloupce
                dgData.SetValue(Grid.ColumnSpanProperty, 2);
            }
            else if (Admin.Funkce == "Upravit")
            {
                btnProvest.Content = "Upravit";
            }
            else if (Admin.Funkce == "Smazat")
            {
                btnProvest.Content = "Smazat";
            }
        }

        // Připojovací řetězec k databázi
        string pripojovaciRetezec = $@"Server=dmp-matuska-ms-d727.f.aivencloud.com;Port=28575;Database=defaultdb;User ID=avnadmin;Password=AVNS_7M0AKfZBuDrJ7hxb2J0;SslMode=Required;";

        // Seznam zahrad pro DataGrid
        List<AdminZahradyTrida> data = new List<AdminZahradyTrida>();

        // Seznam osad
        List<AdminOsadaTrida> osady = new List<AdminOsadaTrida>();

        // Seznam nájemců
        List<AdminNajemciTrida> najemci = new List<AdminNajemciTrida>();

        // Seznam jmen nájemců pro ComboBox
        List<string> najemciJmena = new List<string>();

        // Seznam podnájemců
        List<AdminPodnajemciTrida> podnajemci = new List<AdminPodnajemciTrida>();

        // Seznam jmen podnájemců pro ComboBox
        List<string> podnajemciJmena = new List<string>();

        // Pomocná proměnná, jestli má zahrada podnájemce
        bool jePodnajemce = false;

        // Seznam úsekářů
        List<AdminUsekarTrida> usekari = new List<AdminUsekarTrida>();

        // Seznam jmen úsekářů pro ComboBox
        List<string> usekariJmena = new List<string>();

        // Tlačítko zpět
        private void btnZpet_Click(object sender, RoutedEventArgs e)
        {
            AdminVyber oknow = new AdminVyber();
            this.Close(); // Zavře aktuální okno
            oknow.Show(); // Otevře okno výběru
        }

        // Hlavní tlačítko Proveď
        private void btnProvest_Click(object sender, RoutedEventArgs e)
        {
            if (Admin.Funkce == "Pridat")
            {
                // Funkce pro přidání zahrady
                PridatZahradu();
                ObnovitData();
            }
            else if (Admin.Funkce == "Upravit")
            {
                // Funkce pro úpravu zahrady
                UpravitZahradu();
                ObnovitData();
            }
            else if (Admin.Funkce == "Smazat")
            {
                // Funkce pro smazání zahrady
                var potvrzeni = MessageBox.Show(
                "Opravdu chcete smazat zahradu?",
                "Potvrzení",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

                if (potvrzeni != MessageBoxResult.Yes)
                    return;
                SmazatZahradu();
                ObnovitData();
            }
        }

        // Reakce na výběr řádku v DataGridu
        private void dgData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Jen v režimu Upravit nebo Zobrazit
            if (Admin.Funkce == "Upravit" || Admin.Funkce == "Zobrazit")
            {
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    if (dgData.SelectedItem == null)
                        return;

                    // Získání vybrané položky
                    var vybrany = (AdminZahradyTrida)dgData.SelectedItem;
                    long Id = vybrany.Id;

                    pripojeni.Open();

                    // Načtení detailu zahrady z databáze
                    string textPrikazu = "SELECT * FROM Zahrada WHERE Id = @Id";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@Id", Id);

                    using (MySqlDataReader cteni = prikaz.ExecuteReader())
                    {
                        while (cteni.Read())
                        {
                            // Naplnění textboxů daty
                            tbIdZahrady.Text = cteni["Id"].ToString();
                            tbPocetClenu.Text = cteni["PocetClenu"].ToString();
                            tbRozloha.Text = cteni["Rozloha"].ToString();
                            tbVodaPocatek.Text = cteni["VodaPocatek"].ToString();
                            tbVodaKonec.Text = cteni["VodaKonec"].ToString();
                            tbPreplatky.Text = cteni["Preplatky"].ToString();
                            tbNedoplatky.Text = cteni["Nedoplatky"].ToString();
                            if (cteni["FK_IdPodnajemce"] != DBNull.Value)
                            {
                                cbJePodnajemce.IsChecked = true;
                                cbPodnajemci.Visibility = Visibility.Visible;
                                Podnajemce.Visibility = Visibility.Visible;

                                int podnajemceId = (int)cteni["FK_IdPodnajemce"];
                                foreach (var item in podnajemci)
                                {
                                    if (item.Id == podnajemceId)
                                    {
                                        cbPodnajemci.SelectedItem = item.Jmeno + " " + item.Prijmeni;
                                        break;
                                    }
                                }
                            }
                            int najemceId = (int)cteni["FK_IdNajemce"];
                            foreach (var item in najemci)
                            {
                                if (item.Id == najemceId)
                                {
                                    cbNajemci.SelectedItem = item.Jmeno + " " + item.Prijmeni;
                                    break;
                                }
                            }
                            int osadaId = (int)cteni["FK_Osada"];
                            foreach (var item in osady)
                            {
                                if (item.Id == osadaId)
                                {
                                    cbOsady.SelectedItem = item.Varianta;
                                }
                            }
                            int usekarId = (int)cteni["FK_IdUsekar"];
                            foreach (var item in usekari)
                            {
                                if (item.Id == usekarId)
                                {
                                    cbUsekari.SelectedItem = item.Jmeno + " " + item.Prijmeni;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }

        // Načtení všech zahrad z databáze
        private void NacistData()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();
                string textPrikazu = @"SELECT
                    z.Id,
                    z.PocetClenu,
                    z.Rozloha,
                    a.NajemKcM2 AS NajemKcM2,
                    z.NajemKcCelkem,
                    a.CenaVodyM3 AS CenaVodyM3,
                    z.VodaPocatek,
                    z.VodaKonec,
                    z.SpotrebaVody,
                    z.SpotrebaKc,
                    a.UnikVodyKc AS UnikVody,
                    a.PSVKc AS PSVKc,
                    z.VodaKcCelkem,
                    z.ClenskyPrispevek,
                    z.ClenskyPrispevekCelkem,
                    z.OrganizacniPrispevek,
                    z.OsadniPrispevek,
                    z.Preplatky,
                    z.Nedoplatky,
                    z.CelkemKc,
                    CONCAT(n.Jmeno, ' ', n.Prijmeni) AS NajemceJmeno,
                    CONCAT(p.Jmeno, ' ', p.Prijmeni) AS PodnajemceJmeno,
                    CONCAT(u.Jmeno, ' ', u.Prijmeni) AS UsekarJmeno,
                    o.Varianta AS OsadaNazev
                FROM Zahrada z
                LEFT JOIN AdminUprava a ON z.FK_NajemKcM2 = a.Id
                LEFT JOIN Najemce n ON z.FK_IdNajemce = n.Id
                LEFT JOIN Podnajemce p ON z.FK_IdPodnajemce = p.Id
                LEFT JOIN Usekar u ON z.FK_IdUsekar = u.Id
                LEFT JOIN Osada o ON z.FK_Osada = o.Id;";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        // Přidání záznamu do seznamu
                        data.Add(new AdminZahradyTrida
                        {
                            Id = (long)cteni["Id"],
                            PocetClenu = Convert.ToInt32(cteni["PocetClenu"]),
                            Rozloha = Convert.ToSingle(cteni["Rozloha"]),
                            NajemKcM2 = Convert.ToSingle(cteni["NajemKcM2"]),
                            NajemCelkem = Convert.ToSingle(cteni["NajemKcCelkem"]),
                            CenaVodyM3 = Convert.ToSingle(cteni["CenaVodyM3"]),
                            VodaPocatek = Convert.ToSingle(cteni["VodaPocatek"]),
                            VodaKonec = Convert.ToSingle(cteni["VodaKonec"]),
                            SpotrebaVody = Convert.ToSingle(cteni["SpotrebaVody"]),
                            SpotrebaKc = Convert.ToSingle(cteni["SpotrebaKc"]),
                            UnikVody = Convert.ToSingle(cteni["UnikVody"]),
                            PSVKc = Convert.ToSingle(cteni["PSVKc"]),
                            VodaKcCelkem = Convert.ToSingle(cteni["VodaKcCelkem"]),
                            ClenskyPrispevek = Convert.ToInt32(cteni["ClenskyPrispevek"]),
                            ClenskyPrispevekCelkem = Convert.ToInt32(cteni["ClenskyPrispevekCelkem"]),
                            OrganizacniPrispevek = Convert.ToInt32(cteni["OrganizacniPrispevek"]),
                            OsadniPrispevek = Convert.ToInt32(cteni["OsadniPrispevek"]),
                            OsadaNazev = cteni["OsadaNazev"].ToString(),
                            Preplatky = Convert.ToSingle(cteni["Preplatky"]),
                            Nedoplatky = Convert.ToSingle(cteni["Nedoplatky"]),
                            CelkemKc = Convert.ToSingle(cteni["CelkemKc"]),
                            NajemceJmeno = cteni["NajemceJmeno"].ToString(),
                            PodnajemceJmeno = cteni["PodnajemceJmeno"] == DBNull.Value ? "" : cteni["PodnajemceJmeno"].ToString(),
                            UsekarJmeno = cteni["UsekarJmeno"].ToString()
                        });
                    }
                }
            }
        }

        // Obnovení dat v DataGridu
        private void ObnovitData()
        {
            data.Clear();
            NacistData();
            dgData.ItemsSource = null;
            dgData.ItemsSource = data;
        }

        // Načtení osad
        private void NacistOsady()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM Osada";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        osady.Add(new AdminOsadaTrida
                        {
                            Id = cteni.GetInt32(0),
                            Varianta = cteni.GetString(1)
                        });
                    }
                }
            }

            // Naplnění ComboBoxu názvy osad
            cbOsady.ItemsSource = null;
            foreach (var item in osady)
            {
                cbOsady.Items.Add(item.Varianta);
            }
        }

        // Načtení nájemců
        private void NacistNajemce()
        {
            string najemciCeleJmeno = "";

            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM Najemce";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        najemci.Add(new AdminNajemciTrida
                        {
                            Id = cteni.GetInt32(0),
                            Jmeno = cteni.GetString(1),
                            Prijmeni = cteni.GetString(2)
                        });

                        najemciCeleJmeno = cteni.GetString(1) + " " + cteni.GetString(2);
                        najemciJmena.Add(najemciCeleJmeno);
                    }
                }

                // Naplnění ComboBoxu jmény nájemců
                cbNajemci.ItemsSource = null;
                foreach (var item in najemciJmena)
                {
                    cbNajemci.Items.Add(item);
                }
            }
        }

        // Načtení podnájemců
        private void NacistPodnajemce()
        {
            string podnajemciCeleJmeno = "";

            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM Podnajemce";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        podnajemci.Add(new AdminPodnajemciTrida
                        {
                            Id = cteni.GetInt32(0),
                            Jmeno = cteni.GetString(1),
                            Prijmeni = cteni.GetString(2)
                        });

                        podnajemciCeleJmeno = cteni.GetString(1) + " " + cteni.GetString(2);
                        podnajemciJmena.Add(podnajemciCeleJmeno);
                    }
                }

                // Nulování a naplnění ComboBoxu jmény podnájemců
                cbPodnajemci.ItemsSource = null;
                foreach (var item in podnajemciJmena)
                {
                    cbPodnajemci.Items.Add(item);
                }
            }
        }

        // Načtení úsekářů
        private void NacistUsekare()
        {
            string usekariCeleJmeno = "";

            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM Usekar";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        usekari.Add(new AdminUsekarTrida
                        {
                            Id = cteni.GetInt32(0),
                            Jmeno = cteni.GetString(1),
                            Prijmeni = cteni.GetString(2),
                            IdUsek = cteni.GetInt32(3)
                        });

                        usekariCeleJmeno = cteni.GetString(1) + " " + cteni.GetString(2);
                        usekariJmena.Add(usekariCeleJmeno);
                    }

                    // Naplnění ComboBoxu jmény úsekářů
                    cbUsekari.ItemsSource = null;
                    foreach (var item in usekariJmena)
                    {
                        cbUsekari.Items.Add(item);
                    }
                }
            }
        }

        // Přidání nové zahrady
        private void PridatZahradu()
        {
            // Proměnné pro výpočet výsledných hodnot
            double NajemM2 = 0, CenaVody = 0, SpotrebaVody = 0, SpotrebaKc = 0, UnikVody = 0, PSV = 0, Clensky = 0, ClenskyCelkem = 0,
                   Organizacni = 0, Osadni = 0, Najem = 0, Voda = 0, Celkem = 0;

            int adminUpravaId = 0, osadaId = 0, najemceId = 0, podnajemceId = 0, usekarId = 0;

            // Najdi vybranou osadu
            foreach (var item in osady)
                if (cbOsady.SelectedValue?.ToString().Trim() == item.Varianta.Trim())
                    osadaId = item.Id;

            // Najdi vybraného nájemce
            foreach (var item in najemci)
                if (cbNajemci.SelectedItem?.ToString() == (item.Jmeno + " " + item.Prijmeni))
                    najemceId = item.Id;

            // Najdi vybraného podnájemce
            foreach (var item in podnajemci)
                if (cbPodnajemci.SelectedItem?.ToString() == (item.Jmeno + " " + item.Prijmeni))
                    podnajemceId = item.Id;

            // Najdi vybraného úsekáře
            foreach (var item in usekari)
                if (cbUsekari.SelectedItem?.ToString() == (item.Jmeno + " " + item.Prijmeni))
                    usekarId = item.Id;

            // Načti hodnoty z AdminUprava
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM AdminUprava WHERE IdOsada = @Id";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", osadaId);
                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    if (cteni.Read())
                    {
                        adminUpravaId = (int)cteni["Id"];
                        NajemM2 = (double)cteni["NajemKcM2"];
                        CenaVody = (double)cteni["CenaVodyM3"];
                        UnikVody = (double)cteni["UnikVodyKc"];
                        PSV = (double)cteni["PSVKc"];
                        Clensky = (int)cteni["ClenskyPrispevek"];
                        Organizacni = (int)cteni["OrganizacniPrispevek"];
                        Osadni = (int)cteni["OsadniPrispevek"];
                    }
                    else
                    {
                        MessageBox.Show("Pro tuto osadu neexistují data pro výpočet! Vytvořte je prosím.");
                        return;
                    }
                }
            }

            // Kontroly vstupů
            if (!long.TryParse(tbIdZahrady.Text, out long tbId))
            {
                MessageBox.Show("Neplatné ID! Musí být kladné celé číslo.");
                return;
            }

            foreach (var item in data)
            {
                if (item.Id == tbId)
                {
                    MessageBox.Show("Číslo zahrady musí bít unikátní");
                    return;
                }
            }

            if (!double.TryParse(tbRozloha.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out double rozloha))
            {
                MessageBox.Show("Neplatná rozloha!");
                return;
            }

            if (!double.TryParse(tbVodaPocatek.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double vodaPocatek))
            {
                MessageBox.Show("Neplatná počáteční voda!");
                return;
            }

            if (!double.TryParse(tbVodaKonec.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double vodaKonec))
            {
                MessageBox.Show("Neplatná koncová voda!");
                return;
            }

            if (!int.TryParse(tbPocetClenu.Text, out int pocetClenu))
            {
                MessageBox.Show("Neplatný počet členů!");
                return;
            }

            if (!double.TryParse(tbPreplatky.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double preplatky))
                preplatky = 0;

            if (!double.TryParse(tbNedoplatky.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double nedoplatky))
                nedoplatky = 0;

            if (cbNajemci.SelectedItem == null)
            {
                MessageBox.Show("Vyberte prosím nájemce.");
                return;
            }

            if (cbOsady.SelectedItem == null)
            {
                MessageBox.Show("Vyberte prosím osadu.");
                return;
            }

            if (cbPodnajemci.SelectedItem == null && (bool)cbJePodnajemce.IsChecked)
            {
                MessageBox.Show("Vyberte prosím podnájemce, nebo zrušte zatržení 'Je podnájemce'.");
                return;
            }

            if (cbUsekari.SelectedItem == null)
            {
                MessageBox.Show("Vyberte prosím úsekáře.");
                return;
            }

            if (vodaKonec < vodaPocatek)
            {
                MessageBox.Show("Konečný stav vody nemůže být menší, než počáteční");
                return;
            }


            // Výpočty
            Najem = NajemM2 * rozloha;
            SpotrebaVody = vodaKonec - vodaPocatek;
            SpotrebaKc = SpotrebaVody * CenaVody;
            Voda = SpotrebaKc + PSV + UnikVody;
            ClenskyCelkem = Clensky * pocetClenu;
            Celkem = Najem + Voda + ClenskyCelkem + Organizacni + Osadni - preplatky + nedoplatky;

            // INSERT do databáze
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = @"INSERT INTO Zahrada " +
                                    "(Id, PocetClenu, Rozloha, FK_NajemKcM2, NajemKcCelkem, FK_CenaVodyM3, VodaPocatek, VodaKonec, SpotrebaVody, SpotrebaKc, FK_UnikVodyKc, FK_PSVKc, VodaKcCelkem, ClenskyPrispevek, ClenskyPrispevekCelkem, OrganizacniPrispevek, OsadniPrispevek, FK_Osada, Preplatky, Nedoplatky, CelkemKc, FK_IdNajemce, FK_IdPodnajemce, FK_IdUsekar) " +
                                    "VALUES (@Id, @PocetClenu, @Rozloha, @FK_NajemKcM2, @NajemKcCelkem, @FK_CenaVodyM3, @VodaPocatek, @VodaKonec, @SpotrebaVody, @SpotrebaKc, @FK_UnikVodyKc, @FK_PSVKc, @VodaKcCelkem, @ClenskyPrispevek, @ClenskyPrispevekCelkem, @OrganizacniPrispevek, @OsadniPrispevek, @FK_Osada, @Preplatky, @Nedoplatky, @CelkemKc, @FK_IdNajemce, @FK_IdPodnajemce, @FK_IdUsekar) ";

                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.Add("@Id", MySqlDbType.Int64).Value = tbId;
                prikaz.Parameters.Add("@PocetClenu", MySqlDbType.Int16).Value = pocetClenu;
                prikaz.Parameters.Add("@Rozloha", MySqlDbType.Float).Value = rozloha;
                prikaz.Parameters.Add("@FK_NajemKcM2", MySqlDbType.Int16).Value = adminUpravaId;
                prikaz.Parameters.Add("@NajemKcCelkem", MySqlDbType.Float).Value = Najem;
                prikaz.Parameters.Add("@FK_CenaVodyM3", MySqlDbType.Int16).Value = adminUpravaId;
                prikaz.Parameters.Add("@VodaPocatek", MySqlDbType.Float).Value = vodaPocatek;
                prikaz.Parameters.Add("@VodaKonec", MySqlDbType.Float).Value = vodaKonec;
                prikaz.Parameters.Add("@SpotrebaVody", MySqlDbType.Float).Value = SpotrebaVody;
                prikaz.Parameters.Add("@SpotrebaKc", MySqlDbType.Float).Value = SpotrebaKc;
                prikaz.Parameters.Add("@FK_UnikVodyKc", MySqlDbType.Int16).Value = adminUpravaId;
                prikaz.Parameters.Add("@FK_PSVKc", MySqlDbType.Int16).Value = adminUpravaId;
                prikaz.Parameters.Add("@VodaKcCelkem", MySqlDbType.Float).Value = Voda;
                prikaz.Parameters.Add("@ClenskyPrispevek", MySqlDbType.Int16).Value = (int)Clensky;
                prikaz.Parameters.Add("@ClenskyPrispevekCelkem", MySqlDbType.Int16).Value = (int)ClenskyCelkem;
                prikaz.Parameters.Add("@OrganizacniPrispevek", MySqlDbType.Int16).Value = (int)Organizacni;
                prikaz.Parameters.Add("@OsadniPrispevek", MySqlDbType.Int16).Value = (int)Osadni;
                prikaz.Parameters.Add("@FK_Osada", MySqlDbType.Int16).Value = osadaId;
                prikaz.Parameters.Add("@Preplatky", MySqlDbType.Float).Value = preplatky;
                prikaz.Parameters.Add("@Nedoplatky", MySqlDbType.Float).Value = nedoplatky;
                prikaz.Parameters.Add("@CelkemKc", MySqlDbType.Float).Value = Celkem;
                prikaz.Parameters.Add("@FK_IdNajemce", MySqlDbType.Int16).Value = najemceId;

                // Pokud je zatržené, uloží podnájemce
                if (cbJePodnajemce.IsChecked == true)
                    prikaz.Parameters.Add("@FK_IdPodnajemce", MySqlDbType.Int16).Value = podnajemceId;

                // Pokud není zatržené, uloží NULL
                if (cbJePodnajemce.IsChecked == false)
                    prikaz.Parameters.Add("FK_IdPodnajemce", MySqlDbType.Int32).Value = DBNull.Value;

                prikaz.Parameters.Add("@FK_IdUsekar", MySqlDbType.Int16).Value = usekarId;
                prikaz.ExecuteNonQuery();
            }
            MessageBox.Show("Zahrada úspěšně přidána!");
        }

        // Úprava zahrady
        private void UpravitZahradu()
        {
            // Proměnné pro výpočet
            double NajemM2 = 0, CenaVody = 0, SpotrebaVody = 0, SpotrebaKc = 0, UnikVody = 0, PSV = 0, Clensky = 0, ClenskyCelkem = 0,
                   Organizacni = 0, Osadni = 0, Najem = 0, Voda = 0, Celkem = 0;

            int adminUpravaId = 0, osadaId = 0, najemceId = 0, podnajemceId = 0, usekarId = 0;

            // Najdi vybranou osadu
            foreach (var item in osady)
                if (cbOsady.SelectedValue?.ToString().Trim() == item.Varianta.Trim())
                    osadaId = item.Id;

            // Najdi vybraného nájemce
            foreach (var item in najemci)
                if (cbNajemci.SelectedItem?.ToString() == (item.Jmeno + " " + item.Prijmeni))
                    najemceId = item.Id;

            // Najdi vybraného podnájemce
            foreach (var item in podnajemci)
                if (cbPodnajemci.SelectedItem?.ToString() == (item.Jmeno + " " + item.Prijmeni))
                    podnajemceId = item.Id;

            // Najdi vybraného úsekáře
            foreach (var item in usekari)
                if (cbUsekari.SelectedItem?.ToString() == (item.Jmeno + " " + item.Prijmeni))
                    usekarId = item.Id;

            // Načti hodnoty z AdminUprava
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM AdminUprava WHERE IdOsada = @Id";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", osadaId);
                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    if (cteni.Read())
                    {
                        adminUpravaId = (int)cteni["Id"];
                        NajemM2 = (double)cteni["NajemKcM2"];
                        CenaVody = (double)cteni["CenaVodyM3"];
                        UnikVody = (double)cteni["UnikVodyKc"];
                        PSV = (double)cteni["PSVKc"];
                        Clensky = (int)cteni["ClenskyPrispevek"];
                        Organizacni = (int)cteni["OrganizacniPrispevek"];
                        Osadni = (int)cteni["OsadniPrispevek"];
                    }
                    else
                    {
                        MessageBox.Show("Pro tuto osadu neexistují data pro výpočet! Vytvořte je prosím.");
                        return;
                    }
                }
            }

            // Kontroly vstupů
            if (!long.TryParse(tbIdZahrady.Text, out long tbId))
            {
                MessageBox.Show("Neplatné ID! Musí být kladné celé číslo.");
                return;
            }

            if (!double.TryParse(tbRozloha.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out double rozloha))
            {
                MessageBox.Show("Neplatná rozloha!");
                return;
            }

            if (!double.TryParse(tbVodaPocatek.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double vodaPocatek))
            {
                MessageBox.Show("Neplatná počáteční voda!");
                return;
            }

            if (!double.TryParse(tbVodaKonec.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double vodaKonec))
            {
                MessageBox.Show("Neplatná koncová voda!");
                return;
            }

            if (!int.TryParse(tbPocetClenu.Text, out int pocetClenu))
            {
                MessageBox.Show("Neplatný počet členů!");
                return;
            }

            if (!double.TryParse(tbPreplatky.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double preplatky))
                preplatky = 0;

            if (!double.TryParse(tbNedoplatky.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double nedoplatky))
                nedoplatky = 0;

            if (cbNajemci.SelectedItem == null)
            {
                MessageBox.Show("Vyberte prosím nájemce.");
                return;
            }

            if (cbOsady.SelectedItem == null)
            {
                MessageBox.Show("Vyberte prosím osadu.");
                return;
            }

            if (cbPodnajemci.SelectedItem == null && (bool)cbJePodnajemce.IsChecked)
            {
                MessageBox.Show("Vyberte prosím podnájemce, nebo zrušte zatržení 'Je podnájemce'.");
                return;
            }

            if (cbUsekari.SelectedItem == null)
            {
                MessageBox.Show("Vyberte prosím úsekáře.");
                return;
            }

            if (vodaKonec < vodaPocatek)
            {
                MessageBox.Show("Konečný stav vody nemůže být menší, než počáteční");
                return;
            }

            // Výpočty
            Najem = NajemM2 * rozloha;
            SpotrebaVody = vodaKonec - vodaPocatek;
            SpotrebaKc = SpotrebaVody * CenaVody;
            Voda = SpotrebaKc + PSV + UnikVody;
            ClenskyCelkem = Clensky * pocetClenu;
            Celkem = Najem + Voda + ClenskyCelkem + Organizacni + Osadni - preplatky + nedoplatky;

            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                // Poté vloží nový upravený záznam
                string textPrikazu = @"UPDATE Zahrada
                                    SET PocetClenu = @PocetClenu,
                                        Rozloha = @Rozloha,
                                        FK_NajemKcM2 = @FK_NajemKcM2,
                                        NajemKcCelkem = @NajemKcCelkem,
                                        FK_CenaVodyM3 = @FK_CenaVodyM3,
                                        VodaPocatek = @VodaPocatek,
                                        VodaKonec = @VodaKonec,
                                        SpotrebaVody = @SpotrebaVody,
                                        SpotrebaKc = @SpotrebaKc,
                                        FK_UnikVodyKc = @FK_UnikVodyKc,
                                        FK_PSVKc = @FK_PSVKc,
                                        VodaKcCelkem = @VodaKcCelkem,
                                        ClenskyPrispevek = @ClenskyPrispevek,
                                        ClenskyPrispevekCelkem = @ClenskyPrispevekCelkem,
                                        OrganizacniPrispevek = @OrganizacniPrispevek,
                                        OsadniPrispevek = @OsadniPrispevek,
                                        FK_Osada = @FK_Osada,
                                        Preplatky = @Preplatky,
                                        Nedoplatky = @Nedoplatky,
                                        CelkemKc = @CelkemKc,
                                        FK_IdNajemce = @FK_IdNajemce,
                                        FK_IdPodnajemce = @FK_IdPodnajemce,
                                        FK_IdUsekar = @FK_IdUsekar
                                    WHERE Id = @Id"; 
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.Add("@Id", MySqlDbType.Int64).Value = tbId;
                prikaz.Parameters.Add("@PocetClenu", MySqlDbType.Int16).Value = pocetClenu;
                prikaz.Parameters.Add("@Rozloha", MySqlDbType.Float).Value = rozloha;
                prikaz.Parameters.Add("@FK_NajemKcM2", MySqlDbType.Int16).Value = adminUpravaId;
                prikaz.Parameters.Add("@NajemKcCelkem", MySqlDbType.Float).Value = Najem;
                prikaz.Parameters.Add("@FK_CenaVodyM3", MySqlDbType.Int16).Value = adminUpravaId;
                prikaz.Parameters.Add("@VodaPocatek", MySqlDbType.Float).Value = vodaPocatek;
                prikaz.Parameters.Add("@VodaKonec", MySqlDbType.Float).Value = vodaKonec;
                prikaz.Parameters.Add("@SpotrebaVody", MySqlDbType.Float).Value = SpotrebaVody;
                prikaz.Parameters.Add("@SpotrebaKc", MySqlDbType.Float).Value = SpotrebaKc;
                prikaz.Parameters.Add("@FK_UnikVodyKc", MySqlDbType.Int16).Value = adminUpravaId;
                prikaz.Parameters.Add("@FK_PSVKc", MySqlDbType.Int16).Value = adminUpravaId;
                prikaz.Parameters.Add("@VodaKcCelkem", MySqlDbType.Float).Value = Voda;
                prikaz.Parameters.Add("@ClenskyPrispevek", MySqlDbType.Int16).Value = (int)Clensky;
                prikaz.Parameters.Add("@ClenskyPrispevekCelkem", MySqlDbType.Int16).Value = (int)ClenskyCelkem;
                prikaz.Parameters.Add("@OrganizacniPrispevek", MySqlDbType.Int16).Value = (int)Organizacni;
                prikaz.Parameters.Add("@OsadniPrispevek", MySqlDbType.Int16).Value = (int)Osadni;
                prikaz.Parameters.Add("@FK_Osada", MySqlDbType.Int16).Value = osadaId;
                prikaz.Parameters.Add("@Preplatky", MySqlDbType.Float).Value = preplatky;
                prikaz.Parameters.Add("@Nedoplatky", MySqlDbType.Float).Value = nedoplatky;
                prikaz.Parameters.Add("@CelkemKc", MySqlDbType.Float).Value = Celkem;
                prikaz.Parameters.Add("@FK_IdNajemce", MySqlDbType.Int16).Value = najemceId;

                if (cbJePodnajemce.IsChecked == true)
                    prikaz.Parameters.Add("@FK_IdPodnajemce", MySqlDbType.Int16).Value = podnajemceId;

                if (cbJePodnajemce.IsChecked == false)
                    prikaz.Parameters.Add("FK_IdPodnajemce", MySqlDbType.Int32).Value = DBNull.Value;

                prikaz.Parameters.Add("@FK_IdUsekar", MySqlDbType.Int16).Value = usekarId;
                prikaz.ExecuteNonQuery();
            }
            MessageBox.Show("Zahrada úspěšně upravena!");
        }

        // Smazání zahrady
        private void SmazatZahradu()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                if (dgData.SelectedItem == null)
                    return;

                var vybrany = (AdminZahradyTrida)dgData.SelectedItem;
                long Id = vybrany.Id;

                // Nejprve smaže účet s odpovídajícím variabilním symbolem
                string textPrikazu = "DELETE FROM Ucet WHERE VariabilniSymbol = @Id";
                MySqlCommand prikaz = new(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", Id);
                prikaz.ExecuteNonQuery();

                // Poté smaže samotnou zahradu
                textPrikazu = "DELETE FROM Zahrada WHERE Id = @Id";
                prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", Id);
                prikaz.ExecuteNonQuery();

                MessageBox.Show("Zahrada úspěšně smazána!");
            }
        }

        // Přepis názvů sloupců v DataGridu
        private void dgData_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Column.Header = "Číslo zahrady";
                    break;
                case "PocetClenu":
                    e.Column.Header = "Počet členů";
                    break;
                case "Rozloha":
                    e.Column.Header = "Rozloha (m²)";
                    break;
                case "NajemKcM2":
                    e.Column.Header = "Nájem Kč/m²";
                    break;
                case "NajemKcCelkem":
                    e.Column.Header = "Nájem celkem (Kč)";
                    break;
                case "CenaVodyM3":
                    e.Column.Header = "Cena vody Kč/m³";
                    break;
                case "VodaPocatek":
                    e.Column.Header = "Voda počátek (m³)";
                    break;
                case "VodaKonec":
                    e.Column.Header = "Voda konec (m³)";
                    break;
                case "SpotrebaVody":
                    e.Column.Header = "Spotřeba vody (m³)";
                    break;
                case "SpotrebaKc":
                    e.Column.Header = "Spotřeba Kč";
                    break;
                case "UnikVody":
                    e.Column.Header = "Únik vody (Kč)";
                    break;
                case "PSVKc":
                    e.Column.Header = "PSV (Kč)";
                    break;
                case "VodaKcCelkem":
                    e.Column.Header = "Voda celkem (Kč)";
                    break;
                case "ClenskyPrispevek":
                    e.Column.Header = "Členský příspěvek (Kč)";
                    break;
                case "ClenskyPrispevekCelkem":
                    e.Column.Header = "Členský příspěvek celkem (Kč)";
                    break;
                case "OrganizacniPrispevek":
                    e.Column.Header = "Organizační příspěvek (Kč)";
                    break;
                case "OsadniPrispevek":
                    e.Column.Header = "Osadní příspěvek (Kč)";
                    break;
                case "Osada":
                    e.Cancel = true;
                    break;
                case "Preplatky":
                    e.Column.Header = "Přeplatky (Kč)";
                    break;
                case "Nedoplatky":
                    e.Column.Header = "Nedoplatky (Kč)";
                    break;
                case "CelkemKc":
                    e.Column.Header = "Celkem (Kč)";
                    break;
                case "IdNajemce":
                    e.Cancel = true;
                    break;
                case "IdPodnajemce":
                    e.Cancel = true;
                    break;
                case "Usekar":
                    e.Cancel = true;
                    break;
                case "NajemceJmeno":
                    e.Column.Header = "Nájemce";
                    break;
                case "PodnajemceJmeno":
                    e.Column.Header = "Podnájemce";
                    break;
                case "UsekarJmeno":
                    e.Column.Header = "Úsekář";
                    break;
                case "OsadaNazev":
                    e.Column.Header = "Osada";
                    break;
            }
        }

        // Zaškrtnutí checkboxu "Je podnájemce"
        private void cbJePodnajemce_Checked(object sender, RoutedEventArgs e)
        {
            Podnajemce.Visibility = Visibility.Visible;
            cbPodnajemci.Visibility = Visibility.Visible;
        }

        // Odškrtnutí checkboxu "Je podnájemce"
        private void cbJePodnajemce_Unchecked(object sender, RoutedEventArgs e)
        {
            Podnajemce.Visibility = Visibility.Hidden;
            cbPodnajemci.Visibility = Visibility.Hidden;
        }
    }
}