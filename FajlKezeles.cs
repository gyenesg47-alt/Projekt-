using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projektfeladat
{
    internal class FajlKezeles
    {
        public void Kolcsonoz(int id, Konyvtar tar)
        {
            Konyv konyv = tar.konyvek.FirstOrDefault(k => k.id == id);

            if (konyv != null)
            {
                if (konyv.kolcsonozve == false)
                {
                    konyv.kolcsonozve = true;
                    Mentes(tar.konyvek);

                    Console.WriteLine("Sikeres kolcsonzes!");
                }
                else
                {
                    Console.WriteLine("A konyv mar kolcsonozve van!");
                }
            }
            else
            {
                Console.WriteLine("Nincs ilyen konyv!");
            }
        }



        public void Visszavesz(int id, Konyvtar tar)
        {
            Konyv konyv = tar.konyvek.FirstOrDefault(k => k.id == id);

            if (konyv != null)
            {
                if (konyv.kolcsonozve == true)
                {
                    konyv.kolcsonozve = false;
                    Mentes(tar.konyvek);

                    Console.WriteLine("Konyv visszaveve!");
                }
                else
                {
                    Console.WriteLine("Ez a konyv nincs kolcsonozve!");
                }
            }
            else
            {
                Console.WriteLine("Nincs ilyen konyv!");
            }
        }


        public void SzabadListaz(Konyvtar tar)
        {
            // LINQ - csak az elerheto konyveket valasztjuk ki
            var szabad = tar.konyvek
                .Where(k => k.kolcsonozve == false);

            foreach (Konyv konyv in szabad)
            {
                konyv.Kiir();
            }
        }



        public static void Mentes(List<Konyv> konyvek)
        {
            using (StreamWriter iro = new StreamWriter("konyvtar.txt"))
            {
                foreach (Konyv konyv in konyvek)
                {
                    int oldalszam = 0;

                    if (konyv is NyomtatottKonyv)
                    {
                        NyomtatottKonyv nyomtatott = (NyomtatottKonyv)konyv;
                        oldalszam = nyomtatott.oldalszam;
                    }

                    iro.WriteLine(konyv.id + ";" +
                                  konyv.cim + ";" +
                                  konyv.szerzo + ";" +
                                  konyv.kolcsonozve + ";" +
                                  oldalszam);
                }
            }

            Console.WriteLine("Konyvtar elmentve!");
        }


        public static void Betoltes(Konyvtar konyvtar)
        {
            string fajl = "konyvtar.txt";

            konyvtar.konyvek.Clear();

            if (File.Exists(fajl))
            {
                string[] sorok = File.ReadAllLines(fajl);

                foreach (string sor in sorok)
                {
                    string[] adatok = sor.Split(';');

                    int id = int.Parse(adatok[0]);
                    string cim = adatok[1];
                    string szerzo = adatok[2];
                    bool kolcsonozve = bool.Parse(adatok[3]);

                    int oldalszam = 0;

                    // Oldalszam betoltese, ha szerepel a fajlban
                    if (adatok.Length > 4)
                    {
                        oldalszam = int.Parse(adatok[4]);
                    }

                    NyomtatottKonyv ujKonyv =
                        new NyomtatottKonyv(id, cim, szerzo, oldalszam);

                    ujKonyv.kolcsonozve = kolcsonozve;

                    konyvtar.konyvek.Add(ujKonyv);
                }

                Console.WriteLine("Konyvek sikeresen betoltve!");
            }
            else
            {
                Console.WriteLine("Meg nem letezik a konyvtar.txt fajl!");
            }
        }
    }
}
