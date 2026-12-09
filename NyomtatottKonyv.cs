using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projektfeladat
{
    internal class NyomtatottKonyv : Konyv
    {
        public int oldalszam;

        public NyomtatottKonyv(int id, string cim, string szerzo, int oldalszam)
            : base(id, cim, szerzo)
        {
            this.oldalszam = oldalszam;
        }
    }
}
