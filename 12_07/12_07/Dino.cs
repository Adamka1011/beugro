using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12_07
{
    internal class Dino
    {
        public Dino()
        {
        }

        public Dino(string nev)
        {
            this.nev = nev;
        }

        public Dino(string nev, int eletkor, bool ragadozo)
        {
            this.nev = nev;
            this.eletkor = eletkor;
            this.ragadozo = ragadozo;
        }

        public string nev { get; set; }
        public int eletkor { get; set; }
        public bool ragadozo { get; set; }


    }
}
