using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent(); // Inicializace UI prvků
            NacistData(); // Načte uživatele z databáze
        }

        // Připojovací řetězec k databázi
        string pripojovaciRetezec = $@"Server=dmp-matuska-ms-d727.f.aivencloud.com;Port=28575;Database=defaultdb;User ID=avnadmin;Password=AVNS_7M0AKfZBuDrJ7hxb2J0;SslMode=Required;";

        // Seznam uživatelů načtených z databáze
        List<Prihlaseni> uzivatele = new List<Prihlaseni>();

        // Kliknutí na tlačítko Přihlásit
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            bool prihlaseni = false; // Proměnná pro zjištění, zda proběhlo úspěšné přihlášení

            try
            {
                // Projde všechny načtené uživatele
                foreach (var item in uzivatele)
                {
                    if (TbPrihlaseni.Text == item.Login && BCrypt.Net.BCrypt.EnhancedVerify(TbHeslo.Password, item.Heslo) && item.RoleNazev.Trim() == "Admin")
                    {
                        // Uloží údaje admina do statické třídy
                        Admin.Jmeno = item.Login;
                        Admin.Heslo = item.Heslo;

                        // Otevře admin okno
                        OknoAdmin okno = new OknoAdmin();
                        this.Close();
                        okno.Show();
                        return;
                    }
                    // Přihlášení běžného uživatele
                    else if (TbPrihlaseni.Text == item.Login && BCrypt.Net.BCrypt.EnhancedVerify(TbHeslo.Password, item.Heslo) && item.RoleNazev == "User")
                    {
                        // Otevře uživatelské okno
                        OknoUser okno = new OknoUser();
                        this.Close();
                        okno.Show();
                        return;
                    }
                }
                // Pokud se nikdo nepřihlásil, zobrazí chybovou hlášku
                if (!prihlaseni)
                {
                    Chyba.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chyba při přihlášení: " + ex.Message);
            }
        }

        // Pokračování jako host po kliknutí na text
        private void HostPokracovani_MouseDown(object sender, MouseButtonEventArgs e)
        {
            OknoHost okno = new OknoHost();
            this.Close();
            okno.Show();
        }

        // Načtení přihlašovacích údajů z databáze
        private void NacistData()
        {
            try
            {
                uzivatele.Clear(); // Vymaže starý seznam uživatelů

                using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
                {
                    pripojeni.Open();

                    // SQL dotaz pro načtení uživatelů a jejich rolí
                    string textPrikazu = "SELECT \r\n    p.Id,\r\n    p.Login,\r\n    p.Heslo,\r\n    p.FK_IdRolePrihlaseni AS RoleId,\r\n    r.Nazev AS RoleNazev\r\nFROM Prihlaseni p\r\nLEFT JOIN RolePrihlaseni r \r\n    ON p.FK_IdRolePrihlaseni = r.Id;";

                    MySqlCommand prikaz = new(textPrikazu, pripojeni);
                    MySqlDataReader cteni = prikaz.ExecuteReader();

                    // Prochází výsledky a ukládá je do seznamu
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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chyba při načítání dat: " + ex.Message);
            }
        }
    }
}