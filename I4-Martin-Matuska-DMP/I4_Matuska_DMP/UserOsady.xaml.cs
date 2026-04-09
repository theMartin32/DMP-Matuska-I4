using System.Windows;

namespace I4_Matuska_DMP
{
    /// <summary>
    /// Interakční logika pro UserOsady.xaml
    /// </summary>
    public partial class UserOsady : Window
    {
        public UserOsady()
        {
            InitializeComponent(); // Inicializace UI prvků

            // Výchozí nadpis a úvodní text po otevření okna
            nadpis.Text = "Historie osad";
            obsah.Text = "Stručně vás provedeme historií jednotlivých osad. Od jejich založení až po dnešek. Dozvíte se o tom, kdy byla osada založena, nebo kdy vznikala a jak.  Dozvíte se kde osada leží a kolik je na osadě zahrádek, kolik má členů. A také něco navíc...";
        }

        // Tlačítko „Jednotlivé osady“ – zobrazí úvodní text
        private void btnJednotlive_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Historie osad";
            obsah.Text = "Stručně vás provedeme historií jednotlivých osad. Od jejich založení až po dnešek. Dozvíte se o tom, kdy byla osada založena, nebo kdy vznikala a jak.  Dozvíte se kde osada leží a kolik je na osadě zahrádek, kolik má členů. A také něco navíc...";
        }

        // Tlačítko „Osada 10“ – zobrazí text o osadě č. 10
        private void btnOsada10_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č. 10 Za zimním stadionem";
            obsah.Text = "Osada č.10 je největší a nejstarší zahrádkovou osadou ve městě. Vznikla v roce 1958 za rozvíjejícím se Ostrovem v místě, kterému se říká Křížek.  Je to vlastně „ kopec“ za městem, který je na začátku lesa. Pronajaté pozemky od města byly takové, proč je město vlastně propůjčuje. Zarostlé, mokré, svahovité, plné plevele, kamení, náletů křovin a stromů...atd. Zahrádkáři zde vybudovali během několik let 349 zahrádek, na výměře téměř 17 ha půdy. Společný vodovodní řad napojený na veřejnou vodovodní síť a sklad materiálu (dřevěný). Ve skladu byl uskladněný materiál pro opravu potrubí. Také se zde prodávalo hnojivo a sadba pro osadníky z celé ZO ČZS. Ale to už dávno neplatí. Prodej hnojiv a přípravků už ZO nezajišťuje pro malý zájem zahrádkářů. \r\n\r\n V současné době je osada č.10 „ Za zimním stadionem“ stále největší ve městě. Je snadno dostupná a bezprostředně navazuje na městskou část. Celkem zahrádkáři obhospodařují 164 929 m2 plochy. Počet zahrádek na osadě je 347, které jsou v pronájmu od města. Od roku 2008 do konce roku 2015 bylo 108 zahrádek v režimu výpůjčky od města. Uživatelé těchto zahrádek neplatili nájemné. Původní záměrem města nebyl uskutečněn. Šlo, mj.o vybudování kruhových objezdů a komunikací, které by propojily město. K 1.1.2016 byly vyčleněné zahrádky vráceny zpět do pronájmu ZO, která je opět může pronajímat zájemcům.\r\n S velkým úsilím celého osadního výboru byla zajišťována dodávka vody na zahrádky. Téměř 90 % rozpočtu osady padlo na opravy. Od sezony 2015 je na osadě nový rozvod vody v plastovém potrubí. Tím si výbor splnit svůj sen a důležitý úkol. Osadní výbor tvoří úsekáři, kteří mají v péči 16 úseků různého počtu zahrádek. Provádějí zde odečty vody, roznášejí platby za vodu a nájem, pečují o své nástěnky, zapojují se do prací na osadě při opravě cest, popř. odstranění poruch na vodov. řadu atp. Přenášejí poznatky a žádosti  ze svých úseků do výboru osady. K 31.12.2022 má osada 385 členů ČZS a 347 zahrádek.\r\n\r\nPředsedou osady je Václav Novák, tel. 704 426 460, e-mail: osada10.zoostrov@seznam.cz\r\n\r\nOsadní výbor dále tvoří Pavel Gajdorus, Ing. Roman Stark, Kostková Hana, Josef Walter, Jan Hnilička, František Meisbauer, Ing. Josef Kříž, Aleš Kružík, David Fleischmann, František Novák, Lukáš Kleinhampl, Jan Sochor.";
        }

        // Tlačítko „Osada 20“ – zobrazí text o osadě č. 20
        private void btnOsada20_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č. 20 U pekárny";
            obsah.Text = "Osada č. 20 U pekárny vznikala postupně v letech 1963 – 1969 na severní straně Ostrova. Pozemky jsou propůjčené od města. Rozkládají se vedle soukromých garáží a pekárny. Jsou v těsné blízkosti rybníku Velký Borek na rovném terénu. Jaká je to výhoda být v blízkosti rybníku musí posoudit každý sám. \r\n\r\nSouběžná komunikace s osadou vede k Ostrovské nemocnici.Osada je velmi dobře přístupná. Blízkost rybníka, březového porostu a možnost procházek po upravených stezkách můžou ostatní jen závidět. V roce 2001 zde bylo 88 zahrádek a 101 členů. Jak se píše v Kronice ZO ČZS Ostrov : „ Za příznivějších finančních i společenských podmínek do roku 1989 žila osada velmi aktivním životem. Pořádala odborné přednášky pro členy, vydávala informační zpravodaj „Dvojka“, organizovala dětské dny za účasti často více než 100 dětí v krásném prostředí tzv. Břízek.  Po roce 1990 ještě 3x dětský den organizovali, ale pro nedostatek finančních prostředků museli tuto záslužnou a oblíbenou akci ukončit.“ Tolik z kroniky.\r\n\r\nKe 31.12.2020 má osada 99 členů ČZS a 88 zahrádek o celkové rozloze 39 659 m2.  \r\n\r\nOsadní výbor tvoří od roku 2019 předseda Vladislav Balaž, dále Kalousek Petr, Košek Petr, Petráň Luděk, Ing.Strachota Jiří";
        }

        // Tlačítko „Osada 30“ – zobrazí text o osadě č. 30
        private void btnOsada30_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č. 30 Na kopci";
            obsah.Text = "Osada č. 30 byla založena v roce 1963 na nevyužitém, členitém a nepojmenovaném kopci, který stojí v cestě k nádraží. Odtud pojmenování osady Na kopci. Je v blízkosti budovy \"Vejškovky\", kde sídlil do srpna 2014 MěÚ Ostrov. A také bývalé IV. základní školy (dnes Centrum vzdělávání).  Přes kopec byly stezky pro pěší, kterými se chodilo na nádraží. Město propůjčilo ZO ČZS pozemky na jižní straně kopce, směrem k nádraží.\r\n\r\nDruhá strana kopce (severní) byla v době vzniku osady zkultivována vzniklým Parkem mládeže z roku 1961, na jehož výstavbě se velkou měrou podíleli i zahrádkáři ZO ČZS Ostrov. Cesty v parku i  přes kopec byly upravené, osvětlené. \r\n\r\nV roce 2001 zde bylo 78 zahrádek. Osada má svůj vodovodní řad. Do roku 1990 dávali členové osady zdarma čerstvé jahody mateřským školkám a květiny prvňáčkům. \r\n\r\nVzhledem k terénu má osada obtížnější přístup. Zejména pro osobní automobily. Ale tak, jako většina zahrádkových osad ve městě, je i tato osada pěšky dostupná během několika minut z kterékoliv části města. Trochu namáhavější cesta na zahrádku je odměněna hezkým pohledem na Ostrov a Krušné hory s jejich dominantou - Klínovcem.\r\n\r\nV současné době má osada 60 zahrádek. Část zahrádek byla vrácena městu a pozemky byly využity k výstavbě rodinných domů. \r\n\r\nVýměra osady činí 25  328 m2.\r\n\r\nKopec se začal v roce 2014 upravovat a vznikla zde odpočinková zóna. Jsou vybudovány nové chodníky, osvětlení, vysazeny nové stromy. Nechybí koutky pro děti a cvičební nářadí pro dospělé.";
        }

        // Tlačítko „Osada 40“ – zobrazí text o osadě č. 40
        private void btnOsada40_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č. 40 Za potokem vlevo";
            obsah.Text = "Tady se sluší vzpomenout na původní osadu č. 40 U Nemocnice, která byla zrušena v roce 2000. Na jejím místě jsou dnes rodinné domy. Osada se rozkládala na severním svahu Křížku v bezprostřední blízkosti ostrovské nemocnice. Osada vznikla v roce 1964, měla 45 zahrádek a společný vodovodní řad. Byla první osadou, která byla plánovitě založena podle předem připraveného plánu. Nikoliv živelně,tak jak tomu bylo u jiných osad. Podle Kroniky ČZS Ostrov : \"Byla považována jako nejuspořádanější zahrádková osada ZO ČZS Ostrov a trvale řazena mezi nejlepší osady.\"\r\n\r\nDnešní osada č.40 Za potokem vlevo se nachází na západní straně okraje města.Osadu lemuje na východní straně Jáchymovský potok. A jelikož přes potok vede přemostění na městský okruh, které je nalevo osady, odtud je její název. \r\nOsada má k 31.12.2020 celkem 23 zahrádek a 31 členů ČZS. Hospodaří na 11 826 m2. \r\nOsada je v těsné blízkosti města. Má vlastní vodovodní řad a elektřinu. Snadno je dostupná pěšky i autem. V blízkosti je poliklinika a řada obchodů, čerpací stanice atd.\r\nOsadu vede  př. Jana Ptáčková. Členem výboru je i př. Třeštík Vladimír a př. Jitka Kitzbergerová. ";
        }

        // Tlačítko „Osada 50“ – zobrazí text o osadě č. 50
        private void btnOsada50_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č. 50 U polikliniky";
            obsah.Text = "Osada č. 50 byla založena roku 1965 a skládala se ze dvou kolonií. 13 zahrádek U Polikliniky a 7 zahrádek U Plynu. (Zvláštní pojmenování bylo odvozeno od tlakové stanice rozvodu plynu,která zde stojí).\r\n\r\nZahrádky U Plynu byly vráceny městu kvůli výstavbě obchvatu. V místě je dnes přemostění ke kruhovému objezdu z města. \r\nZbylá část osady č. 50 U Polikliniky má 12 zahrádek a 12 členů ke 31.12.2020.  Má výměru 5 399 m2 .\r\n Pozemky byly ve vlastnictví státu až do listopadu 2013.  Na základě soudního rozhodnutí jsou nyní pozemky ve vlastnictví Statutárního města Karlovy Vary. Od 24.1.2016 je podepsána pachtovní smlouva mezi Městem K.Vary a ZO ČZS Ostrov, kterými je pozemek propůjčen osadě k užívání. Nájemné se osadě zvýšilo na 5 Kč/m2 a rok. Rovněž platí 2 Kč/m2/rok  za užívání cest. Osada je napojena na vodu a elektrické přípojky. Nachází se v klidné části města v blízkosti polikliniky. Přístup na osadu je snadný a dostupný pěšky i autem. Dlouholetou členkou osady a její předsedkyní je Helena Netrhová. Zároveň je místopředsedkyní výboru ZO ČZS. Členkou osadního výboru je také př. Ječmenová Šárka.";
        }

        // Tlačítko „Osada 51“ – zobrazí text o osadě č. 51
        private void btnOsada51_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č. 51 Za klášterem";
            obsah.Text = "První zahrádky na osadě č. 51 začaly vznikat v letech 1972 - 1973 kdy Státní statek Ostrov pronajal pozemky jednotlivým zahrádkářům. Osada byla rozptýlena do více kolonií sahajících od Dechtochemy až do Horního Žďáru.\r\nV roce 1981 byla osada rozdělena na osady 5/0, 51, 52, 53 a 5/4. Původní osada 51 měla 3 kolonie. A to Kfelskou, Klášterní a U Kasáren.V roce 1986 byla zrušena kolonie v Klášterní ulici (24 zahrádek).\r\n\r\nVývojem dění zůstala v ZO ČZS osada č. 51 Za klášterem, která má 14 zahrádek. \r\nOsada na vlastní náklady v roce 1990 vybudovala elektrické rozvody.\r\nZahrádkáři mají v péči 5 665 m2 plochy. \r\n \r\n\r\nZ názvu je patrné, kde se osada nachází. Z bývalých vojenských kasáren je opět klášter. Celý areál byl po obnově zprovozněn. Byl obnoven jako Posvátný okrsek. V areálu je také ekocentrum.\r\nBlízko je zámecký park a je zde cesta, která vede k Ottovu rybníku ( ke starému koupališti). \r\nV blízkosti je bývalá osada U kasáren. Tyto zahrádky jsou již v soukromých rukou a osada není v ZO ČZS. ";
        }

        // Tlačítko „Osada 52“ – zobrazí text o osadě č. 52
        private void btnOsada52_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č. 52 Za potokem vpravo";
            obsah.Text = "Osada č. 52 vznikala živelně od roku 1972, kdy Státní statek Ostrov začal pronajímat občanům pozemky nevhodné pro velkoplošné obdělávání.\r\n\r\nPůvodní osada Za Jáchymovský potokem měla 79 zahrádek na podmáčené louce v blízkosti Jáchymovského potoka. Pozemky se nacházejí v bezprostřední blízkosti města. Stačí překročil Jáchymovskou silnici a stejnojmenný potok. Dostupnost na zahrádky je velmi dobrá. Potok, bohužel, několikrát zatopil částečně nebo zcela zahrádky v jeho blízkosti. Po roce 1989 byla část pozemků vrácena restituentům.\r\nDalší pozemky osady byly vráceny a využity pro výstavbu přemostění, které vede přes Jáchymovský potok a vyúsťuje na městský obchvat směr K.Vary a Chomutov. Osada se nachází na pravé straně mostu a odtud se vžil název Za potokem vpravo. Velkou část osady zahrádkářům pronajímal soukromý vlastník, zbytek pronajímalo město.\r\nČlenové osady měli před lety v úmyslu odkoupit pozemky do soukromého vlastnictví. Ale cena za pozemky byla vysoká a tím od svého úmyslu odstoupili. V roce 2016 soukromý vlastník zvýšil nájemné za pronájem. Začalo opět vyjednávání a s tím související práce na odkoupení pozemků do rukou zahrádkářů. Iniciativu převzali sami členové osady, kteří měli zahrádky na soukromém vlastnictví. Po dlouhé době se podařil výkup pozemků a od listopadu 2019 byla osada rozdělena.Do konce roku 2019 měla osada 50 členů a ve správě 42 zahrádek.\r\n\r\nOd 1.1.2020 jsou zde dvě osady. Původní osada 52 Za potokem vpravo má 9 členů ČZS a 9 zahrádek. Předsedkyní výboru je Marie Schovancová.\r\n\r\nNově vzniklá osada 52A Za potokem vpravo 32 Ostrov má 33 zahrádek a 25 členů ČZS,  kteří mají v osobním vlastnictví pozemky.\r\n\r\nPředsedou Společenství vlastníků zahrádek ( os. 52A ) je p. Zavoral Lukáš.";
        }

        // Tlačítko „Osada 53“ – zobrazí text o osadě č. 53
        private void btnOsada53_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č. 53 Dolní a Horní Žďár";
            obsah.Text = "Osada č. 53 vznikala na pozemcích, které Státní statek Ostrov, nabídl ZO ČZS. Dělo se tak od roku 1975. V roce 1979 byly pozemky předány Městskému národnímu výboru Ostrov. Bylo vydáno územní rozhodnutí o zřízení zahrádkové osady s dočasným užíváním pozemků. Tento stav trvá do dnešní doby. \r\n\r\nOsada má dvě kolonie, a to Dolní a Horní Žďár. \r\n\r\nJe zde k 31.12.2020 19 zahrádek a 25 členů ČZS, kteří obhospodařují 8 118 m2 půdy. \" Bývalí členové osady př. Josef Vorel a Miloslav Hochmann měli velké zásluhy nejen o zdárný chod osady, ale aktivně pracovali i ve výboru ZO a odvedli nemalý podíl na rekonstrukci spolkového domu Růže.\" Takto hodnotí Kronika ČZS bývalé členy osady.\r\n\r\nOsada se rozkládá po levé straně silnice,která vede na Jáchymov. Vedle osady v Dolním Žďáru protéká Jáchymovský potok a tak osada nemá problém se zaléváním. Je to jediná osada, která je trochu dál z města. Ale pro toho, kdo rád chodí pěšky nebo jezdí na kole, to není problém.\r\n\r\nOsadu již dlouho vede předseda př. Timko Vladimír. Členové osadního výboru jsou Wilhelm Moises a Jaroslav Sláma.";
        }

        // Tlačítko „Osada 54“ – zobrazí text o osadě č. 54
        private void btnOsada54_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č. 54 A, C a B Za mechanizací";
            obsah.Text = "Osadu č. 54 najdeme v jižní části města za objekty bývalého závodu Mechanizace. Odtud také název osady, která byla založena v roce 1979 na pronajatých pozemcích města. Sousedí se společností Papos. \r\n\r\nOsada je trochu \"z ruky\" oproti ostatním. Je dostupná pěšky nebo na kole. Kdo se nebojí pohybu, je to 20 minutová procházka z Mírového náměstí. Leží v blízkosti železničního nádraží, napravo vedle cesty na Moříčov a dál na Vojkovice. V osadě je vybudovaný společný vodovodní řad, ale ne všechny zahrádky jsou na něj napojeny. Důvodem je protékají říčka Bystřice, která slouží zahrádkám v její blízkosti. \r\n\r\nSpolečným majetkem osady je také oplocení zahrádek včetně vstupní brány do osady. Jelikož ubývalo pozemků, které mohlo město pronajímat, byly parcely rozděleny tak, aby bylo uspokojeno co nejvíce žadatelů. Proto jsou zde i zahrádky s výměrou pouhých 280 m2.\r\n \r\nOsada byla v roce 2011 rozdělena na dvě samostatné. Na osadu 54 A,C a 54 B, která není napojena na společný vodovodní řad.\r\n\r\nCelková výměra pozemků na obou osadách je 11 000 m2. Osada 54 A,C  má zahrádek 25 zahrádek a 26 členů ČZS ke 31.12.2020.\r\nPředsedou je př. Luboš Krajc a členy výboru př. Smolíčková Lenka a František Forejt.\r\n\r\nV čele osady 54B, která má 9 zahrádek a 9 členů, stojí př. Plášil Vladimír.";
        }

        // Tlačítko „Osada 60“ – zobrazí text o osadě č. 60
        private void btnOsada60_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č.60 u Ferony";
            obsah.Text = "Osada č.60 patří mezi nejstarší v Ostrově. Byla založena na podzim roku 1963.Pronajatý prostor od města bylo nejdříve nutno upravit. Především vykácet křoví a nálety v prostoru mezi závodem Ferona, pozemkem vodárny a rybníkem. \r\nTím bylo získán pozemek pro 10 zahrádek. S přibývajícími roky se osada rozrůstala a v roce 1997 měla 20 zahrádek a 20 členů ČZS. \r\n\r\nOsada je v krásném prostředí lokality Borské rybníky. Rozkládá se v těsné blízkosti rybníka Ostrovský velký.  Doslova pár kroků od posledních obytných domů a centra města. Kdo bydlí v blízkosti osady, může si odskočit před obědem pro petrželku do polévky... \r\n\r\nSpolečným majetkem osady je vodovodní řad. Ze zasloužilých členů osady jmenuje Kronika ČZS př. Studičku, Kopečného, Poledníčka, Pente.  A dlouholetého předsedu osady př. Vladimíra Klimeše, který se prakticky staral o celý chod osady. Byl také členem výboru ZO ČZS.\r\n\r\nTaké tuto osadu postihla výstavba v Ostrově. Pro vybudování nové komunikace bylo vráceno městu 9 zahrádek. \r\n\r\nPo dohodě s městem byl ZO od 1.1.2020 pronajat pozemek navazující na osadu č. 60. Jde o tři parcely, které byly pronajaty vylosovaným zájemcům. K 31.12.2020 tak tvoří osadu 14 zahrádek se 14 členy ČZS. Výměra osady je 5215 m2. \r\nOsadu vede př. Jan Dvořák. ";
        }

        // Tlačítko „Osada 61“ – zobrazí text o osadě č. 61
        private void btnOsada61_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osada č. 61 u Boreckých rybníků";
            obsah.Text = "Osada č. 61 má svůj prim. Jde o první osadu v Ostrově, která byl zřízena územním rozhodnutím MěstNV jako osada s trvalým užíváním pozemků.\r\n\r\nDatem vzniku je 24.duben 1984. Osada se rozkládá na kraji města v jeho severní části, kde jsou ostrovské rybníky. V době budování zahrádek zde byly jenom mokřiny a neudržované pozemky.Pozemky bylo nutné odvodnit drenážemi a zkultivovat.\r\n\r\nOd roku 2005 jsou zahrádky v soukromém vlastnictví uživatelů. Celé území je rozděleno na 163 zahrádek o celkové výměře téměř 50 453 m2  .  Společným majetkem osady je vodovodní řad, oplocení a vlastní prací zřízené cesty v osadě. Osada je snadno dostupná a v blízkosti města. V dosahu jsou Borecké rybníky.\r\n\r\nOsada má vlastní účet a hospodaří si sama. Dlouholetými a zasloužilými předsedy osady byli př. Pernička, Kříž, Maleček, JUDr. Krejčí.\r\n\r\nV dnešní době je zde 159 uživatelů. Ke 31.12.2020 je členem ČZS 71 členů osady.\r\n\r\nOsadní výbor vede př.Ing. Jerglová Jindra.";
        }

        // Tlačítko „Osada 70“ – zobrazí text o osadě č. 70
        private void btnOsada70_Click(object sender, RoutedEventArgs e)
        {
            nadpis.Text = "Osad č.70 U hřbitova";
            obsah.Text = "Osadu č.70 U hřbitova najdeme, kde jinde, než u městského hřbitova. Lépe řečeno, za hřbitovem, který leží v blízkosti ostrovského parku. \r\nVedle hřbitova vede cesta na Karlovy Vary. Historie osady je velmi zajímavá. Podle údajů z Kroniky ČZS první zahrádky u hřbitova byly založeny již v roce 1950! Žádosti o pronajmutí pozemků k hospodaření si podali individuálně první občané, kteří začali pozemky obdělávat. \r\n\r\nÚzemní rozhodnutí MěstNV o zřízení zahrádkové osady bylo vydáno až v roce 1960. Shrnuto, na osadě 70 jsou první založené zahrádky v Ostrově, ale první organizovanou zahrádkovou osadou je osada č.10 z roku 1958.\r\n\r\nOsada 70 je druhou nejstarší osadou v Ostrově. Svého času zde bylo 34 zahrádek. \r\nOsada měla vlastní vodovodní řad a rozkládala se i nalevo vedle silnice do K.Varů (dnešní areál stavebnin).\r\n\r\nČást zahrádek osady byla i mezi tratí a garážemi.(Dnes jsou v soukromém vlastnictví ). \r\nVe funkci předsedy se vystřídali př. Kozak Josef, Mucha Josef, Červenka Oldřich,který byl 17 let ve funkci. \r\n\r\nOsadě ubyly zahrádky z pozemků, které byly vráceny v restituci nebo státu (viz poznámky výše). Celková výměra nyní činí 7 274 m2.\r\n\r\nKe 31.12.2020  je zde 14 zahrádek a 22 členů ČZS. Zahrádky jsou jen za hřbitovem, kde teče potok z Ottova rybníka        (staré koupaliště). Proto nejsou zahrádky napojeny na vodovodní řad.\r\n\r\nOsadu vedl dlouhodobě př. Krčil Emil. Od roku 2021 osadu vede př. Nohejl Michal.";
        }
    }
}