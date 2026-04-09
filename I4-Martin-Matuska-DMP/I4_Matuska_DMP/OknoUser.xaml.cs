using System.Windows;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro OknoUser.xaml
    /// </summary>
    public partial class OknoUser : Window
    {
        public OknoUser()
        {
            InitializeComponent(); // Inicializace UI prvků

            // Výchozí zobrazený text po otevření okna
            nadpisZmena.Text = "Historie a současnost";
            obsah.Text = "Základní organizace byla založena 15. března 1958. Zahrádkové osady jsou kolem města v místech, která dříve ležela ladem a zarůstala plevelem.\r\n\r\nSvého největšího rozmachu docílila základní organizace v letech 1980 až 1989. Koncem roku 1989 měla 15 osad, 1250 zahrádek a 1620 členů, kteří hospodařili na 75 ha půdy. \r\n\r\nZO patřila k největším v okrese Karlovy Vary i v celé ČR. Zahrádkáři pořádali vlastní plesy, zájezdy, výstavy...měli prodejní kiosek, kde prodávali své přebytky, nákladní auto, vydávali zdarma čtvrtletně Informační zpravodaj pro své členy, atd. \r\n\r\nPodíleli se na veřejném i kulturním rozvoji města. Obdrželi spousty ocenění v rámci okresu, kraje i republiky. \r\n\r\nProvozovali spolkový dům Růže, ve kterém byly pořádány schůze, konference, ale i zábavy, výstavy. Byla zde moštárna, která sloužila širokému okolí  Karlovarska. Zahrádkáři zde mohli levněji nakoupit hnojiva a ostatní potřeby pro zahrádkáře.\r\n\r\nZměny, které nastaly ve společnosti v devadesátých letech, se dotkly i naší ZO. Dům Růže musel být vrácen. Některé osady zanikly, když se pozemky vrátily původním majitelům. Jiné přešly do soukromého vlastnictví, u dalších došlo k úbytku parcel, které ustoupily výstavbě. \r\n\r\nNejvětší osada č. 10 Za zimním stadionem (347 zahr.) měla víc jak šest let ve výpovědi třetinu parcel. Zahrádkáři je měli od města bez nájmu ve výpůjčce, protože se zde měly provádět stavební práce.  Od 1.1.2016 město zrušilo své rozhodnutí a vrátilo ZO tyto parcely zpět do pronájmu. Tím bylo potvrzeno, že na parcelách se stavět nebude a zahrádkáři mohou mít klid.\r\n\r\nV současnosti je na pozemcích města ve 13 osadách 635 zahrádek a registrujeme 797 členů ČZS, kteří pracují na 29,15 ha půdy. Každou osadu řídí osadní výbor. Zástupci jednotlivých osadních výborů jsou členy hlavního výboru ZO.\r\n\r\nRada města rozhodla na svém zasedání  snížit od 1.2.2019 výši nájemného za zahrádky na polovinu. Namísto 2,40 Kč/m2 se platí 1,20 Kč/ m2. Hlavní výbor ZO rozhodnutí RM přijal s povděkem a zaslal na městský úřad děkovný dopis.\r\n\r\nStručné údaje o založení a vzniku jednotlivých osad, o jejich vývoji, kde se nacházejí, kdo osadu vede, kolik má členů atd. jsou uvedeny v menu Historie osad.";
        }

        // Tlačítko "Úvod" – zobrazí základní informace a historii
        private void btnUvod_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Historie a současnost";
            obsah.Text = "Základní organizace byla založena 15. března 1958. Zahrádkové osady jsou kolem města v místech, která dříve ležela ladem a zarůstala plevelem.\r\n\r\nSvého největšího rozmachu docílila základní organizace v letech 1980 až 1989. Koncem roku 1989 měla 15 osad, 1250 zahrádek a 1620 členů, kteří hospodařili na 75 ha půdy. \r\n\r\nZO patřila k největším v okrese Karlovy Vary i v celé ČR. Zahrádkáři pořádali vlastní plesy, zájezdy, výstavy...měli prodejní kiosek, kde prodávali své přebytky, nákladní auto, vydávali zdarma čtvrtletně Informační zpravodaj pro své členy, atd. \r\n\r\nPodíleli se na veřejném i kulturním rozvoji města. Obdrželi spousty ocenění v rámci okresu, kraje i republiky. \r\n\r\nProvozovali spolkový dům Růže, ve kterém byly pořádány schůze, konference, ale i zábavy, výstavy. Byla zde moštárna, která sloužila širokému okolí  Karlovarska. Zahrádkáři zde mohli levněji nakoupit hnojiva a ostatní potřeby pro zahrádkáře.\r\n\r\nZměny, které nastaly ve společnosti v devadesátých letech, se dotkly i naší ZO. Dům Růže musel být vrácen. Některé osady zanikly, když se pozemky vrátily původním majitelům. Jiné přešly do soukromého vlastnictví, u dalších došlo k úbytku parcel, které ustoupily výstavbě. \r\n\r\nNejvětší osada č. 10 Za zimním stadionem (347 zahr.) měla víc jak šest let ve výpovědi třetinu parcel. Zahrádkáři je měli od města bez nájmu ve výpůjčce, protože se zde měly provádět stavební práce.  Od 1.1.2016 město zrušilo své rozhodnutí a vrátilo ZO tyto parcely zpět do pronájmu. Tím bylo potvrzeno, že na parcelách se stavět nebude a zahrádkáři mohou mít klid.\r\n\r\nV současnosti je na pozemcích města ve 13 osadách 635 zahrádek a registrujeme 797 členů ČZS, kteří pracují na 29,15 ha půdy. Každou osadu řídí osadní výbor. Zástupci jednotlivých osadních výborů jsou členy hlavního výboru ZO.\r\n\r\nRada města rozhodla na svém zasedání  snížit od 1.2.2019 výši nájemného za zahrádky na polovinu. Namísto 2,40 Kč/m2 se platí 1,20 Kč/ m2. Hlavní výbor ZO rozhodnutí RM přijal s povděkem a zaslal na městský úřad děkovný dopis.\r\n\r\nStručné údaje o založení a vzniku jednotlivých osad, o jejich vývoji, kde se nacházejí, kdo osadu vede, kolik má členů atd. jsou uvedeny v menu Historie osad.";
        }

        // Tlačítko "Kdy a kde nás najdete" – zobrazí provoz kanceláře
        private void btnNajdete_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Provoz kanceláře";
            obsah.Text = "Hlavní třída 795 (vedle Městské Policie)\r\n \r\n \r\n\r\nPROVOZNÍ HODINY KANCELÁŘE ZO V ROCE 2026\r\n \r\nv úterý v lichý týden, t.j. níže uvedené termíny od 16 do 17 hod.\r\n \r\n13., 27. ledna\r\n10., 24. února\r\n10., 24. března\r\n7., 21. dubna\r\n5., 19. května\r\n2., 16., 30. června\r\n14., 28. července\r\n11., 25. srpna\r\n8., 22. září\r\n6., 20. října\r\n3., 19.(čtvrtek) listopadu\r\n1., 15. prosince\r\n\r\n\r\nSchůzku v kanceláři ZO lze po předchozí telefonické nebo e-mailové dohodě domluvit i mimo provozní hodiny.\r\n \r\n \r\nzoczs.ostrov@seznam.cz\r\nTel. : 728 771 267, 722 144 160";
        }

        // Tlačítko "Platba nájemného" – zobrazí informace o nájemném
        private void btnNajemne_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Platba nájemného";
            obsah.Text = "Nájemné za pronajatý pozemek od města Ostrova od 1.2. 2019 činí 1,20 Kč /m2/ rok.\r\n\r\nTermín splatnosti nájemného (včetně příspěvků a vody) je nově do 28. února 2025.";
        }

        // Tlačítko "Platba za vodu" – zobrazí informace o ceně vody
        private void btnVoda_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Platba za spotřebovanou vodu";
            obsah.Text = "Cena za vodu v roce 2024:  53,88 Kč/m3 (vč. DPH 12%)\r\n\r\n                                           \r\n\r\nVodu (spolu s nájmem a příspěvky) je nutné uhradit nově do 28.2.2025\r\n\r\n \r\n\r\nKe spotřebované vodě zahrádkářem je připočítán rozdíl mezi hlavním vodoměrem osady a součtem vodoměrů odběratelů (zahrádkářů).\r\n\r\nPevná složka vody (PSV) je rozdílná u každé osady podle  připojeného vodoměru a doby připojení dle ceníku dodavatele vody (Vodárny a kanalizace Karlovy Vary).";
        }

        // Tlačítko "Příspěvky" – zobrazí vysvětlení poplatků
        private void btnPrispevky_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Co jsou a k čemu slouží";
            obsah.Text = "Organizační :           slouží k zajištění veškeré činnosti ZO a provozu kanceláře. \r\n\r\n \r\n\r\n2. Osadní         :           je rozdílný u každé osady. S penězi hospodaří osadní výbor. Slouží                                     k pokrytí jejich nákladů na údržbu, na opravy, odměny a ostatní.                                   \r\n\r\n3. Členský       :           je za členskou známku.\r\n\r\n                                    Výši stanoví zasedání Republikové rady ČZS pro každý rok.\r\n\r\n                                    Od roku 2024 je výše členského příspěvku 300 Kč.";
        }

        // Tlačítko "Provozní poplatek" – informace pro nečleny
        private void btnPoplatek_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "S nečleny ČZS uzavírá ZO smlouvu o užívání společného zařízení ZO ČZS";
            obsah.Text = "V případech, kdy je uživatel zahrádky nečlenem ČZS a chce odebírat vodu, musí uzavřít se ZO smlouvu o užívání společného majetku ZO. Provozní poplatek za tuto službu stanovuje členská schůze ZO pro každý rok. Od roku 2024 je ve výši 700 Kč.";
        }

        // Tlačítko "Zápisné" – informace o vstupu nového člena
        private void btnZapisne_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Výše zápisného pro nového člena ČZS";
            obsah.Text = "Při vstupu do ČZS platí nový člen zápisné ve výši 200 Kč při podání přihlášky do ČZS. Výši zápisného odsouhlasilo shromáždění delegátů ZO ČZS 11.3.2017. K tomu uhradí dle Stanov ČZS § 6, odst.2, členský příspěvek ve výši, kterou stanovuje Republiková rada pro každý rok. Od 1.1.2024 je členský příspěvek 300 Kč. Celkem nový člen při vstupu do ČZS uhradí 500 Kč.";
        }

        // Tlačítko "Číslo účtu" – zobrazí bankovní údaje
        private void btnCisloUctu_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Číslo účtu a několik dalších informací";
            obsah.Text = "Číslo účtu ZO :      123-315970247/0100\r\n\r\nVždy uvádějte variabilní symbol platby, kterým je platba přiřazena k zahrádce!\r\n\r\nVariabilní symbol je  pětimístné číslo zahrádky  např. 10001";
        }

        // Tlačítko "Výbor ZO" – zobrazí členy výboru
        private void btnVybor_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Složení výboru ZO";
            obsah.Text = "Výbor tvoří předsedové osad nebo jejich zástupci. Hospodář je členem ČZS a na jednání má hlas poradní.\r\n\r\nVedení ZO:\r\n Funkce\tJméno \tTelefon \te-mail \r\n Předsedkyně\r\n\r\n Netrhová Helena\r\n\r\n728 771 267 \r\n\r\nhelenanetrhova@seznam.cz \r\n\r\n Místopředsedkyně\r\n\r\nSchovancová Marie \r\n\r\n605 544 500\r\n\r\nmarie.schovancova@email.cz \r\n\r\nTajemník \r\n\r\nSekera Pavel \r\n\r\n722 144 160 \r\n\r\np.sekera@seznam.cz \r\n\r\n \r\n\r\n \r\n\r\n\r\n\r\n\r\n\r\n\r\nPředsedové osad:\r\n Osada\tJméno \tTelefon \te-mail \r\n 10\tNovák Václav\t704 426 460 \tosada10.zoostrov@seznam.cz \r\n 20\tBalaž Vladislav\t606 318 268 \tv.balaz@volny.cz \r\n 30\tSekera Pavel\t722 144 160 \tp.sekera@seznam.cz \r\n 40\tPtáčková Jana\t721 113 352 \tjanap44@centrum.cz \r\n 50\tNetrhová Helena\t728 771 267\thelenanetrhova@seznam.cz \r\n 51\tLoukota Jindřich\t602 100 486 \tj.loukota@atlas.cz \r\n 52\tSchovancová Marie\t605 544 500 \tmarie.schovancova@email.cz \r\n 53\tTimko Vladimír\t602 435 754 \ttimkovladimir@seznam.cz \r\n 54 A,C\tKrajc Luboš \t775 669 675\t \r\n 54B\tNutil Eduard\t778 510 485 \tnutilos@seznam.cz \r\n 60\tDvořák Jan\t603 824 860 \t \r\n 61\tJerglová Jindra, Ing.\t776 632 431 \t \r\n 70\tNohejl Michal\t730 127 666 \tkralik.michal@seznam.cz ";
        }

        // Tlačítko "Kontrolní komise ZO" – zobrazí složení kontrolní komise
        private void btnKomise_Click(object sender, RoutedEventArgs e)
        {
            nadpisZmena.Text = "Složení kontrolní komise";
            obsah.Text = "Kontrolní komise ZO dohlíží jsou-li záležitosti základní organizace řádně vedeny a vykonávají-li orgány základní organizace činnost v souladu se zvláštními právními předpisy, stanovami a ostatními vnitrosvazovými normami. § 26 stanov.\r\n\r\n\r\nPředsedkyně:  Kalousková Petrů Stanislava\r\n\r\nČlen:                Bc. Jílka František\r\n\r\nČlenka:            Dostálová Jana";
        }

        // Tlačítko "Jednotlivé osady" – otevře nové okno s přehledem osad
        private void btnOsady_Click(object sender, RoutedEventArgs e)
        {
            UserOsady okno = new UserOsady();
            okno.Show();
        }

        // Tlačítko "Výpis placení" – otevře okno s přehledem plateb
        private void btnPlaceni_Click(object sender, RoutedEventArgs e)
        {
            UserVypisPlaceni okno = new UserVypisPlaceni();
            okno.Show();
        }
    }
}