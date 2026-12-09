    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

namespace projektfeladat
{
    internal class Kereses
    {
        
        public void Keres(string cim, Konyvtar tar)
        {
            Konyv talalat = tar.konyvek.FirstOrDefault(
                k => k.cim.ToLower() == cim.ToLower());

            if (talalat != null)
            {
                talalat.Kiir();
            }
            else
            {
                Console.WriteLine("Nincs ilyen konyv!");
            }
        }

        
        public void KeresSzerzo(string szerzo, Konyvtar tar)
        {
            var talalatok = tar.konyvek
                .Where(k => k.szerzo.ToLower() == szerzo.ToLower())
                .ToList();

            if (talalatok.Count > 0)
            {
                foreach (Konyv konyv in talalatok)
                {
                    konyv.Kiir();
                }
            }
            else
            {
                Console.WriteLine("Nincs ilyen szerzo!");
            }
        }

      
        public void KeresId(int id, Konyvtar tar)
        {
            Konyv talalat =
                tar.konyvek.FirstOrDefault(k => k.id == id);

            if (talalat != null)
            {
                talalat.Kiir();
            }
            else
            {
                Console.WriteLine("Nincs ilyen konyv!");
            }
        }

        
        public void RendezCimSzerint(Konyvtar tar)
        {
            tar.konyvek = tar.konyvek
                .OrderBy(k => k.cim)
                .ToList();

            Console.WriteLine("Konyvek cim szerint rendezve!");

            foreach (Konyv konyv in tar.konyvek)
            {
                konyv.Kiir();
            }
        }

        
        public void KolcsonzottListaz(Konyvtar tar)
        {
            var kolcsonzott = tar.konyvek
                .Where(k => k.kolcsonozve == true);

            foreach (Konyv konyv in kolcsonzott)
            {
                konyv.Kiir();
            }
        }

        
        public void SzabadListaz(Konyvtar tar)
        {
            var szabad = tar.konyvek
                .Where(k => k.kolcsonozve == false);

            foreach (Konyv konyv in szabad)
            {
                konyv.Kiir();
            }
        }
    }
}
