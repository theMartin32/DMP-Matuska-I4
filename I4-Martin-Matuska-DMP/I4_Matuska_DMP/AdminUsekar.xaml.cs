using System.Windows;
using System.Windows.Controls;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminUsekar.xaml
    /// </summary>
    public partial class AdminUsekar : Window
    {
        public AdminUsekar()
        {
            InitializeComponent(); // Inicializace UI prvků
            NacistData();          // Načtení úsekářů z databáze
            NacistUseky();         // Načtení úseků do ComboBoxu
            dgData.ItemsSource = data; // Napojení seznamu na DataGrid

            // Výchozí šířka DataGridu = 1 sloupec
            dgData.SetValue(Grid.ColumnSpanProperty, 1);

            // Nastavení vzhledu okna podle vybrané funkce
            if (Admin.Funkce == "Pridat")
            {
                btnProvest.Content = "Přidat";
            }
            else if (Admin.Funkce == "Zobrazit")
            {
                // V režimu Zobrazit se schovají vstupní prvky
                jmeno.Visibility = Visibility.Hidden;
                tbJmeno.Visibility = Visibility.Hidden;

                prijmeni.Visibility = Visibility.Hidden;
                tbPrijmeni.Visibility = Visibility.Hidden;

                idUsek.Visibility = Visibility.Hidden;
                cbUsek.Visibility = Visibility.Hidden;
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

        // Seznam úsekářů pro DataGrid
        List<AdminUsekarTrida> data = new List<AdminUsekarTrida>();

        // Seznam úseků
        List<AdminUsekTrida> useky = new();

        // Seznam poznámek úseků pro ComboBox
        List<string> usekPoznamky = new();

        // Tlačítko zpět
        private void btnZpet_Click(object sender, RoutedEventArgs e)
        {
            AdminVyber okno = new AdminVyber();
            this.Close(); // Zavře aktuální okno
            okno.Show();  // Otevře výběrové okno
        }

        // Hlavní tlačítko Proveď
        private void btnProvest_Click(object sender, RoutedEventArgs e)
        {
            if (Admin.Funkce == "Pridat")
            {
                // Funkce pro přidání úsekáře
                PridatUsekare();
                ObnovitData();
            }
            else if (Admin.Funkce == "Upravit")
            {
                // Funkce pro úpravu úsekáře
                UpravitUsekare();
                ObnovitData();
            }
            else if (Admin.Funkce == "Smazat")
            {
                // Funkce pro smazání úsekáře
                var potvrzeni = MessageBox.Show(
                "Opravdu chcete smazat úsekáře?",
                "Potvrzení",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
                if (potvrzeni != MessageBoxResult.Yes)
                    return;
                SmazatUsekare();
                ObnovitData();
            }
        }

        // Reakce na změnu výběru v DataGridu
        private void dgData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                if (dgData.SelectedItem == null)
                    return;

                // Získání vybrané položky
                var vybrany = (AdminUsekarTrida)dgData.SelectedItem;
                int vybraneId = vybrany.Id;

                pripojeni.Open();

                // Načtení detailu úsekáře z databáze
                string textPrikazu = "SELECT * FROM Usekar WHERE Id = @Id";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", vybraneId);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    if (cteni.Read())
                    {
                        // Vyplnění textboxů hodnotami z DB
                        tbJmeno.Text = cteni.GetString(1);
                        tbPrijmeni.Text = cteni.GetString(2);
                    }
                }
            }
        }

        // Načtení všech úsekářů z databáze
        private void NacistData()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                // JOIN mezi tabulkami Usekar a Usek
                string textPrikazu = "SELECT \r\n    u.Id,\r\n    u.Jmeno,\r\n    u.Prijmeni,\r\n    u.FK_IdUsek,\r\n    us.Poznamka AS UsekPoznamka\r\nFROM Usekar u\r\nLEFT JOIN Usek us ON u.FK_IdUsek = us.Id;";

                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        // Uložení dat do seznamu
                        data.Add(new AdminUsekarTrida
                        {
                            Id = Convert.ToInt32(cteni["Id"]),
                            Jmeno = cteni["Jmeno"].ToString(),
                            Prijmeni = cteni["Prijmeni"].ToString(),
                            IdUsek = Convert.ToInt32(cteni["FK_IdUsek"]),
                            UsekPoznamka = cteni["UsekPoznamka"].ToString()
                        });
                    }
                }
            }
        }

        // Obnovení dat v DataGridu a ComboBoxu
        private void ObnovitData()
        {
            data.Clear();
            NacistData();

            dgData.ItemsSource = null;
            dgData.ItemsSource = data;

            useky.Clear();
            usekPoznamky.Clear();
            NacistUseky();
        }

        // Přidání nového úsekáře
        private void PridatUsekare()
        {
            string jmeno = tbJmeno.Text;
            string prijmeni = tbPrijmeni.Text;

            // Kontrola jména a příjmení
            if ((!string.IsNullOrWhiteSpace(jmeno) && !jmeno.All(char.IsLetter)) || (!string.IsNullOrWhiteSpace(prijmeni) && !prijmeni.All(char.IsLetter)))
            {
                MessageBox.Show("Jméno a příjmení mohou obsahovat pouze písmena a nesmí být prázdná.");
                return;
            }

            // Kontrola výběru úseku
            if (cbUsek.SelectedItem == null)
            {
                MessageBox.Show("Vyberte úsek pro úsekáře.");
                return;
            }

            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                int usekId = 0;

                // Podle poznámky vyhledá ID úseku
                foreach (var item in useky)
                {
                    if (item.Poznamka == (string)cbUsek.SelectedItem)
                        usekId = item.Id;
                }

                pripojeni.Open();

                // Vložení nového úsekáře do DB
                string textPrikazu = "INSERT INTO Usekar (Jmeno, Prijmeni, FK_IdUsek) VALUES (@Jmeno, @Prijmeni, @FK_IdUsek)";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Jmeno", jmeno);
                prikaz.Parameters.AddWithValue("@Prijmeni", prijmeni);
                prikaz.Parameters.AddWithValue("@FK_IdUsek", usekId);

                prikaz.ExecuteNonQuery();
            }
            MessageBox.Show("Úsekář byl úspěšně přidán.");
        }

        // Úprava existujícího úsekáře
        private void UpravitUsekare()
        {
            // Kontrola jména a příjmení
            if (!tbJmeno.Text.All(char.IsLetter) || !tbPrijmeni.Text.All(char.IsLetter))
            {
                MessageBox.Show("Jméno a příjmení mohou obsahovat pouze písmena.");
                return;
            }

            // Kontrola výběru úseku
            if (cbUsek.SelectedItem == null)
            {
                MessageBox.Show("Vyberte úsek pro úsekáře.");
                return;
            }

            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                if (dgData.SelectedItem == null)
                    return;

                // Získání vybraného úsekáře
                var vybrany = (AdminUsekarTrida)dgData.SelectedItem;
                int vybraneId = vybrany.Id;

                pripojeni.Open();

                int usekId = 0;

                // Podle poznámky vyhledá ID úseku
                foreach (var item in useky)
                {
                    if (item.Poznamka == (string)cbUsek.SelectedItem)
                        usekId = item.Id;
                }

                // Aktualizace záznamu v databázi
                string textPrikazu = "UPDATE Usekar SET Jmeno = @Jmeno, Prijmeni = @Prijmeni, FK_IdUsek = @FK_IdUsek WHERE Id = @Id";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Jmeno", tbJmeno.Text);
                prikaz.Parameters.AddWithValue("@Prijmeni", tbPrijmeni.Text);
                prikaz.Parameters.AddWithValue("@FK_IdUsek", usekId);
                prikaz.Parameters.AddWithValue("@Id", vybraneId);

                prikaz.ExecuteNonQuery();
            }
            MessageBox.Show("Úsekář byl úspěšně upraven.");
        }

        // Smazání úsekáře
        private void SmazatUsekare()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                if (dgData.SelectedItem == null)
                    return;

                // Získání vybraného úsekáře
                var vybrany = (AdminUsekarTrida)dgData.SelectedItem;
                int vybraneId = vybrany.Id;

                pripojeni.Open();

                // Nejprve smaže navázané zahrady
                string textPrikazu = "DELETE FROM Zahrada WHERE FK_IdUsekar = @Id";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", vybraneId);
                prikaz.ExecuteNonQuery();

                // Poté smaže samotného úsekáře
                textPrikazu = "DELETE FROM Usekar WHERE Id = @Id";
                prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", vybraneId);
                prikaz.ExecuteNonQuery();
            }
        }

        // Načtení všech úseků pro ComboBox
        private void NacistUseky()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                string textPrikazu = "SELECT Id, Poznamka FROM Usek";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                pripojeni.Open();

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        int id = cteni.GetInt32(0);
                        string poznamka = cteni.GetString(1);

                        // Přidání do seznamu úseků
                        useky.Add(new AdminUsekTrida { Id = id, Poznamka = poznamka });

                        // Přidání jen poznámky do ComboBoxu
                        usekPoznamky.Add(poznamka);
                    }
                }
            }

            cbUsek.ItemsSource = usekPoznamky;
        }

        // Přepis názvů sloupců v DataGridu
        private void dgData_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Cancel = true; // ID se nezobrazí
                    break;
                case "Jmeno":
                    e.Column.Header = "Jméno";
                    break;
                case "Prijmeni":
                    e.Column.Header = "Příjmení";
                    break;
                case "IdUsek":
                    e.Cancel = true;
                    break;
                case "UsekPoznamka":
                    e.Column.Header = "Úsek";
                    break;
            }
        }
    }
}