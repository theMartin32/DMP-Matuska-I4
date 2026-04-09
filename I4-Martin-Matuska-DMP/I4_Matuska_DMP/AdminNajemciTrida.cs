using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace I4_Matuska_DMP
{
    class AdminNajemciTrida
    {
        public int Id { get; set; }
        public string Jmeno { get; set; }
        public string Prijmeni { get; set; }
        public string Bydliste { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
    }
}
