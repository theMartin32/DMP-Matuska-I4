using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminOsada.xaml
    /// </summary>
    public partial class AdminOsada : Window
    {
        public AdminOsada()
        {
            InitializeComponent(); // Inicializace komponent okna
            NacistData();          // Načtení dat z databáze
            dgData.ItemsSource = data; // Napojení seznamu dat na DataGrid

            // Ve výchozím stavu DataGrid zabírá 1 sloupec
            dgData.SetValue(Grid.ColumnSpanProperty, 1);

            // Nastavení vzhledu okna podle vybrané akce
            if (Admin.Funkce == "Pridat")
            {
                btnProvest.Content = "Přidat";
            }
            else if (Admin.Funkce == "Zobrazit")
            {
                // V režimu Zobrazit schováme vstupní prvky
                varianta.Visibility = Visibility.Hidden;
                tbVarianta.Visibility = Visibility.Hidden;
                cislo.Visibility = Visibility.Hidden;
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

        // Připojovací řetězec k MySQL databázi
        string pripojovaciRetezec = $@"Server=dmp-matuska-ms-d727.f.aivencloud.com;Port=28575;Database=defaultdb;User ID=avnadmin;Password=AVNS_7M0AKfZBuDrJ7hxb2J0;SslMode=Required;";

        // Seznam osad pro zobrazení v DataGridu
        List<AdminOsadaTrida> data = new List<AdminOsadaTrida>();

        // Pomocná proměnná pro rozlišení, zda právě probíhá úprava
        bool uprava = false;

        // Tlačítko Zpět
        private void btnZpet_Click(object sender, RoutedEventArgs e)
        {
            AdminVyber oknow = new AdminVyber();
            this.Close();   // Zavře aktuální okno
            oknow.Show();   // Otevře předchozí okno
        }

        // Hlavní tlačítko Proveď
        private void btnProvest_Click(object sender, RoutedEventArgs e)
        {
            if (Admin.Funkce == "Pridat")
            {
                // Přidání nové osady
                PridatOsadu();
                ObnovitData();
            }
            else if (Admin.Funkce == "Upravit")
            {
                // Úprava vybrané osady
                uprava = true;
                UpravitOsadu();
                uprava = false;
                ObnovitData();
            }
            else if (Admin.Funkce == "Smazat")
            {
                // Smazání vybrané osady
                var potvrzeni = MessageBox.Show(
                "Opravdu chcete smazat osadu?",
                "Potvrzení",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

                if (potvrzeni != MessageBoxResult.Yes)
                    return;
                SmazatOsadu();
                ObnovitData();
            }
        }

        // Reakce na změnu výběru v DataGridu
        private void dgData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Načítání do textboxů jen v režimu Upravit nebo Zobrazit
            // a zároveň ne během samotné úpravy
            if ((Admin.Funkce == "Upravit" && !uprava) || (Admin.Funkce == "Zobrazit" && !uprava))
            {
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    if (dgData.SelectedItem == null)
                        return;

                    // Získání vybrané položky
                    var vybrany = (AdminOsadaTrida)dgData.SelectedItem;
                    int Id = vybrany.Id;

                    pripojeni.Open();

                    // Načtení detailu konkrétní osady z databáze
                    string textPrikazu = "SELECT * FROM Osada WHERE Id = @Id";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@Id", Id);

                    using (MySqlDataReader cteni = prikaz.ExecuteReader())
                    {
                        while (cteni.Read())
                        {
                            // Naplnění textboxů hodnotami z DB
                            tbCislo.Text = Convert.ToString((int)cteni.GetValue(0));
                            tbVarianta.Text = (string)cteni.GetValue(1);
                        }
                    }
                }
            }
        }

        // Obnovení dat v DataGridu
        private void ObnovitData()
        {
            data.Clear();          // Vymazání starých dat
            NacistData();          // Znovunačtení dat z databáze
            dgData.ItemsSource = null;
            dgData.ItemsSource = data;
        }

        // Načtení všech osad z databáze
        public void NacistData()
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
                        // Vytvoření objektu a přidání do seznamu
                        data.Add(new AdminOsadaTrida
                        {
                            Id = (int)cteni["Id"],
                            Varianta = (cteni["Varianta"]).ToString()
                        });
                    }
                }
            }
        }

        // Přidání nové osady do databáze
        private void PridatOsadu()
        {
            string varianta = tbVarianta.Text;

            // Kontrola, zda číslo osady je opravdu číslo
            if (!int.TryParse(tbCislo.Text, out int cislo))
            {
                MessageBox.Show("Číslo osady musí být číslo");
                return;
            }

            // Kontrola, zda je číslo kladné
            if (cislo <= 0)
            {
                MessageBox.Show("Číslo osady musí být kladné číslo");
                return;
            }

            // Kontrola, zda varianta není prázdná a obsahuje jen písmena
            if (string.IsNullOrWhiteSpace(varianta) || !varianta.All(c => char.IsLetter(c) || c == ',' || c == ' '))
            {
                MessageBox.Show("Zadejte pouze písmena, čárku nebo pomlčku.");
                return;
            }

            try
            {
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    // INSERT nové osady
                    string textPrikazu = "INSERT INTO Osada (Id, Varianta) VALUES (@Id, @Varianta) ";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@Id", cislo);
                    prikaz.Parameters.AddWithValue("@Varianta", varianta);

                    prikaz.ExecuteNonQuery();
                }
                MessageBox.Show("Osada byla úspěšně přidána");
            }
            catch (Exception)
            {
                MessageBox.Show("Chyba při přidávání osady. Zkontrolujte, zda číslo osady není již použito u jiné osady.");
            }
            
        }

        // Úprava existující osady
        private void UpravitOsadu()
        {
            string varianta = tbVarianta.Text;

            // Kontrola vstupu
            if (!int.TryParse(tbCislo.Text, out int cislo))
            {
                if (cislo <= 0)
                    MessageBox.Show("Číslo osady musí být kladné číslo");
                return;
            }

            // Kontrola varianty
            if (string.IsNullOrEmpty(varianta) || !varianta.All(c => char.IsLetterOrDigit(c) || c == ' '))
            {
                MessageBox.Show("Varianta může být pouze text s mezerami.");
                return;
            }

            try
            {
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    if (dgData.SelectedItem == null)
                        return;

                    // Získání ID původní vybrané osady
                    var vybrany = (AdminOsadaTrida)dgData.SelectedItem;
                    int Id = vybrany.Id;

                    pripojeni.Open();

                    // Úprava záznamu pomocí UPDATE
                    string textPrikazu = "UPDATE Osada SET Id = @NoveId, Varianta = @Varianta WHERE Id = @StareId";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@NoveId", cislo);
                    prikaz.Parameters.AddWithValue("@Varianta", varianta);
                    prikaz.Parameters.AddWithValue("@StareId", Id);
                    prikaz.ExecuteNonQuery();
                }
                MessageBox.Show("Osada byla úspěšně upravena");
            }
            catch (Exception)
            {
                MessageBox.Show("Chyba při úpravě osady. Zkontrolujte, zda číslo osady není již použito u jiné osady.");
            }
           
        }

        // Smazání osady
        private void SmazatOsadu()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                // Získání ID vybrané osady
                int Id = data[dgData.SelectedIndex].Id;

                pripojeni.Open();

                // Nejdříve smazání zahrad navázaných na danou osadu
                string textPrikazu = "DELETE FROM Zahrada WHERE FK_Osada = @Id";
                MySqlCommand prikaz = new(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", Id);
                prikaz.ExecuteNonQuery();

                // Poté smazání samotné osady
                textPrikazu = "DELETE FROM Osada WHERE Id = @Id";
                prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", Id);
                prikaz.ExecuteNonQuery();
            }
        }

        // Přepis názvů sloupců DataGridu
        private void dgData_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Column.Header = "Číslo osady";
                    break;
                case "Varianta":
                    e.Column.Header = "Varianta osady";
                    break;
                default:
                    e.Cancel = true; // Ostatní sloupce se nezobrazí
                    break;
            }
        }
    }
}