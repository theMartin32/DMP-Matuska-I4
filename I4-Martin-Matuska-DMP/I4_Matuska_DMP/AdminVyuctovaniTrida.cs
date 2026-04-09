using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace I4_Matuska_DMP
{
    class AdminVyuctovaniTrida
    {
        public int Id { get; set; }
        public float NajemKcM2 { get; set; }
        public float CenaVodyM3 { get; set; }
        public float UnikVodyKc {  get; set; }
        public float PSVKc { get; set; }
        public int ClenskyPrispevek { get; set; }
        public int OrganizacniPrispevek { get; set; }
        public int OsadniPrispevek { get; set; }
        public int FK_IdOsada { get; set; }
    }
}
