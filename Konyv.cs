using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace projektfeladat
{
    internal class Konyv
    {
        public int id;
        public string cim;
        public string szerzo;
        public bool kolcsonozve;

        public Konyv(int id, string cim, string szerzo)
        {
            this.id = id;
            this.cim = cim;
            this.szerzo = szerzo;
            kolcsonozve = false;
        }
        public void Kiir()
        {
            Console.WriteLine(id + " - " + cim + " - " + szerzo);

            if (kolcsonozve == true)
            {
                Console.WriteLine("Kolcsonozve");
            }
            else
            {
                Console.WriteLine("Elerheto");
            }
        }
        
    }
}