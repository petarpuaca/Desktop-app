using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zajednicki.Domen
{
    public class ZRO
    {
        public Zaposleni Zaposleni { get; set; }
        public RadniOdnos RadniOdnos { get; set; }

        public DateTime datumPocetka { get; set; }

        public DateTime datumZavrsetka { get; set; }
    }
}
