using System.Windows;
using System.Windows.Controls;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminUcet.xaml
    /// </summary>
    public partial class AdminUcet : Window
    {
        public AdminUcet()
        {
            InitializeComponent(); // Inicializace UI prvků
            NacistData();          // Načtení dat z databáze
            dgData.ItemsSource = data; // Napojení seznamu na DataGrid

            // Výchozí šířka DataGridu = 1 sloupec
            dgData.SetValue(Grid.ColumnSpanProperty, 1);

            // Nastavení okna podle zvolené funkce
            if (Admin.Funkce == "Pridat")
            {
                btnProvest.Content = "Přidat";
            }
            else if (Admin.Funkce == "Zobrazit")
            {
                // V režimu Zobrazit se skryjí vstupní prvky
                cisloUctu.Visibility = Visibility.Hidden;
                tbCislo.Visibility = Visibility.Hidden;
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

        // Seznam účtů pro zobrazení v DataGridu
        List<AdminUcetTrida> data = new List<AdminUcetTrida>();

        // Seznam symbolů načtených ze zahrad
        List<AdminZahradyTrida> symboly = new List<AdminZahradyTrida>();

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
            if (Admin.Funkce == "Pridat")
            {
                // Funkce pro přidání záznamu
                PridatUcet();
                ObnovitData();
            }
            else if (Admin.Funkce == "Upravit")
            {
                // Funkce pro úpravu záznamu
                UpravitUcet();
                ObnovitData();
            }
            else if (Admin.Funkce == "Smazat")
            {
                // Funkce pro smazání záznamu
                var potvrzeni = MessageBox.Show(
                "Opravdu chcete smazat účet?",
                "Potvrzení",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
                if (potvrzeni != MessageBoxResult.Yes)
                    return;
                SmazatUcet();
                ObnovitData();
            }
        }

        // Reakce na změnu výběru v DataGridu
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
                    var vybrany = (AdminUcetTrida)dgData.SelectedItem;
                    int Id = vybrany.Id;

                    pripojeni.Open();

                    // Načtení detailu účtu podle ID
                    string textPrikazu = "SELECT * FROM Ucet WHERE Id = @Id";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@Id", Id);

                    using (MySqlDataReader cteni = prikaz.ExecuteReader())
                    {
                        while (cteni.Read())
                        {
                            // Vyplnění pole číslem účtu
                            tbCislo.Text = Convert.ToString((long)cteni.GetValue(1));
                        }
                    }
                }
            }
        }

        // Načtení všech účtů z databáze
        private void NacistData()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM Ucet";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        // Přidání každého záznamu do seznamu
                        data.Add(new AdminUcetTrida
                        {
                            Id = (int)cteni["Id"],
                            CisloUctu = (long)cteni["CisloUctu"],
                            VariabilniSymbol = (long)cteni["VariabilniSymbol"]
                        });
                    }
                }
            }
        }

        // Obnovení dat v DataGridu
        private void ObnovitData()
        {
            data.Clear();      // Vymazání starých dat
            NacistData();      // Znovunačtení z databáze
            dgData.ItemsSource = null;
            dgData.ItemsSource = data;
        }

        // Načtení variabilních symbolů ze zahrad
        private void ZiskatVarSymbol()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM Zahrada";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        // Ukládá se pouze ID zahrady
                        symboly.Add(new AdminZahradyTrida
                        {
                            Id = cteni.GetInt32(0)
                        });
                    }
                }
            }
        }

        // Přidání nového účtu
        private void PridatUcet()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                if (!long.TryParse(tbCislo.Text.Trim(), out long Cislo))
                {
                    MessageBox.Show("Neplatný formát čísla účtu. Zadejte kladné celé číslo.");
                    return;
                }

                symboly.Clear();
                ZiskatVarSymbol();

                if (symboly.Count == 0)
                {
                    MessageBox.Show("V tabulce Zahrada nejsou žádná data, která by šla použít jako variabilní symbol.");
                    return;
                }

                pripojeni.Open();

                string textPrikazu = "INSERT INTO Ucet (CisloUctu, VariabilniSymbol) VALUES (@CisloUctu, @VariabilniSymbol)";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                prikaz.Parameters.AddWithValue("@CisloUctu", Cislo);
                prikaz.Parameters.AddWithValue("@VariabilniSymbol", 0);

                foreach (var item in symboly)
                {
                    prikaz.Parameters["@VariabilniSymbol"].Value = item.Id;
                    prikaz.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Účet byl úspěšně přidán.");
        }

        // Úprava existujícího účtu
        private void UpravitUcet()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                if (dgData.SelectedItem == null)
                    return;

                if (!long.TryParse(tbCislo.Text.Trim(), out long Cislo))
                {
                    MessageBox.Show("Neplatný formát čísla účtu. Zadejte kladné celé číslo.");
                    return;
                }

                symboly.Clear();
                ZiskatVarSymbol();

                if (symboly.Count == 0)
                {
                    MessageBox.Show("V tabulce Zahrada nejsou žádná data, která by šla použít jako variabilní symbol.");
                    return;
                }

                // Získání vybraného účtu
                var vybrany = (AdminUcetTrida)dgData.SelectedItem;
                long StareCisloUctu = vybrany.CisloUctu;

                pripojeni.Open();

                // Aktualizace čísla účtu
                string textPrikazu = "UPDATE Ucet SET CisloUctu = @CisloUctu WHERE CisloUctu = @StareCisloUctu";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@CisloUctu", Cislo);
                prikaz.Parameters.AddWithValue("@StareCisloUctu", StareCisloUctu);
                prikaz.ExecuteNonQuery();
            }
            MessageBox.Show("Účet byl úspěšně upraven.");
        }

        // Smazání účtu
        private void SmazatUcet()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                if (dgData.SelectedItem == null)
                    return;

                // Získání vybraného čísla účtu
                var vybrany = (AdminUcetTrida)dgData.SelectedItem;
                long VybranyUcet = vybrany.CisloUctu;

                pripojeni.Open();

                // Smazání záznamu z databáze
                string textPrikazu = "DELETE FROM Ucet WHERE CisloUctu = @VybranyUcet";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@VybranyUcet", VybranyUcet);
                prikaz.ExecuteNonQuery();
            }
        }

        // Přepis názvů sloupců v DataGridu
        private void dgData_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Cancel = true; // ID se nezobrazuje
                    break;
                case "CisloUctu":
                    e.Column.Header = "Číslo účtu";
                    break;
                case "VariabilniSymbol":
                    e.Column.Header = "Variabilní symbol";
                    break;
            }
        }
    }
}