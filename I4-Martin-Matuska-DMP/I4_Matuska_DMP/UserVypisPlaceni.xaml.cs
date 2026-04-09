using System.Windows;
using MySqlConnector;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro UserVypisPlaceni.xaml
    /// </summary>
    public partial class UserVypisPlaceni : Window
    {
        public UserVypisPlaceni()
        {
            InitializeComponent(); // Inicializace UI prvků
            NacistData();          // Načtení dat z databáze
            dgData.ItemsSource = data; // Napojení seznamu na DataGrid
        }

        // Připojovací řetězec k databázi
        string pripojovaciRetezec = $@"Server=dmp-matuska-ms-d727.f.aivencloud.com;Port=28575;Database=defaultdb;User ID=avnadmin;Password=AVNS_7M0AKfZBuDrJ7hxb2J0;SslMode=Required;";

        // Seznam dat pro zobrazení plateb
        List<AdminZahradyTrida> data = new List<AdminZahradyTrida>();

        // Načtení dat z tabulky Zahrada
        private void NacistData()
        {
            using (MySqlConnection pripojeni = new MySqlConnection(pripojovaciRetezec))
            {
                pripojeni.Open(); // Otevření spojení s databází

                string textPrikazu = @"SELECT
                    z.Id,
                    z.PocetClenu,
                    z.Rozloha,
                    a.NajemKcM2 AS NajemKcM2,
                    z.NajemKcCelkem,
                    a.CenaVodyM3 AS CenaVodyM3,
                    z.VodaPocatek,
                    z.VodaKonec,
                    z.SpotrebaVody,
                    z.SpotrebaKc,
                    a.UnikVodyKc AS UnikVody,
                    a.PSVKc AS PSVKc,
                    z.VodaKcCelkem,
                    z.ClenskyPrispevek,
                    z.ClenskyPrispevekCelkem,
                    z.OrganizacniPrispevek,
                    z.OsadniPrispevek,
                    z.Preplatky,
                    z.Nedoplatky,
                    z.CelkemKc,
                    CONCAT(n.Jmeno, ' ', n.Prijmeni) AS NajemceJmeno,
                    CONCAT(p.Jmeno, ' ', p.Prijmeni) AS PodnajemceJmeno,
                    CONCAT(u.Jmeno, ' ', u.Prijmeni) AS UsekarJmeno,
                    o.Varianta AS OsadaNazev
                FROM Zahrada z
                LEFT JOIN AdminUprava a ON z.FK_NajemKcM2 = a.Id
                LEFT JOIN Najemce n ON z.FK_IdNajemce = n.Id
                LEFT JOIN Podnajemce p ON z.FK_IdPodnajemce = p.Id
                LEFT JOIN Usekar u ON z.FK_IdUsekar = u.Id
                LEFT JOIN Osada o ON z.FK_Osada = o.Id;"; 
                MySqlCommand prikaz = new MySqlCommand(textPrikazu, pripojeni);

                using (MySqlDataReader cteni = prikaz.ExecuteReader())
                {
                    // Prochází všechny řádky z databáze
                    while (cteni.Read())
                    {
                        // Převod načtených dat do objektu a přidání do seznamu
                        data.Add(new AdminZahradyTrida
                        {
                            Id = (long)cteni["Id"],
                            PocetClenu = Convert.ToInt32(cteni["PocetClenu"]),
                            Rozloha = Convert.ToSingle(cteni["Rozloha"]),
                            NajemKcM2 = Convert.ToSingle(cteni["NajemKcM2"]),
                            NajemCelkem = Convert.ToSingle(cteni["NajemKcCelkem"]),
                            CenaVodyM3 = Convert.ToSingle(cteni["CenaVodyM3"]),
                            VodaPocatek = Convert.ToSingle(cteni["VodaPocatek"]),
                            VodaKonec = Convert.ToSingle(cteni["VodaKonec"]),
                            SpotrebaVody = Convert.ToSingle(cteni["SpotrebaVody"]),
                            SpotrebaKc = Convert.ToSingle(cteni["SpotrebaKc"]),
                            UnikVody = Convert.ToSingle(cteni["UnikVody"]),
                            PSVKc = Convert.ToSingle(cteni["PSVKc"]),
                            VodaKcCelkem = Convert.ToSingle(cteni["VodaKcCelkem"]),
                            ClenskyPrispevek = Convert.ToInt32(cteni["ClenskyPrispevek"]),
                            ClenskyPrispevekCelkem = Convert.ToInt32(cteni["ClenskyPrispevekCelkem"]),
                            OrganizacniPrispevek = Convert.ToInt32(cteni["OrganizacniPrispevek"]),
                            OsadniPrispevek = Convert.ToInt32(cteni["OsadniPrispevek"]),
                            OsadaNazev = cteni["OsadaNazev"].ToString(),
                            Preplatky = Convert.ToSingle(cteni["Preplatky"]),
                            Nedoplatky = Convert.ToSingle(cteni["Nedoplatky"]),
                            CelkemKc = Convert.ToSingle(cteni["CelkemKc"]),
                            NajemceJmeno = cteni["NajemceJmeno"].ToString(),
                            PodnajemceJmeno = cteni["PodnajemceJmeno"] == DBNull.Value ? "" : cteni["PodnajemceJmeno"].ToString(),
                            UsekarJmeno = cteni["UsekarJmeno"].ToString()
                        });
                    }
                }
            }
        }

        private void dgData_AutoGeneratingColumn(object sender, System.Windows.Controls.DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id":
                    e.Column.Header = "Číslo zahrady";
                    break;
                case "PocetClenu":
                    e.Column.Header = "Počet členů";
                    break;
                case "Rozloha":
                    e.Column.Header = "Rozloha (m²)";
                    break;
                case "NajemKcM2":
                    e.Column.Header = "Nájem Kč/m²";
                    break;
                case "NajemKcCelkem":
                    e.Column.Header = "Nájem celkem (Kč)";
                    break;
                case "CenaVodyM3":
                    e.Column.Header = "Cena vody Kč/m³";
                    break;
                case "VodaPocatek":
                    e.Column.Header = "Voda počátek (m³)";
                    break;
                case "VodaKonec":
                    e.Column.Header = "Voda konec (m³)";
                    break;
                case "SpotrebaVody":
                    e.Column.Header = "Spotřeba vody (m³)";
                    break;
                case "SpotrebaKc":
                    e.Column.Header = "Spotřeba Kč";
                    break;
                case "UnikVody":
                    e.Column.Header = "Únik vody (Kč)";
                    break;
                case "PSVKc":
                    e.Column.Header = "PSV (Kč)";
                    break;
                case "VodaKcCelkem":
                    e.Column.Header = "Voda celkem (Kč)";
                    break;
                case "ClenskyPrispevek":
                    e.Column.Header = "Členský příspěvek (Kč)";
                    break;
                case "ClenskyPrispevekCelkem":
                    e.Column.Header = "Členský příspěvek celkem (Kč)";
                    break;
                case "OrganizacniPrispevek":
                    e.Column.Header = "Organizační příspěvek (Kč)";
                    break;
                case "OsadniPrispevek":
                    e.Column.Header = "Osadní příspěvek (Kč)";
                    break;
                case "Osada":
                    e.Cancel = true;
                    break;
                case "Preplatky":
                    e.Column.Header = "Přeplatky (Kč)";
                    break;
                case "Nedoplatky":
                    e.Column.Header = "Nedoplatky (Kč)";
                    break;
                case "CelkemKc":
                    e.Column.Header = "Celkem (Kč)";
                    break;
                case "IdNajemce":
                    e.Cancel = true;
                    break;
                case "IdPodnajemce":
                    e.Cancel = true;
                    break;
                case "Usekar":
                    e.Cancel = true;
                    break;
                case "NajemceJmeno":
                    e.Cancel = true;
                    break;
                case "PodnajemceJmeno":
                    e.Cancel = true;
                    break;
                case "UsekarJmeno":
                    e.Cancel = true;
                    break;
                case "OsadaNazev":
                    e.Cancel = true;
                    break;
            }
        }
    }
}