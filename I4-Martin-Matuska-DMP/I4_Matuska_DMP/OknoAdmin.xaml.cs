using System.Windows;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro OknoAdmin.xaml
    /// </summary>
    public partial class OknoAdmin : Window
    {
        public OknoAdmin()
        {
            InitializeComponent(); // Inicializace UI prvků
        }

        // Tlačítko "Zpět" – návrat na přihlašovací obrazovku
        private void btnZpet_Click(object sender, RoutedEventArgs e)
        {
            MainWindow okno = new MainWindow(); // Vytvoří nové hlavní okno
            this.Close(); // Zavře aktuální okno
            okno.Show(); // Zobrazí hlavní okno
        }

        // Tlačítko "Přidat" – nastaví režim přidávání
        private void btnPridat_Click(object sender, RoutedEventArgs e)
        {
            Admin.Funkce = "Pridat"; // Nastavení globální funkce
            AdminVyber okno = new AdminVyber(); // Otevře výběrové okno
            this.Close();
            okno.Show();
        }

        // Tlačítko "Zobrazit" – nastaví režim zobrazení
        private void btnZobrazit_Click(object sender, RoutedEventArgs e)
        {
            Admin.Funkce = "Zobrazit"; // Nastavení režimu
            AdminVyber okno = new AdminVyber();
            this.Close();
            okno.Show();
        }

        // Tlačítko "Upravit" – nastaví režim úpravy
        private void btnUpravit_Click(object sender, RoutedEventArgs e)
        {
            Admin.Funkce = "Upravit"; // Nastavení režimu
            AdminVyber okno = new AdminVyber();
            this.Close();
            okno.Show();
        }

        // Tlačítko "Smazat" – nastaví režim mazání
        private void btnSmazat_Click(object sender, RoutedEventArgs e)
        {
            Admin.Funkce = "Smazat"; // Nastavení režimu
            AdminVyber okno = new AdminVyber();
            this.Close();
            okno.Show();
        }

        // Tlačítko pro správu uživatelů
        private void btnPridatUzivatele_Click(object sender, RoutedEventArgs e)
        {
            AdminPridatUzivatele okno = new AdminPridatUzivatele(); // Otevře okno pro správu uživatelů
            this.Close();
            okno.Show();
        }

        // Tlačítko pro archivaci dat (překlápění vody)
        private void btnPreklopitData_Click(object sender, RoutedEventArgs e)
        {
            AdminArchivVody okno = new AdminArchivVody(); // Otevře archiv vody
            this.Close();
            okno.Show();
        }
    }
}