using System.Windows;
using System.Windows.Controls;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminNajemci.xaml
    /// </summary>
    public partial class AdminNajemci : Window
    {
        public AdminNajemci()
        {
            InitializeComponent(); // Inicializace UI
            NacistData();          // Načtení dat z databáze

            dgData.ItemsSource = data; // Napojení dat na DataGrid

            // Nastavení šířky DataGridu
            dgData.SetValue(Grid.ColumnSpanProperty, 1);

            // Nastavení chování podle zvolené funkce (globální proměnná Admin.Funkce)
            if (Admin.Funkce == "Pridat")
            {
                btnProvest.Content = "Přidat";
            }
            else if (Admin.Funkce == "Zobrazit")
            {
                // Skrytí všech vstupních polí (jen pro čtení)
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

                // DataGrid zabere celé okno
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

        // Připojení k databázi
        string pripojovaciRetezec = $@"Server=dmp-matuska-ms-d727.f.aivencloud.com;Port=28575;Database=defaultdb;User ID=avnadmin;Password=AVNS_7M0AKfZBuDrJ7hxb2J0;SslMode=Required;";

        // Kolekce dat pro DataGrid
        List<AdminNajemciTrida> data = new List<AdminNajemciTrida>();

        // Validace vstupu
        bool validni = true;

        // Tlačítko zpět
        private void btnZpet_Click(object sender, RoutedEventArgs e)
        {
            AdminVyber okno = new AdminVyber();
            this.Close();
            okno.Show();
        }

        // Hlavní tlačítko (Přidat / Upravit / Smazat)
        private void btnProvest_Click(object sender, RoutedEventArgs e)
        {
            if (Admin.Funkce == "Pridat")
            {
                PridatNajemce();
                ObnovitData();
            }
            else if (Admin.Funkce == "Upravit")
            {
                UpravitNajemce();
                ObnovitData();
            }
            else if (Admin.Funkce == "Smazat")
            {
                var potvrzeni = MessageBox.Show(
                "Opravdu chcete smazat nájemce?",
                "Potvrzení",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
                if (potvrzeni != MessageBoxResult.Yes)
                    return;
                SmazatNajemce();
                ObnovitData();
            }
        }

        // Reakce na výběr řádku v DataGridu
        private void dgData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Pouze pro režimy Upravit/Zobrazit
            if (Admin.Funkce == "Upravit" || Admin.Funkce == "Zobrazit")
            {
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    if (dgData.SelectedItem == null)
                        return;

                    var vybrany = (AdminNajemciTrida)dgData.SelectedItem;
                    int Id = vybrany.Id;

                    pripojeni.Open();

                    // Načtení konkrétního nájemce
                    string textPrikazu = "SELECT * FROM Najemce WHERE Id = @Id";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@Id", Id);

                    using (MySqlDataReader cteni = prikaz.ExecuteReader())
                    {
                        while (cteni.Read())
                        {
                            // Naplnění textboxů daty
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

        // Načtení všech nájemců z DB
        private void NacistData()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                string textPrikazu = "SELECT * FROM Najemce";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    while (cteni.Read())
                    {
                        // Naplnění listu daty
                        data.Add(new AdminNajemciTrida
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
            data.Clear();
            NacistData();

            dgData.ItemsSource = null;
            dgData.ItemsSource = data;
        }

        // Přidání nájemce
        private void PridatNajemce()
        {
            kontrolaVstupu();

            if (validni)
            {
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    string textPrikazu = "INSERT INTO Najemce (Jmeno, Prijmeni, Bydliste, Telefon, Email) VALUES (@Jmeno, @Prijmeni, @Bydliste, @Telefon, @Email)";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                    // Parametry (ochrana proti SQL injection)
                    prikaz.Parameters.AddWithValue("@Jmeno", tbJmeno.Text);
                    prikaz.Parameters.AddWithValue("@Prijmeni", tbPrijmeni.Text);
                    prikaz.Parameters.AddWithValue("@Bydliste", tbBydliste.Text);
                    prikaz.Parameters.AddWithValue("@Telefon", tbTelefon.Text);
                    prikaz.Parameters.AddWithValue("@Email", tbEmail.Text);

                    prikaz.ExecuteNonQuery();
                }
                MessageBox.Show("Nájemce byl úspěšně přidán.");
            }
        }

        // Úprava nájemce
        private void UpravitNajemce()
        {
            kontrolaVstupu();

            if (validni)
            {
                if (dgData.SelectedItem == null)
                    return;

                var vybrany = (AdminNajemciTrida)dgData.SelectedItem;
                int Id = vybrany.Id;

                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    string textPrikazu = "UPDATE Najemce SET Jmeno = @Jmeno, Prijmeni = @Prijmeni, Bydliste = @Bydliste, Telefon = @Telefon, Email = @Email WHERE Id = @Id";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                    prikaz.Parameters.AddWithValue("@Jmeno", tbJmeno.Text);
                    prikaz.Parameters.AddWithValue("@Prijmeni", tbPrijmeni.Text);
                    prikaz.Parameters.AddWithValue("@Bydliste", tbBydliste.Text);
                    prikaz.Parameters.AddWithValue("@Telefon", tbTelefon.Text);
                    prikaz.Parameters.AddWithValue("@Email", tbEmail.Text);
                    prikaz.Parameters.AddWithValue("@Id", Id);

                    prikaz.ExecuteNonQuery();
                }
                MessageBox.Show("Nájemce byl úspěšně upraven.");
            }
        }

        // Smazání nájemce
        private void SmazatNajemce()
        {
            int Id = data[dgData.SelectedIndex].Id;

            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open();

                // Nejprve smaže vazby v tabulce Zahrada
                string textPrikazu = "DELETE FROM Zahrada WHERE FK_IdNajemce = @Id";
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", Id);
                prikaz.ExecuteNonQuery();

                // Poté smaže samotného nájemce
                textPrikazu = "DELETE FROM Najemce WHERE Id = @Id";
                prikaz = new MySqlCommand(textPrikazu, pripojeni);
                prikaz.Parameters.AddWithValue("@Id", Id);
                prikaz.ExecuteNonQuery();
            }
        }

        // Validace vstupních dat
        private void kontrolaVstupu()
        {
            validni = true;

            string jmeno = tbJmeno.Text;
            string prijmeni = tbPrijmeni.Text;
            string bydliste = tbBydliste.Text;
            string telefon = tbTelefon.Text;
            string email = tbEmail.Text;

            // Povinná pole
            if (string.IsNullOrWhiteSpace(jmeno) || string.IsNullOrWhiteSpace(prijmeni) || string.IsNullOrWhiteSpace(bydliste) ||
                string.IsNullOrWhiteSpace(telefon) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Všechna pole musí být vyplněna.");
                validni = false;
                return;
            }

            // Telefon = 9 číslic
            if (telefon.Length != 9 || !telefon.All(char.IsDigit))
            {
                MessageBox.Show("Telefon musí být 9 číslic.");
                validni = false;
                return;
            }

            // Email kontrola
            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Neplatný formát emailu.");
                validni = false;
                return;
            }

            // Jméno a příjmení = pouze písmena
            if (!jmeno.All(char.IsLetter) || !prijmeni.All(char.IsLetter))
            {
                MessageBox.Show("Jméno a příjmení musí obsahovat pouze písmena.");
                validni = false;
                return;
            }

            // Bydliště = písmena + čísla + mezery + /
            if (!bydliste.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || char.IsDigit(c) || c == '/'))
            {
                MessageBox.Show("Bydliště může obsahovat pouze písmena, číslice a mezery.");
                validni = false;
                return;
            }
        }

        // Přepis názvů sloupců DataGridu
        private void dgData_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Cancel = true; // skryje ID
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