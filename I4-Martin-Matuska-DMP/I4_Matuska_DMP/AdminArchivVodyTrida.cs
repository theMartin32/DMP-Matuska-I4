using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace I4_Matuska_DMP
{
    internal class AdminArchivVodyTrida
    {
        public long Id { get; set; }
        public long IdZahrady { get; set; }
        public int Rok { get; set; }
        public float VodaPocatek { get; set; }
        public float VodaKonec { get; set; }
    }
}
