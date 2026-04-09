using System.Windows;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro AdminVyber.xaml
    /// </summary>
    public partial class AdminVyber : Window
    {
        public AdminVyber()
        {
            InitializeComponent(); // Inicializace UI

            // Nastavení textu podle zvolené akce (globální proměnná Admin.Funkce)
            if (Admin.Funkce == "Pridat")
                text.Text = "Vyberte prosím, co chcete přidat.";

            if (Admin.Funkce == "Zobrazit")
                text.Text = "Vyberte prosím, co chcete zobrazit";

            if (Admin.Funkce == "Upravit")
                text.Text = "Vyberte prosím, co chcete upravit.";

            if (Admin.Funkce == "Smazat")
                text.Text = "Vyerte prosím, co chcete smazat.";
        }

        // Tlačítko zpět → návrat do hlavního admin okna
        private void btnZpet_Click(object sender, RoutedEventArgs e)
        {
            OknoAdmin okno = new OknoAdmin();
            this.Close();  // zavře aktuální okno
            okno.Show();   // otevře Admin hlavní okno
        }

        // Otevření okna Vyúčtování
        private void btnVyuctovani_Click(object sender, RoutedEventArgs e)
        {
            AdminVyuctovani okno = new AdminVyuctovani();
            this.Close();
            okno.Show();
        }

        // Otevření správy úseků
        private void btnUsek_Click(object sender, RoutedEventArgs e)
        {
            AdminUsek okno = new AdminUsek();
            this.Close();
            okno.Show();
        }

        // Otevření správy nájemců
        private void btnNajemci_Click(object sender, RoutedEventArgs e)
        {
            AdminNajemci okno = new AdminNajemci();
            this.Close();
            okno.Show();
        }

        // Otevření správy podnájemců
        private void btnPodnajemci_Click(object sender, RoutedEventArgs e)
        {
            AdminPodnajemci okno = new AdminPodnajemci();
            this.Close();
            okno.Show();
        }

        // Otevření správy úsekářů
        private void btnUsekar_Click(object sender, RoutedEventArgs e)
        {
            AdminUsekar okno = new AdminUsekar();
            this.Close();
            okno.Show();
        }

        // Otevření správy osad
        private void btnOsada_Click(object sender, RoutedEventArgs e)
        {
            AdminOsada okno = new AdminOsada();
            this.Close();
            okno.Show();
        }

        // Otevření správy zahrad
        private void btnZahrada_Click(object sender, RoutedEventArgs e)
        {
            AdminZahrady okno = new AdminZahrady();
            this.Close();
            okno.Show();
        }

        // Otevření správy účtů
        private void btnUcet_Click(object sender, RoutedEventArgs e)
        {
            AdminUcet okno = new AdminUcet();
            this.Close();
            okno.Show();
        }
    }
}