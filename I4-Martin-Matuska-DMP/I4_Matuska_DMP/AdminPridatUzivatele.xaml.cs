using System.Windows;
using System.Windows.Controls;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminPridatUzivatele.xaml
    /// </summary>
    public partial class AdminPridatUzivatele : Window
    {
        public AdminPridatUzivatele()
        {
            InitializeComponent(); // Inicializace UI prvků
            NacistData();          // Načtení dat po otevření okna
        }

        // Připojovací řetězec k databázi
        string pripojovaciRetezec = $@"Server=dmp-matuska-ms-d727.f.aivencloud.com;Port=28575;Database=defaultdb;User ID=avnadmin;Password=AVNS_7M0AKfZBuDrJ7hxb2J0;SslMode=Required;";

        // Seznam běžných uživatelů
        List<Prihlaseni> uzivatele = new List<Prihlaseni>();

        // Seznam administrátorů
        List<Prihlaseni> administratori = new();

        // Seznam rolí pro ComboBox
        List<string> role = new();

        // Tlačítko Zpět
        private void btnZpet_Click(object sender, RoutedEventArgs e)
        {
            OknoAdmin okno = new OknoAdmin();
            this.Close(); // Zavření aktuálního okna
            okno.Show();  // Otevření admin okna
        }

        // Tlačítko pro přidání uživatele / administrátora
        private void btnPridatUzivatele_Click(object sender, RoutedEventArgs e)
        {
            // Starší verze kódu pro MSSQL je zakomentovaná nahoře

            // Pokud je v ComboBoxu vybrán User, přidá běžného uživatele
            if ((string)cbVyber.SelectedItem == "User")
            {
                PridatUzivatele();
                ObnovitData();
            }
            // Pokud je vybrán Admin, přidá administrátora
            else if ((string)cbVyber.SelectedItem == "Admin")
            {
                PridatAdminstartora();
                ObnovitData();
            }
        }

        // Tlačítko pro změnu hesla
        private void btnZmenitHeslo_Click(object sender, RoutedEventArgs e)
        {
            int vybraneId = 0, IdUser = 0;

            try
            {
                // Získání ID vybraného uživatele z DataGridu
                vybraneId = ((Prihlaseni)dgUzivatele.SelectedItem).Id;

                // Najde ID role "User"
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    string textPrikazu = "SELECT Id FROM RolePrihlaseni WHERE Nazev = @nazev";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@nazev", "User");

                    object roleIdObjekt = prikaz.ExecuteScalar();

                    if (roleIdObjekt != null)
                    {
                        IdUser = Convert.ToInt32(roleIdObjekt);
                    }
                    else
                    {
                        MessageBox.Show("Role 'User' nebyla nalezena v databázi.");
                    }

                    pripojeni.Close();
                }

                // Změní heslo jen uživateli s rolí User
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    string textPrikazu = "UPDATE Prihlaseni SET Heslo = @Heslo WHERE Id = @Id AND FK_IdRolePrihlaseni = @FK_IdRolePrihlaseni";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                    string hesloHash = vygenerovatHeslo(); // vygeneruje nové heslo a hash

                    prikaz.Parameters.AddWithValue("@Heslo", hesloHash);
                    prikaz.Parameters.AddWithValue("@Id", vybraneId);
                    prikaz.Parameters.AddWithValue("@FK_IdRolePrihlaseni", IdUser);

                    prikaz.ExecuteNonQuery();
                    pripojeni.Close();
                }

                ObnovitData();
            }
            catch
            {
                MessageBox.Show("Vyberte prosím uživatele na změnu hesla.");
            }
        }

        // Tlačítko pro smazání uživatele / administrátora
        private void btnSmazatUzivatele_Click(object sender, RoutedEventArgs e)
        {
            var potvrzeni = MessageBox.Show(
            "Opravdu chcete smazat uživatele/administrátora?",
            "Potvrzení",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);
            if (potvrzeni != MessageBoxResult.Yes)
                return;
            try
            {
                // Získání ID vybraného záznamu
                int vybraneId = ((Prihlaseni)dgUzivatele.SelectedItem).Id;

                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    string textPrikazu = "DELETE FROM Prihlaseni WHERE Id = @Id";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    prikaz.Parameters.AddWithValue("@Id", vybraneId);

                    prikaz.ExecuteNonQuery();
                    pripojeni.Close();
                }

                ObnovitData();
            }
            catch
            {
                MessageBox.Show("Vyberte prosím uživatele k smazání .");
            }
        }

        // Změna výběru role v ComboBoxu
        private void cbVyber_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Pokud je vybrán Admin
            if ((string)cbVyber.SelectedItem == "Admin")
            {
                administratori.Clear();

                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    // Načte všechny administrátory
                    string textPrikazu = "SELECT Prihlaseni.Id, " +
                                        "Prihlaseni.Login, " +
                                        "Prihlaseni.Heslo, " +
                                        "RolePrihlaseni.Id, " +
                                        "RolePrihlaseni.Nazev " +
                                        "FROM Prihlaseni " +
                                        "JOIN RolePrihlaseni ON Prihlaseni.FK_IdRolePrihlaseni = RolePrihlaseni.Id " +
                                        "WHERE RolePrihlaseni.Nazev = 'Admin'";

                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    MySqlDataReader cteni = prikaz.ExecuteReader();

                    while (cteni.Read())
                    {
                        Prihlaseni administrator = new Prihlaseni();
                        administrator.Id = cteni.GetInt32(0);
                        administrator.Login = cteni.GetString(1);
                        administrator.Heslo = cteni.GetString(2);
                        administrator.RoleId = cteni.GetInt32(3);
                        administrator.RoleNazev = cteni.GetString(4);

                        administratori.Add(administrator);
                    }
                }

                // Zobrazení administrátorů v DataGridu
                dgUzivatele.ItemsSource = administratori;

                // Úprava textů tlačítek a popisku
                btnPridatUzivatele.Content = "Přidat administrátora";
                btnSmazatUzivatele.Content = "Smazat administrátora";
                LoginPopis.Text = "Login administrátora";
            }
            // Pokud je vybrán User
            else if ((string)cbVyber.SelectedItem == "User")
            {
                uzivatele.Clear();

                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    // Načte všechny běžné uživatele
                    string textPrikazu = "SELECT Prihlaseni.Id, " +
                                        "Prihlaseni.Login, " +
                                        "Prihlaseni.Heslo, " +
                                        "RolePrihlaseni.Id, " +
                                        "RolePrihlaseni.Nazev " +
                                        "FROM Prihlaseni " +
                                        "JOIN RolePrihlaseni ON Prihlaseni.FK_IdRolePrihlaseni = RolePrihlaseni.Id " +
                                        "WHERE RolePrihlaseni.Nazev = 'User'";

                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    MySqlDataReader cteni = prikaz.ExecuteReader();

                    while (cteni.Read())
                    {
                        Prihlaseni uzivatel = new Prihlaseni();
                        uzivatel.Id = cteni.GetInt32(0);
                        uzivatel.Login = cteni.GetString(1);
                        uzivatel.Heslo = cteni.GetString(2);
                        uzivatel.RoleId = cteni.GetInt32(3);
                        uzivatel.RoleNazev = cteni.GetString(4);

                        uzivatele.Add(uzivatel);
                    }

                    cteni.Close();
                }

                // Zobrazení uživatelů v DataGridu
                dgUzivatele.ItemsSource = uzivatele;

                // Úprava textů tlačítek a popisku
                btnPridatUzivatele.Content = "Přidat uživatele";
                btnSmazatUzivatele.Content = "Smazat uživatele";
                LoginPopis.Text = "Číslo zahrady (login)";
            }
        }

        // Načtení dat při spuštění okna
        private void NacistData()
        {
            try
            {
                // Výchozí načtení běžných uživatelů
                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    string textPrikazu = "SELECT \r\n    p.Id,\r\n    p.Login,\r\n    p.Heslo,\r\n    p.FK_IdRolePrihlaseni AS RoleId,\r\n    r.Nazev AS RoleNazev\r\nFROM Prihlaseni p\r\nLEFT JOIN RolePrihlaseni r ON p.FK_IdRolePrihlaseni = r.Id;";

                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    MySqlDataReader cteni = prikaz.ExecuteReader();

                    while (cteni.Read())
                    {
                        Prihlaseni uzivatel = new Prihlaseni();
                        uzivatel.Id = Convert.ToInt32(cteni["Id"]);
                        uzivatel.Login = Convert.ToString(cteni["Login"]);
                        uzivatel.Heslo = Convert.ToString(cteni["Heslo"]);
                        uzivatel.RoleId = Convert.ToInt32(cteni["RoleId"]);
                        uzivatel.RoleNazev = Convert.ToString(cteni["RoleNazev"]);

                        uzivatele.Add(uzivatel);
                    }

                    cteni.Close();
                }

                // Zobrazení uživatelů v DataGridu
                dgUzivatele.ItemsSource = uzivatele;

                // Vymazání a znovunačtení rolí do ComboBoxu
                cbVyber.Items.Clear();
                role.Clear();

                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    string textPrikazu = "SELECT RolePrihlaseni.Nazev FROM RolePrihlaseni";
                    MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                    MySqlDataReader cteni = prikaz.ExecuteReader();

                    while (cteni.Read())
                    {
                        role.Add(textPrikazu = cteni.GetString(0));
                    }

                    cteni.Close();

                    foreach (var item in role)
                    {
                        cbVyber.Items.Add(item);
                    }

                    // Pokus o nastavení výchozí role User
                    int cbId = 1;
                    foreach (var item in role)
                    {
                        if (item == "User")
                            if ((string)cbVyber.SelectedItem == item)
                                cbVyber.SelectedIndex = cbId;
                        cbId++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chyba při načítání dat: " + ex.Message);
            }
        }

        // Přidání běžného uživatele
        private void PridatUzivatele()
        {
            int IdUser = 0;
            bool obsahuje = false;
            string login = tbLogin.Text;

            // Kontrola loginu
            if (string.IsNullOrWhiteSpace(login) && !login.All(char.IsLetterOrDigit))
            {
                MessageBox.Show("Přihlašovací jméno může obsahovat pouze čísla, nebo písmena");
                return;
            }

            try
            {
                // U uživatele se očekává číselný login
                int novyLogin = Convert.ToInt32(tbLogin.Text);

                // Kontrola duplicity loginu
                for (int i = 0; i < uzivatele.Count; i++)
                {
                    if (uzivatele[i].Login == tbLogin.Text.Trim())
                        obsahuje = true;
                }

                if (!obsahuje)
                {
                    // Vygeneruje heslo a uloží hash
                    string hesloHash = vygenerovatHeslo();

                    // Načte ID role User
                    using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                    {
                        pripojeni.Open();

                        string textPrikazu = "SELECT Id FROM RolePrihlaseni WHERE Nazev = @nazev";
                        MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                        prikaz.Parameters.AddWithValue("@nazev", "User");

                        object roleIdObjekt = prikaz.ExecuteScalar();

                        if (roleIdObjekt != null)
                        {
                            IdUser = Convert.ToInt32(roleIdObjekt);
                        }
                        else
                        {
                            MessageBox.Show("Role 'User' nebyla nalezena v databázi.");
                        }
                    }

                    // Vloží nového uživatele do databáze
                    if (tbLogin.Text.Length > 0)
                    {
                        using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                        {
                            pripojeni.Open();

                            string textPrikazu = "INSERT INTO Prihlaseni (Login, Heslo, FK_IdRolePrihlaseni) VALUES (@Login, @Heslo, @FK_IdRolePrihlaseni)";
                            MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                            prikaz.Parameters.AddWithValue("@Login", login);
                            prikaz.Parameters.AddWithValue("@Heslo", hesloHash);
                            prikaz.Parameters.AddWithValue("@FK_IdRolePrihlaseni", IdUser);

                            prikaz.ExecuteNonQuery();
                        }
                        MessageBox.Show("Uživatel byl úspěšně přidán.");
                    }
                    else
                    {
                        MessageBox.Show("Zadejte prosím platný login.");
                    }
                }
                else
                {
                    MessageBox.Show("Uživatel s tímto loginem již existuje.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chyba při přidávání uživatele: " + ex.Message);
            }

            ObnovitData();
        }

        // Přidání administrátora
        private void PridatAdminstartora()
        {
            int IdAdmin = 0;
            bool obsahuje = false;
            string login = tbLogin.Text;

            // Kontrola loginu
            if (string.IsNullOrWhiteSpace(login) || !login.All(char.IsLetterOrDigit))
            {
                MessageBox.Show("Přihlašovací jméno může obsahovat pouze čísla, nebo písmena");
                return;
            }

            try
            {
                // Kontrola duplicity loginu
                foreach (var item in administratori)
                {
                    if (item.Login == tbLogin.Text.Trim())
                        obsahuje = true;
                }

                if (!obsahuje)
                {
                    // Vygeneruje heslo a uloží hash
                    string hesloHash = vygenerovatHeslo();

                    // Načte ID role Admin
                    using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                    {
                        pripojeni.Open();

                        string textPrikazu = "SELECT Id FROM RolePrihlaseni WHERE Nazev = @nazev";
                        MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);
                        prikaz.Parameters.AddWithValue("@nazev", "Admin");

                        object roleIdObjekt = prikaz.ExecuteScalar();

                        if (roleIdObjekt != null)
                        {
                            IdAdmin = Convert.ToInt32(roleIdObjekt);
                        }
                        else
                        {
                            MessageBox.Show("Role 'Admin' nebyla nalezena v databázi.");
                        }
                    }

                    // Vloží nového administrátora do databáze
                    if (tbLogin.Text is not null)
                    {
                        using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                        {
                            pripojeni.Open();

                            string textPrikazu = "INSERT INTO Prihlaseni (Login, Heslo, FK_IdRolePrihlaseni) VALUES (@Login, @Heslo, @FK_IdRolePrihlaseni)";
                            MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                            prikaz.Parameters.AddWithValue("@Login", login);
                            prikaz.Parameters.AddWithValue("@Heslo", hesloHash);
                            prikaz.Parameters.AddWithValue("@FK_IdRolePrihlaseni", IdAdmin);

                            prikaz.ExecuteNonQuery();
                        }
                        MessageBox.Show("Administrátor byl úspěšně přidán.");
                    }
                    else
                    {
                        MessageBox.Show("Zadejte prosím platný login.");
                    }
                }
                else
                {
                    MessageBox.Show("Uživatel s tímto loginem již existuje.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chyba při přidávání administrátora: " + ex.Message);
            }

            ObnovitData();
        }

        // Vygeneruje náhodné heslo, zobrazí ho uživateli a vrátí hash
        private string vygenerovatHeslo()
        {
            Random random = new Random();
            string vygenerovaneHeslo = "";
            string hesloHash = "";

            // Generování 8 znaků hesla
            for (int i = 0; i < 8; i++)
            {
                int typ = random.Next(3);

                if (typ == 0)
                    vygenerovaneHeslo += (char)random.Next(48, 58); // číslice
                else if (typ == 1)
                    vygenerovaneHeslo += (char)random.Next(65, 91); // velká písmena
                else
                    vygenerovaneHeslo += (char)random.Next(97, 123); // malá písmena
            }

            // Hashování hesla pomocí BCrypt
            hesloHash = BCrypt.Net.BCrypt.EnhancedHashPassword(vygenerovaneHeslo, 13);
            MessageBox.Show(BCrypt.Net.BCrypt.EnhancedVerify(vygenerovaneHeslo, hesloHash).ToString());

            // Zobrazení vygenerovaného hesla
            MessageBox.Show("Vygenerované heslo: " + vygenerovaneHeslo);

            return hesloHash;
        }

        // Obnovení dat po změně
        private void ObnovitData()
        {
            uzivatele.Clear();
            NacistData();
            dgUzivatele.ItemsSource = null;
            dgUzivatele.ItemsSource = uzivatele;
        }

        // Přepis názvů sloupců v DataGridu
        private void dgUzivatele_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Cancel = true; // ID se nezobrazí
                    break;
                case "Login":
                    e.Column.Header = "Login";
                    break;
                case "Heslo":
                    e.Column.Header = "Heslo";
                    break;
                case "RoleId":
                    e.Cancel = true;
                    break;
                case "RoleNazev":
                    e.Column.Header = "Role";
                    break;
            }
        }
    }
}