using System.Windows;
using System.Windows.Controls;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminPodnajemci.xaml
    /// </summary>
    public partial class AdminPodnajemci : Window
    {
        public AdminPodnajemci()
        {
            InitializeComponent(); // Inicializace UI komponent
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
                // V režimu Zobrazit se skryjí vstupní pole
                jmeno.Visibility = Visibility.Hidden;
                tbJmeno.Visibility = Visibility.Hidden;
                prijmeni.Visibility = Visibility.Hidden;
                tbPrijmeni.Visibility = Visibility.Hidden;
                bydliste.Visibility = Visibility.Hidden;
                tbBydliste.Visibility = Visibility.Hidden;
                telefon.Visibility = Visibility.Hidden;
                tbTelefon.Visibility = Visibility.Hidden;
                email.Visibility = Visibility.Hidden;
                tbEmail.Visibility = Visibility.Hidden;
                btnProvest.Visibility = Visibility.Hidden;

                // DataGrid zabere celé dostupné místo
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

        // Kolekce dat pro DataGrid
        List<AdminPodnajemciTrida> data = new List<AdminPodnajemciTrida>();

        // Proměnná určující, zda jsou vstupní data validní
        bool validni = true;

        // Tlačítko zpět
        private void btnZpet_Click(object sender, RoutedEventArgs e)
        {
            AdminVyber okno = new AdminVyber();
            this.Close();  // Zavře aktuální okno
            okno.Show();   // Otevře výběrové okno
        }

        // Hlavní tlačítko pro CRUD operace
        private void btnProvest_Click(object sender, RoutedEventArgs e)
        {
            if (Admin.Funkce == "Pridat")
            {
                // Přidání podnájemce
                PridatPodnajemce();
                ObnovitData();
            }
            else if (Admin.Funkce == "Upravit")
            {
                // Úprava podnájemce
                UpravitPodnajemce();
                ObnovitData();
            }
            else if (Admin.Funkce == "Smazat")
            {
                // Smazání podnájemce
                var potvrzeni = MessageBox.Show(
                "Opravdu chcete smazat podnájemce?",
                "Potvrzení",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

                if (potvrzeni != MessageBoxResult.Yes)
                    return;
                SmazatPodnajemce();
                ObnovitData();
            }
        }

        // Reakce na výběr řádku v DataGridu
        private void dgData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Jen v režimech Upravit a Zobrazit
            if (Admin.Funkce == "Upravit" || Admin.Funkce == "Zobrazit")
            {
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    if (dgData.SelectedItem == null)
                        return;

                    // Získání vybrané položky
                    var vybrany = (AdminPodnajemciTrida)dgData.SelectedItem;
                    int Id = vybrany.Id;

                    pripojeni.Open();

                    // Načtení detailu podnájemce podle ID
                    string textPrikazu = "SELECT * FROM Podnajemce WHERE Id = @Id";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@Id", Id);

                    using (MySqlDataReader cteni = prikaz.ExecuteReader())
                    {
                        while (cteni.Read())
                        {
                            // Vyplnění textboxů načtenými daty
                            tbJmeno.Text = (string)cteni.GetValue(1);
                            tbPrijmeni.Text = (string)cteni.GetValue(2);
                            tbBydliste.Text = (string)cteni.GetValue(3);
                            tbTelefon.Text = (string)cteni.GetValue(4);
                            tbEmail.Text = (string)cteni.GetValue(5);
                        }
                    }
                }
            }
        }

        // Načtení všech podnájemců z databáze
        private void NacistData()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM Podnajemce";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        // Přidání každého záznamu do listu
                        data.Add(new AdminPodnajemciTrida
                        {
                            Id = Convert.ToInt32(cteni["Id"]),
                            Jmeno = Convert.ToString(cteni["Jmeno"]),
                            Prijmeni = Convert.ToString(cteni["Prijmeni"]),
                            Bydliste = Convert.ToString(cteni["Bydliste"]),
                            Telefon = Convert.ToString(cteni["Telefon"]),
                            Email = Convert.ToString(cteni["Email"])
                        });
                    }
                }
            }
        }

        // Obnovení dat v DataGridu
        private void ObnovitData()
        {
            data.Clear();      // Vymazání starých dat
            NacistData();      // Znovunačtení z DB
            dgData.ItemsSource = null;
            dgData.ItemsSource = data;
        }

        // Přidání nového podnájemce
        private void PridatPodnajemce()
        {
            kontrolaVstupu(); // Kontrola správnosti vstupních dat

            if (validni)
            {
                try
                {
                    using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                    {
                        pripojeni.Open();

                        string textPrikazu = "INSERT INTO Podnajemce (Jmeno, Prijmeni, Bydliste, Telefon, Email) " +
                                             "VALUES (@Jmeno, @Prijmeni, @Bydliste, @Telefon, @Email)";
                        MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                        // Předání hodnot přes parametry
                        prikaz.Parameters.AddWithValue("@Jmeno", tbJmeno.Text);
                        prikaz.Parameters.AddWithValue("@Prijmeni", tbPrijmeni.Text);
                        prikaz.Parameters.AddWithValue("@Bydliste", tbBydliste.Text);
                        prikaz.Parameters.AddWithValue("@Telefon", tbTelefon.Text);
                        prikaz.Parameters.AddWithValue("@Email", tbEmail.Text);

                        prikaz.ExecuteNonQuery();
                        MessageBox.Show("Podnájemce byl úspěšně přidán.");
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Chyba při přidávání podnájemce. Zkontrolujte znovu zadané údaje.");
                }   
            }
        }

        // Úprava existujícího podnájemce
        private void UpravitPodnajemce()
        {
            kontrolaVstupu(); // Kontrola vstupních dat

            if (validni)
            {
                try
                {
                    using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                    {
                        if (dgData.SelectedItem == null)
                            return;

                        // Získání ID vybrané položky
                        var vybrany = (AdminPodnajemciTrida)dgData.SelectedItem;
                        int Id = vybrany.Id;

                        pripojeni.Open();

                        // UPDATE záznamu v databázi
                        string textPrikazu = "UPDATE Podnajemce SET Jmeno = @Jmeno, Prijmeni = @Prijmeni, Bydliste = @Bydliste, " +
                                             "Telefon = @Telefon, Email = @Email WHERE Id = @Id";
                        MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                        prikaz.Parameters.AddWithValue("@Jmeno", tbJmeno.Text);
                        prikaz.Parameters.AddWithValue("@Prijmeni", tbPrijmeni.Text);
                        prikaz.Parameters.AddWithValue("@Bydliste", tbBydliste.Text);
                        prikaz.Parameters.AddWithValue("@Telefon", tbTelefon.Text);
                        prikaz.Parameters.AddWithValue("@Email", tbEmail.Text);
                        prikaz.Parameters.AddWithValue("@Id", Id);

                        prikaz.ExecuteNonQuery();
                        MessageBox.Show("Podnájemce byl úspěšně upraven.");
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Chyba při úpravě podnájemce. Zkontrolujte znovu zadané údaje.");
                }
            }
        }

        // Smazání podnájemce
        private void SmazatPodnajemce()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                // Získání ID vybrané položky
                int Id = data[dgData.SelectedIndex].Id;

                pripojeni.Open();

                // Nejprve se smažou záznamy zahrad navázané na podnájemce
                string textPrikazu = "DELETE FROM Zahrada WHERE FK_IdPodnajemce = @Id";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", Id);
                prikaz.ExecuteNonQuery();

                // Poté se smaže samotný podnájemce
                textPrikazu = "DELETE FROM Podnajemce WHERE Id = @Id";
                prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", Id);
                prikaz.ExecuteNonQuery();
            }
        }

        // Validace vstupních údajů
        private void kontrolaVstupu()
        {
            validni = true;

            string jmeno = tbJmeno.Text;
            string prijmeni = tbPrijmeni.Text;
            string bydliste = tbBydliste.Text;
            string telefon = tbTelefon.Text;
            string email = tbEmail.Text;

            // Kontrola, že všechna pole jsou vyplněná
            if (string.IsNullOrWhiteSpace(jmeno) || string.IsNullOrWhiteSpace(prijmeni) || string.IsNullOrWhiteSpace(bydliste) ||
                string.IsNullOrWhiteSpace(telefon) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Všechna pole musí být vyplněna.");
                validni = false;
                return;
            }

            // Telefon musí mít přesně 9 číslic
            if (telefon.Length != 9 || !telefon.All(char.IsDigit))
            {
                MessageBox.Show("Telefon musí být 9 číslic.");
                validni = false;
                return;
            }

            // Jednoduchá kontrola emailu
            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Neplatný formát emailu.");
                validni = false;
                return;
            }

            // Jméno a příjmení musí být pouze z písmen
            if (!jmeno.All(char.IsLetter) || !prijmeni.All(char.IsLetter))
            {
                MessageBox.Show("Jméno a příjmení musí obsahovat pouze písmena.");
                validni = false;
                return;
            }

            // Bydliště může obsahovat písmena, čísla a mezery
            if (!bydliste.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || char.IsDigit(c)))
            {
                MessageBox.Show("Bydliště může obsahovat pouze písmena, číslice a mezery.");
                validni = false;
                return;
            }
        }

        // Úprava názvů sloupců v DataGridu
        private void dgData_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Cancel = true; // ID se nebude zobrazovat
                    break;
                case "Jmeno":
                    e.Column.Header = "Jméno";
                    break;
                case "Prijmeni":
                    e.Column.Header = "Příjmení";
                    break;
                case "Bydliste":
                    e.Column.Header = "Bydliště";
                    break;
                case "Telefon":
                    e.Column.Header = "Telefon";
                    break;
                case "Email":
                    e.Column.Header = "Email";
                    break;
            }
        }
    }
}