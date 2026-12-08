using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12_08
{
    internal class Madar : IRepul
    {
        public string nev {get; set; }
        public int tollakSzama { get; 
            set {
                if(tollakSzama < 0)
                {
                    Console.WriteLine("Nem lehet negatív");
                }
                else
                {
                    value = tollakSzama;
                }
            } 
        }
        public void Repul()
        {
            Console.WriteLine($"{nev} repül");
        }
        public void RepulIranyba(string irany)
        {
            Console.WriteLine($"{nev} repül, {irany} irányba");
        }
    }
}
