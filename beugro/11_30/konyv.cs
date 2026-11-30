using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_30
{
    internal class konyv
    {
        public string szerzo;
        public string cim;
        public int oldalszam;

        public konyv() { }
        public konyv(string cim)
        {
            this.cim = cim;
        }

        public konyv(string szerzo, string cim, int oldalszam)
        {
            this.szerzo = szerzo;
            this.cim = cim;
            this.oldalszam = oldalszam;
        }
    }
}
