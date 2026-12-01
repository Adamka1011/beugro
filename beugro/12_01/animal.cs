using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12_01
{
    internal class animal
    {
        public animal() { }
        public animal(string nev, int kor)
        {
            this.nev = nev;
            this.kor = kor;
        }
        public animal(string nev, int kor, bool haziallat)
        {
            this.nev = nev;
            this.kor = kor;
            this.haziallat = haziallat;
        }

        public string nev {  get; set; }
        public int kor {  get; set; }
        public bool haziallat { get; set; }
    }
}
