using System.Windows;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro OknoHost.xaml
    /// </summary>
    public partial class OknoHost : Window
    {
        public OknoHost()
        {
            InitializeComponent(); // Inicializace UI prvků
        }

        // Tlačítko "Úvod" – zobrazí historii organizace
        private void btnUvod_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Historie a současnost"; // Nastavení nadpisu
            obsah.Text = "... dlouhý text o historii ..."; // Obsah (zkráceno kvůli přehlednosti)
        }

        // Tlačítko "Kde nás najdete / provoz" – zobrazí provozní informace
        private void btnNajdete_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Provoz kanceláře";
            obsah.Text = "... informace o otevírací době ...";
        }

        // Tlačítko "Nájemné" – informace o platbě nájmu
        private void btnNajemne_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Platba nájemného";
            obsah.Text = "... informace o nájemném ...";
        }

        // Tlačítko "Voda" – informace o ceně vody
        private void btnVoda_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Platba za spotřebovanou vodu";
            obsah.Text = "... informace o vodě ...";
        }

        // Tlačítko "Příspěvky" – vysvětlení poplatků
        private void btnPrispevky_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Co jsou a k čemu slouží";
            obsah.Text = "... informace o příspěvcích ...";
        }

        // Tlačítko "Poplatek" – informace pro nečleny
        private void btnPoplatek_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "S nečleny ČZS uzavírá ZO smlouvu...";
            obsah.Text = "... informace o poplatku ...";
        }

        // Tlačítko "Zápisné" – informace pro nové členy
        private void btnZapisne_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Výše zápisného pro nového člena ČZS";
            obsah.Text = "... informace o zápisném ...";
        }

        // Tlačítko "Číslo účtu" – zobrazí bankovní údaje
        private void btnCisloUctu_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Číslo účtu a několik dalších informací";
            obsah.Text = "... číslo účtu a VS ...";
        }

        // Tlačítko "Výbor" – zobrazí členy výboru
        private void btnVybor_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Složení výboru ZO";
            obsah.Text = "... seznam členů výboru ...";
        }

        // Tlačítko "Komise" – zobrazí kontrolní komisi
        private void btnKomise_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Složení kontrolní komise";
            obsah.Text = "... seznam komise ...";
        }

        // Tlačítko "Osady" – otevře okno se seznamem osad
        private void btnOsady_Click(object sender, RoutedEventArgs e)
        {
            UserOsady okno = new UserOsady(); // Vytvoří nové okno
            okno.Show(); // Zobrazí ho (neukončuje aktuální okno)
        }
    }
}