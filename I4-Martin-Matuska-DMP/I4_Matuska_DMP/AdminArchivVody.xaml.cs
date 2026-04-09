using MySqlConnector;
using System.Windows;
using System.Windows.Controls;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminArchivVody.xaml
    /// </summary>
    public partial class AdminArchivVody : Window
    {
        public AdminArchivVody()
        {
            InitializeComponent(); // Inicializace UI
            NacistData();          // Načtení dat do ComboBoxu
        }

        // Připojovací řetězec k databázi (MySQL)
        string pripojovaciRetezec = $@"Server=dmp-matuska-ms-d727.f.aivencloud.com;Port=28575;Database=defaultdb;User ID=avnadmin;Password=AVNS_7M0AKfZBuDrJ7hxb2J0;SslMode=Required;";

        // Kolekce pro práci s daty
        List<AdminArchivVodyTrida> archiv = new();   // data z archivních tabulek
        List<AdminZahradyTrida> zahrady = new();     // aktuální data zahrad
        List<string> rok = new();                    // seznam roků (pro ComboBox)

        // Kliknutí na tlačítko "Překlopit data"
        private void btnPreklopitData_Click(object sender, RoutedEventArgs e)
        {
            string RokString = tbArchivovat.Text;

            // Kontrola vstupu – musí být číslo (rok)
            if (string.IsNullOrWhiteSpace(RokString) || !int.TryParse(RokString, out int Rok))
            {
                MessageBox.Show("Zadejte platný rok pro archivaci dat.");
                return;
            }

            // Název FK a tabulky podle roku, kontrola, zda tabulka již existuje
            string JmenoFK = "FK_Voda" + Rok.ToString() + "_IdZahrady";
            string JmenoTabulky = "Voda" + Rok.ToString();
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();
                string prikazKontrola = $"SHOW TABLES LIKE '{JmenoTabulky}'";
                MySqlCommand prikaz = new(prikazKontrola, pripojeni);
                object vysledek = prikaz.ExecuteScalar();
                if (vysledek != null)
                {
                    MessageBox.Show($"Tabulka pro rok {Rok} již existuje. Zadejte jiný rok nebo přejmenujte stávající tabulku.");
                    return;
                }
            }


            // Vytvoření nové tabulky (pokud neexistuje)
            try
            {
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    string textPrikazu = $@"CREATE TABLE IF NOT EXISTS `{JmenoTabulky}` (
                                            `Id` INT AUTO_INCREMENT,
                                            `IdZahrady` BIGINT NOT NULL,
                                            `VodaPocatek` DOUBLE NOT NULL,
                                            `VodaKonec` DOUBLE NOT NULL,
                                            PRIMARY KEY (`Id`)
                                        );";

                    MySqlCommand prikaz = new(textPrikazu, pripojeni);
                    prikaz.ExecuteNonQuery();
                }
            }
            catch
            {
                MessageBox.Show("Zadejte prosím rok, pro který chete vytvořit tabulku do archivu");
            }

            // Načtení dat z tabulky Zahrada
            try
            {
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    string textPrikazu = "SELECT Zahrada.Id, Zahrada.VodaPocatek, Zahrada.VodaKonec FROM Zahrada";
                    MySqlCommand prikaz = new(textPrikazu, pripojeni);
                    MySqlDataReader cteni = prikaz.ExecuteReader();

                    if (cteni != null)
                    {
                        zahrady.Clear();

                        // Čtení dat řádek po řádku
                        while (cteni.Read())
                        {
                            AdminZahradyTrida data = new AdminZahradyTrida();

                            data.Id = (long)cteni["Id"];
                            data.VodaPocatek = Convert.ToSingle(cteni["VodaPocatek"]);
                            data.VodaKonec = Convert.ToSingle(cteni["VodaKonec"]);

                            zahrady.Add(data);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chyba při načítání dat ze zahrad: " + ex.Message);
            }

            // Uložení dat do nové tabulky + reset hodnot
            try
            {
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    // INSERT do archivní tabulky
                    foreach (var item in zahrady)
                    {
                        string textPrikazu = $@"INSERT INTO {JmenoTabulky} (IdZahrady, VodaPocatek, VodaKonec) VALUES 
                                            (@IdZahrady, @VodaPocatek, @VodaKonec)";

                        MySqlCommand prikaz = new(textPrikazu, pripojeni);
                        prikaz.Parameters.AddWithValue("@IdZahrady", item.Id);
                        prikaz.Parameters.AddWithValue("@VodaPocatek", item.VodaPocatek);
                        prikaz.Parameters.AddWithValue("@VodaKonec", item.VodaKonec);

                        prikaz.ExecuteNonQuery();
                    }

                    // Reset VodaKonec v původní tabulce a načtení VodaKonec do VodaPocatek
                    foreach (var item in zahrady)
                    {
                        double NovyVodaKonec = item.VodaKonec; // Uložení původního VodaKonec pro aktualizaci VodaPocatek
                        string textPrikazu = @"UPDATE Zahrada 
                           SET VodaPocatek = @VodaPocatek, 
                               VodaKonec = 0
                           WHERE Id = @Id";
                        MySqlCommand prikaz = new(textPrikazu, pripojeni);
                        prikaz.Parameters.AddWithValue("@VodaPocatek", Math.Round(NovyVodaKonec, 2));
                        prikaz.Parameters.AddWithValue("@Id", item.Id);
                        prikaz.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chyba při vkládání dat do nové tabulky: " + ex.Message);
            }

            // Obnovení dat
            ObnovitData();
            MessageBox.Show("Data byla úspěšně přeložena do nové tabulky.");
        }

        // Archivace tabulky (uložení názvu do VodaArchiv)
        private void btnArchivovat_Click(object sender, RoutedEventArgs e)
        {
            string RokString = tbArchivovat.Text;

            // Kontrola vstupu
            if (string.IsNullOrWhiteSpace(RokString) || !int.TryParse(RokString, out int Rok))
            {
                MessageBox.Show("Zadejte platný rok pro archivaci dat.");
                return;
            }

            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                // Kontrola existence tabulky
                string textKontrola = $"SHOW TABLES LIKE 'Voda{Rok}'";
                MySqlCommand prikazKontrola = new(textKontrola, pripojeni);
                object vysledek = prikazKontrola.ExecuteScalar();

                if (vysledek == null || Convert.ToInt32(Rok) == 0)
                {
                    MessageBox.Show($"Tabulka pro rok {Rok} neexistuje. Nejprve přeložte data do nové tabulky.");
                    return;
                }

                // Uložení názvu tabulky do archivní tabulky
                string textPrikazu = "INSERT INTO VodaArchiv (NazevTabulky) VALUES (@NazevTabulky)";
                MySqlCommand prikaz = new(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue(@"NazevTabulky", Rok.ToString());

                prikaz.ExecuteNonQuery();
            }
            MessageBox.Show("Tabulka byla úspěšně archivována.");
            ObnovitData();
        }

        // Výběr roku z ComboBoxu
        private void cbVyber_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbVyber.SelectedItem == null)
                return;

            string nazevTabulky = "";

            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                // Sestavení názvu tabulky
                nazevTabulky = "Voda" + cbVyber.SelectedItem.ToString();

                pripojeni.Open();

                string textPrikazu = $"SELECT * FROM {nazevTabulky}";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                MySqlDataReader cteni = prikaz.ExecuteReader();

                if (cteni != null)
                {
                    archiv.Clear();

                    // Naplnění listu archiv
                    while (cteni.Read())
                    {
                        AdminArchivVodyTrida data = new AdminArchivVodyTrida();

                        data.Id = (int)cteni["Id"];
                        data.IdZahrady = (long)cteni["IdZahrady"];
                        data.Rok = int.Parse(cbVyber.SelectedItem.ToString());
                        data.VodaPocatek = Convert.ToSingle(cteni["VodaPocatek"]);
                        data.VodaKonec = Convert.ToSingle(cteni["VodaKonec"]);

                        archiv.Add(data);
                    }
                }

                // Zobrazení v DataGridu
                dgData.ItemsSource = null;
                dgData.ItemsSource = archiv;
            }
        }

        // Načtení seznamu archivovaných tabulek
        private void NacistData()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM VodaArchiv";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                MySqlDataReader cteni = prikaz.ExecuteReader();

                while (cteni.Read())
                {
                    rok.Add(cteni["NazevTabulky"].ToString());
                }

                cbVyber.ItemsSource = rok;
            }
        }

        // Obnovení dat v UI
        private void ObnovitData()
        {
            rok.Clear();
            archiv.Clear();
            NacistData();
            dgData.ItemsSource = null;
            cbVyber.ItemsSource = null;
            cbVyber.ItemsSource = rok;
        }

        // Tlačítko zpět
        private void btnZpet_Click_1(object sender, RoutedEventArgs e)
        {
            OknoAdmin okno = new OknoAdmin();
            this.Close();
            okno.Show();
        }

        // Přepis názvů sloupců v DataGridu
        private void dgData_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Cancel = true; // skryje ID
                    break;

                case "FK_IdZahrady":
                    e.Column.Header = "Číslo zahrady";
                    break;

                case "Rok":
                    e.Column.Header = "Rok";
                    break;

                case "VodaPocatek":
                    e.Column.Header = "Počáteční stav vody";
                    break;

                case "VodaKonec":
                    e.Column.Header = "Konečný stav vody";
                    break;
            }
        }
    }
}
