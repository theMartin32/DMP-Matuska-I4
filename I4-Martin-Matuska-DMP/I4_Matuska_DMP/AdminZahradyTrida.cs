using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace I4_Matuska_DMP
{
    class AdminZahradyTrida
    {
        public long Id { get; set; }
        public int PocetClenu { get; set; }
        public float Rozloha { get; set; }
        public float NajemKcM2 { get; set; }
        public float NajemCelkem { get; set; }
        public float CenaVodyM3 { get; set; }
        public float VodaPocatek { get; set; }
        public float VodaKonec { get; set; }
        public float SpotrebaVody { get; set; }
        public float SpotrebaKc { get; set; }
        public float UnikVody { get; set; }
        public float PSVKc { get; set; }
        public float VodaKcCelkem { get; set; }
        public int ClenskyPrispevek { get; set; }
        public int ClenskyPrispevekCelkem { get; set; }
        public int OrganizacniPrispevek { get; set; }
        public int OsadniPrispevek { get; set; }
        public int Osada { get; set; }
        public float Preplatky { get; set; }
        public float Nedoplatky { get; set; }
        public float CelkemKc { get; set; }
        public int IdNajemce { get; set; }
        public string NajemceJmeno { get; set; }
        public string PodnajemceJmeno { get; set; }
        public string UsekarJmeno { get; set; }
        public string OsadaNazev { get; set; }
        public int? IdPodnajemce { get; set; }
        public int Usekar { get; set; }

    }
}
