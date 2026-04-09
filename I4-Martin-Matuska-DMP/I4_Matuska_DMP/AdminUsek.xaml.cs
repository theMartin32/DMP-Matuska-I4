using System.Windows;
using System.Windows.Controls;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminUsek.xaml
    /// </summary>
    public partial class AdminUsek : Window
    {
        public AdminUsek()
        {
            InitializeComponent(); // Inicializace UI prvků
            NacistData();          // Načtení dat z databáze
            dgData.ItemsSource = data; // Napojení seznamu na DataGrid

            // Výchozí šířka DataGridu = 1 sloupec
            dgData.SetValue(Grid.ColumnSpanProperty, 1);

            // Nastavení vzhledu a chování podle zvolené akce
            if (Admin.Funkce == "Pridat")
            {
                btnProvest.Content = "Přidat";
            }
            else if (Admin.Funkce == "Zobrazit")
            {
                // V režimu Zobrazit schová vstupní prvky
                cislo.Visibility = Visibility.Hidden;
                tbCislo.Visibility = Visibility.Hidden;
                poznamka.Visibility = Visibility.Hidden;
                tbPoznamka.Visibility = Visibility.Hidden;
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

        // Připojovací řetězec k MySQL databázi
        string pripojovaciRetezec = $@"Server=dmp-matuska-ms-d727.f.aivencloud.com;Port=28575;Database=defaultdb;User ID=avnadmin;Password=AVNS_7M0AKfZBuDrJ7hxb2J0;SslMode=Required;";

        // Seznam úseků pro zobrazení v DataGridu
        List<AdminUsekTrida> data = new List<AdminUsekTrida>();

        // Hlavní tlačítko Proveď
        private void btnProvest_Click(object sender, RoutedEventArgs e)
        {
            if (Admin.Funkce == "Pridat")
            {
                // Funkce pro přídání úseku
                PridatUsek();
                ObnovitData();
            }
            else if (Admin.Funkce == "Upravit")
            {
                // Funkce pro úpravu úseku
                UpravitUsek();
                ObnovitData();
            }
            else if (Admin.Funkce == "Smazat")
            {
                // Funkce pro smazání úseku
                var potvrzeni = MessageBox.Show(
                "Opravdu chcete smazat úsek?",
                "Potvrzení",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
                if (potvrzeni != MessageBoxResult.Yes)
                    return;
                SmazatUsek();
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
                    var vybrany = (AdminUsekTrida)dgData.SelectedItem;
                    int Id = vybrany.Id;

                    pripojeni.Open();

                    // Načtení detailu úseku z databáze
                    string textPrikazu = "SELECT * FROM Usek WHERE Id = @Id";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@Id", Id);

                    using (MySqlDataReader cteni = prikaz.ExecuteReader())
                    {
                        while (cteni.Read())
                        {
                            // Vyplnění textboxů daty z DB
                            tbCislo.Text = cteni.GetInt32(1).ToString();
                            tbPoznamka.Text = (string)cteni.GetValue(2);
                        }
                    }
                }
            }
        }

        // Načtení všech úseků z databáze
        public void NacistData()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM Usek";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        // Přidání záznamu do seznamu
                        data.Add(new AdminUsekTrida
                        {
                            Id = Convert.ToInt32(cteni["Id"]),
                            Cislo = Convert.ToInt32(cteni["Cislo"]),
                            Poznamka = Convert.ToString(cteni["Poznamka"])
                        });
                    }
                }
            }
        }

        // Obnovení dat v DataGridu
        private void ObnovitData()
        {
            data.Clear();      // Vymazání starých dat
            NacistData();      // Znovunačtení dat
            dgData.ItemsSource = null;
            dgData.ItemsSource = data;
        }

        // Tlačítko zpět
        private void btnZpet_Click(object sender, RoutedEventArgs e)
        {
            AdminVyber okno = new AdminVyber();
            this.Close(); // Zavře aktuální okno
            okno.Show();  // Otevře předchozí okno
        }

        // Přidání nového úseku
        private void PridatUsek()
        {
            // Implementace přidání úseku do databáze
            string poznamka = tbPoznamka.Text;
            string cislo = tbCislo.Text;

            // Kontrola, že číslo úseku je kladné celé číslo
            if (!int.TryParse(tbCislo.Text, out int cisloUseku) || cisloUseku <= 0)
            {
                MessageBox.Show("Číslo úseku musí být celé kladné číslo");
                return;
            }

            // Kontrola uniqueness
            foreach (var item in data)
            {
                if (item.Id == cisloUseku)
                {
                    MessageBox.Show("Číslo úseku musí být unikátní");
                    return;
                }
            }

            // Kontrola poznámky
            if (string.IsNullOrWhiteSpace(poznamka) || !poznamka.All(c => char.IsLetter(c) || c == ',' || c == '-' || c == ' ' || char.IsDigit(c)))
            {
                MessageBox.Show("Poznámka může obsahovat pouze pímena a čísla a nesmí být prázdná");
                return;
            }

            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                // Vložení nového úseku do databáze
                string textPrikazu = "INSERT INTO Usek (Cislo, Poznamka) VALUES (@Cislo, @Poznamka)";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Cislo", cisloUseku);
                prikaz.Parameters.AddWithValue("@Poznamka", poznamka);

                prikaz.ExecuteNonQuery();
            }
            MessageBox.Show("Úsek byl úspěšně přidán.");
        }

        // Úprava existujícího úseku
        private void UpravitUsek()
        {
            // Implementace úpravy úseku v databázi
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                if (dgData.SelectedItem == null)
                    return;

                // Získání vybraného záznamu
                var vybrany = (AdminUsekTrida)dgData.SelectedItem;
                int vybraneId = vybrany.Id;

                pripojeni.Open();

                // Aktualizace záznamu v databázi
                string textPrikazu = "UPDATE Usek SET Cislo = @Cislo, Poznamka = @Poznamka WHERE Id = @Id";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Cislo", int.Parse(tbCislo.Text));
                prikaz.Parameters.AddWithValue("@Poznamka", tbPoznamka.Text);
                prikaz.Parameters.AddWithValue("@Id", vybraneId);

                prikaz.ExecuteNonQuery();
            }
            MessageBox.Show("Úsek byl úspěšně upraven.");
        }

        // Smazání úseku
        private void SmazatUsek()
        {
            // Implementace smazání úseku z databáze
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                if (dgData.SelectedItem == null)
                    return;

                // Získání ID vybraného úseku
                var vybrany = (AdminUsekTrida)dgData.SelectedItem;
                int vybraneId = vybrany.Id;

                // Nejdříve smazání navázaných úsekářů
                string textPrikazu = "DELETE FROM Usekar WHERE FK_IdUsek = @Id";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", vybraneId);
                prikaz.ExecuteNonQuery();

                // Poté smazání navázaných záznamů v AdminUprava
                textPrikazu = "DELETE FROM AdminUprava WHERE IdOsada = @Id";
                prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", vybraneId);
                prikaz.ExecuteNonQuery();

                // Nakonec smazání samotného úseku
                textPrikazu = "DELETE FROM Usek WHERE Id = @Id";
                prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", vybraneId);
                prikaz.ExecuteNonQuery();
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
                case "Cislo":
                    e.Column.Header = "Číslo úseku";
                    break;
                case "Poznamka":
                    e.Column.Header = "Poznámka";
                    break;
            }
        }
    }
}