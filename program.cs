using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projektfeladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Konyvtar konyvtar = new Konyvtar();
            Kereses kereses = new Kereses();
            FajlKezeles fajl = new FajlKezeles();
            //Konyvtar adatainak betoltese
            FajlKezeles.Betoltes(konyvtar);

            int valasztas = 0;

            while (valasztas != 14)
            {
                Console.WriteLine("\n===== KONYVTAR =====");
                Console.WriteLine("1 - Konyv hozzaadasa");
                Console.WriteLine("2 - Konyvek listazasa");
                Console.WriteLine("3 - Konyv keresese cim alapjan");
                Console.WriteLine("4 - Konyv kolcsonzese");
                Console.WriteLine("5 - Konyv visszavetele");
                Console.WriteLine("6 - Konyv torlese");
                Console.WriteLine("7 - Konyv adatainak modositasa");
                Console.WriteLine("8 - Kereses szerzo alapjan");
                Console.WriteLine("9 - Kereses ID alapjan");
                Console.WriteLine("10 - Kolcsonzott konyvek listazasa");
                Console.WriteLine("11 - Szabad konyvek listazasa");
                Console.WriteLine("12 - Konyvek szamanak megjelenitese");
                Console.WriteLine("13 - Konyvek rendezese cim szerint");
                Console.WriteLine("14 - Kilepes");

                Console.Write("\nValasztas: ");

                if (!int.TryParse(Console.ReadLine(), out valasztas))
                {
                    Console.WriteLine("Hibas valasztas!");
                    continue;
                }

                //Konyv hozzaadasa
                if (valasztas == 1)
                {
                    Console.Clear();

                    Console.Write("Konyv cime: ");
                    string cim = Console.ReadLine();

                    Console.Write("Szerzo: ");
                    string szerzo = Console.ReadLine();

                    Console.Write("Oldalszam: ");
                    int oldalszam = Convert.ToInt32(Console.ReadLine());

                    konyvtar.Hozzaad(cim, szerzo, oldalszam);
                }

                // Konyvek listazasa
                else if (valasztas == 2)
                {
                    Console.Clear();
                    konyvtar.Listaz();
                }

                // Kereses cim alapjan
                else if (valasztas == 3)
                {
                    Console.Clear();

                    Console.Write("Keresett konyv cime: ");
                    string cim = Console.ReadLine();

                    kereses.Keres(cim, konyvtar);
                }

                // Konyv kolcsonzese
                else if (valasztas == 4)
                {
                    Console.Clear();

                    Console.Write("Konyv ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    fajl.Kolcsonoz(id, konyvtar);
                }

                // Konyv visszavetele
                else if (valasztas == 5)
                {
                    Console.Clear();

                    Console.Write("Konyv ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    fajl.Visszavesz(id, konyvtar);
                }

                // Konyv torlese
                else if (valasztas == 6)
                {
                    Console.Clear();

                    Console.Write("Torolni kivant konyv ID-je: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    konyvtar.Torol(id);
                }

                // Konyv adatainak modositasa
                else if (valasztas == 7)
                {
                    Console.Clear();

                    Console.Write("Modositani kivant konyv ID-je: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Uj konyvcim: ");
                    string cim = Console.ReadLine();

                    Console.Write("Uj szerzo: ");
                    string szerzo = Console.ReadLine();

                    Console.Write("Uj oldalszam: ");
                    int oldalszam = Convert.ToInt32(Console.ReadLine());

                    konyvtar.Modosit(id, cim, szerzo, oldalszam);
                }

                // Kereses szerzo alapjan
                else if (valasztas == 8)
                {
                    Console.Clear();

                    Console.Write("Keresett szerzo: ");
                    string szerzo = Console.ReadLine();

                    kereses.KeresSzerzo(szerzo, konyvtar);
                }

                // Kereses ID alapjan
                else if (valasztas == 9)
                {
                    Console.Clear();

                    Console.Write("Keresett konyv ID-je: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    kereses.KeresId(id, konyvtar);
                }

                // Kolcsonzott konyvek listazasa
                else if (valasztas == 10)
                {
                    Console.Clear();
                    kereses.KolcsonzottListaz(konyvtar);
                }

                // Szabad konyvek listazasa
                else if (valasztas == 11)
                {
                    Console.Clear();
                    kereses.SzabadListaz(konyvtar);
                }

                // Konyvek szamanak megjelenitese
                else if (valasztas == 12)
                {
                    Console.Clear();
                    konyvtar.KonyvekSzama();
                }

                // Konyvek rendezese cim szerint
                else if (valasztas == 13)
                {
                    Console.Clear();
                    kereses.RendezCimSzerint(konyvtar);
                }

                // Kilepes
                else if (valasztas == 14)
                {
                    FajlKezeles.Mentes(konyvtar.konyvek);

                    Console.Clear();
                    Console.WriteLine("Kilepes...");
                }

                else
                {
                    Console.WriteLine("Hibas valasztas!");
                }

                if (valasztas != 14)
                {
                    Console.WriteLine("\nNyomj meg egy gombot a folytatashoz...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
    }
}
