using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminVyuctovani.xaml
    /// </summary>
    public partial class AdminVyuctovani : Window
    {
        public AdminVyuctovani()
        {
            InitializeComponent(); // Inicializace UI prvků
            NacistData();          // Načtení dat vyúčtování z databáze
            NacistOsady();         // Načtení úseků do ComboBoxu

            dgData.ItemsSource = DataDG;      // Napojení seznamu na DataGrid
            cbIdOsada.ItemsSource = osadynazvy; // Napojení názvů úseků na ComboBox

            // Výchozí nastavení šířky levého panelu
            Grid.SetColumnSpan(LevyPanel, 1);

            // Pokud je režim pouze pro zobrazení, schovají se vstupní prvky
            if (Admin.Funkce == "Zobrazit")
            {
                NajemKcM2.Visibility = Visibility.Hidden;
                tbNajemKcM2.Visibility = Visibility.Hidden;

                CenaVodyM3.Visibility = Visibility.Hidden;
                tbCenaVodyM3.Visibility = Visibility.Hidden;

                UnikVodyKc.Visibility = Visibility.Hidden;
                tbUnikVodyKc.Visibility = Visibility.Hidden;

                PSVKc.Visibility = Visibility.Hidden;
                tbPSVKc.Visibility = Visibility.Hidden;

                ClenskyPrispevek.Visibility = Visibility.Hidden;
                tbClenskyPrispevek.Visibility = Visibility.Hidden;

                OrganizacniPrispevek.Visibility = Visibility.Hidden;
                tbOrganizacniPrispevek.Visibility = Visibility.Hidden;

                OsadniPrispevek.Visibility = Visibility.Hidden;
                tbOsadniPrispevek.Visibility = Visibility.Hidden;

                UsekText.Visibility = Visibility.Hidden;
                FKIdUsek.Visibility = Visibility.Hidden;
                cbIdOsada.Visibility = Visibility.Hidden;
                btnProvest.Visibility = Visibility.Hidden;

                // Levý panel zabere oba sloupce
                Grid.SetColumnSpan(LevyPanel, 2);
            }
        }

        // Připojovací řetězec k databázi
        string pripojovaciRetezec = $@"Server=dmp-matuska-ms-d727.f.aivencloud.com;Port=28575;Database=defaultdb;User ID=avnadmin;Password=AVNS_7M0AKfZBuDrJ7hxb2J0;SslMode=Required;";

        // Seznam dat pro DataGrid
        List<AdminVyuctovaniTrida> DataDG = new List<AdminVyuctovaniTrida>();

        // Seznam úseků
        List<AdminOsadaTrida> osady = new List<AdminOsadaTrida>();

        // Seznam názvů úseků pro ComboBox
        List<string> osadynazvy = new List<string>();

        // Tlačítko zpět
        private void btnZpet_Click(object sender, RoutedEventArgs e)
        {
            AdminVyber okno = new AdminVyber();
            this.Close(); // Zavře aktuální okno
            okno.Show();  // Otevře předchozí okno
        }

        // Hlavní tlačítko Proveď
        private void btnProvest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Kontrola, zda je vybraný úsek
                if (cbIdOsada.SelectedItem == null)
                {
                    MessageBox.Show("Vyber úsek.");
                    return;
                }

                int osadaId = 0;

                // Najde ID úseku podle názvu (poznámky)
                foreach (var item in osady)
                {
                    if (item.Varianta == cbIdOsada.SelectedItem.ToString().Trim())
                    {
                        osadaId = item.Id;
                        break;
                    }
                }

                // Pokud úsek nebyl nalezen
                if (osadaId == 0)
                {
                    MessageBox.Show("Vybraný úsek nebyl nalezen.");
                    return;
                }

                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    // Převod a kontrola vstupních hodnot typu double
                    if (!double.TryParse(tbNajemKcM2.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double najemKcM2))
                    {
                        MessageBox.Show("Neplatný formát pro nájem Kč/m2. Zadejte číslo.");
                        return;
                    }

                    if (!double.TryParse(tbCenaVodyM3.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double cenaVodyM3))
                    {
                        MessageBox.Show("Neplatný formát pro cenu vody Kč/m3. Zadejte číslo.");
                        return;
                    }

                    if (!double.TryParse(tbUnikVodyKc.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double unikVodyKc))
                    {
                        MessageBox.Show("Neplatný formát pro únik vody Kč. Zadejte číslo.");
                        return;
                    }

                    if (!double.TryParse(tbPSVKc.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double psvKc))
                    {
                        MessageBox.Show("Neplatný formát pro PSV Kč. Zadejte číslo.");
                        return;
                    }

                    // Převod a kontrola vstupních hodnot typu int
                    if (!int.TryParse(tbClenskyPrispevek.Text, out int clenskyPrispevek))
                    {
                        MessageBox.Show("Neplatný formát pro členský příspěvek. Zadejte celé číslo.");
                        return;
                    }

                    if (!int.TryParse(tbOrganizacniPrispevek.Text, out int organizacniPrispevek))
                    {
                        MessageBox.Show("Neplatný formát pro organizační příspěvek. Zadejte celé číslo.");
                        return;
                    }

                    if (!int.TryParse(tbOsadniPrispevek.Text, out int osadniPrispevek))
                    {
                        MessageBox.Show("Neplatný formát pro osadní příspěvek. Zadejte celé číslo.");
                        return;
                    }

                    if (cbIdOsada.SelectedItem == null)
                    {
                        MessageBox.Show("Vyberte osadu");
                        return;
                    }

                    // Kontrola, zda už pro daný úsek záznam existuje
                    string textPrikazu = "SELECT COUNT(*) FROM AdminUprava WHERE IdOsada = @IdOsada";
                    MySqlCommand kontrola = new MySqlCommand(textPrikazu, pripojeni);
                    kontrola.Parameters.AddWithValue("@IdOsada", osadaId);

                    long zaznam = Convert.ToInt64(kontrola.ExecuteScalar());
                    MySqlCommand prikaz;

                    // Pokud záznam neexistuje, vloží nový
                    if (zaznam == 0)
                    {
                        textPrikazu = @"INSERT INTO AdminUprava
                                (NajemKcM2, CenaVodyM3, UnikVodyKc, PSVKc, ClenskyPrispevek, OrganizacniPrispevek, OsadniPrispevek, IdOsada)
                                VALUES
                                (@Najem, @Cena, @Unik, @PSV, @Clensky, @Organizacni, @Osadni, @IdOsada)";
                    }
                    // Pokud už existuje, provede update
                    else
                    {
                        textPrikazu = @"UPDATE AdminUprava
                                SET NajemKcM2 = @Najem,
                                    CenaVodyM3 = @Cena,
                                    UnikVodyKc = @Unik,
                                    PSVKc = @PSV,
                                    ClenskyPrispevek = @Clensky,
                                    OrganizacniPrispevek = @Organizacni,
                                    OsadniPrispevek = @Osadni
                                WHERE IdOsada = @IdOsada";
                    }

                    // Společné předání parametrů pro INSERT/UPDATE
                    prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@Najem", Math.Abs(najemKcM2));
                    prikaz.Parameters.AddWithValue("@Cena", Math.Abs(cenaVodyM3));
                    prikaz.Parameters.AddWithValue("@Unik", Math.Abs(unikVodyKc));
                    prikaz.Parameters.AddWithValue("@PSV", Math.Abs(psvKc));
                    prikaz.Parameters.AddWithValue("@Clensky", Math.Abs(clenskyPrispevek));
                    prikaz.Parameters.AddWithValue("@Organizacni", Math.Abs(organizacniPrispevek));
                    prikaz.Parameters.AddWithValue("@Osadni", Math.Abs(osadniPrispevek));
                    prikaz.Parameters.AddWithValue("@IdOsada", osadaId);

                    prikaz.ExecuteNonQuery();
                }
                // Obnovení dat v DataGridu
                DataDG.Clear();
                dgData.ItemsSource = null;
                NacistData();
                dgData.ItemsSource = DataDG;
                MessageBox.Show("Data byla úspěšně uložena.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Data jsou špatně zapsána, chyba: {ex}");
            }
        }

        // Načtení všech záznamů z tabulky AdminUprava
        public void NacistData()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM AdminUprava";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        // Naplnění seznamu objekty pro DataGrid
                        DataDG.Add(new AdminVyuctovaniTrida
                        {
                            Id = Convert.ToInt32(cteni["Id"]),
                            NajemKcM2 = Convert.ToSingle(cteni["NajemKcM2"]),
                            CenaVodyM3 = Convert.ToSingle(cteni["CenaVodyM3"]),
                            UnikVodyKc = Convert.ToSingle(cteni["UnikVodyKc"]),
                            PSVKc = Convert.ToSingle(cteni["PSVKc"]),
                            ClenskyPrispevek = Convert.ToInt32(cteni["ClenskyPrispevek"]),
                            OrganizacniPrispevek = Convert.ToInt32(cteni["OrganizacniPrispevek"]),
                            OsadniPrispevek = Convert.ToInt32(cteni["OsadniPrispevek"]),
                            FK_IdOsada = Convert.ToInt32(cteni["IdOsada"])
                        });
                    }
                }
            }
        }

        // Načtení úseků z databáze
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
                        // Uložení celého objektu osady
                        osady.Add(new AdminOsadaTrida
                        {
                            Id = cteni.GetInt32(0),
                            Varianta = (string)cteni.GetValue(1)
                        });

                        // Uložení pouze názvu/poznámky pro ComboBox
                        osadynazvy.Add(cteni.GetString(1));
                    }
                }
            }
        }

        // Přepis názvů sloupců v DataGridu
        private void dgData_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Cancel = true; // ID se nebude zobrazovat
                    break;
                case "NajemKcM2":
                    e.Column.Header = "Nájem Kč/m2";
                    break;
                case "CenaVodyM3":
                    e.Column.Header = "Cena vody Kč/m3";
                    break;
                case "UnikVodyKc":
                    e.Column.Header = "Únik vody Kč";
                    break;
                case "PSVKc":
                    e.Column.Header = "PSV Kč";
                    break;
                case "ClenskyPrispevek":
                    e.Column.Header = "Členský příspěvek";
                    break;
                case "OrganizacniPrispevek":
                    e.Column.Header = "Organizační příspěvek";
                    break;
                case "OsadniPrispevek":
                    e.Column.Header = "Osadní příspěvek";
                    break;
                case "FK_IdOsada":
                    e.Column.Header = "Číslo osady";
                    break;
            }
        }
    }
}