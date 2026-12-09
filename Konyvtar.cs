using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace projektfeladat
{
    internal class Konyvtar
    {
        public List<Konyv> konyvek = new List<Konyv>();

        public void Hozzaad(string cim, string szerzo, int oldalszam)
        {
            int id = konyvek.Count > 0
                ? konyvek.Max(k => k.id) + 1
                : 1;

            NyomtatottKonyv ujKonyv =
                new NyomtatottKonyv(id, cim, szerzo, oldalszam);

            konyvek.Add(ujKonyv);

            FajlKezeles.Mentes(konyvek);

            Console.WriteLine("Konyv hozzaadva!");
        }

        public void Torol(int id)
        {
            Konyv torlendo =
                konyvek.FirstOrDefault(k => k.id == id);

            if (torlendo != null)
            {
                konyvek.Remove(torlendo);
                FajlKezeles.Mentes(konyvek);

                Console.WriteLine("Konyv sikeresen torolve!");
            }
            else
            {
                Console.WriteLine("Nincs ilyen konyv!");
            }
        }

        public void Modosit(int id, string cim,
            string szerzo, int oldalszam)
        {
            Konyv konyv =
                konyvek.FirstOrDefault(k => k.id == id);

            if (konyv != null)
            {
                konyv.cim = cim;
                konyv.szerzo = szerzo;

                if (konyv is NyomtatottKonyv)
                {
                    NyomtatottKonyv nyomtatott =
                        (NyomtatottKonyv)konyv;

                    nyomtatott.oldalszam = oldalszam;
                }

                FajlKezeles.Mentes(konyvek);

                Console.WriteLine(
                    "Konyv adatai sikeresen modositva!");
            }
            else
            {
                Console.WriteLine("Nincs ilyen konyv!");
            }
        }

        public void KonyvekSzama()
        {
            Console.WriteLine(
                "Konyvek szama: " + konyvek.Count);
        }

        public void Listaz()
        {
            foreach (Konyv konyv in konyvek)
            {
                konyv.Kiir();
            }
        }
    }
}