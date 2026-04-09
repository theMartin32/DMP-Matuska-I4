using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace I4_Matuska_DMP
{
    public class Prihlaseni
    {
        public int Id { get; set; }
        public string  Login { get; set; }
        public string Heslo { get; set; }
        public int RoleId { get; set; }
        public string RoleNazev { get; set; }
    }
}
