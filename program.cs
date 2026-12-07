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

            konyvtar.Betoltes();

            int valasztas = 0;

            while (valasztas != 6)
            {
                Console.WriteLine("\n===== KONYVTAR =====");
                Console.WriteLine("1 - Konyv hozzaadasa");
                Console.WriteLine("2 - Konyvek listazasa");
                Console.WriteLine("3 - Konyv keresese");
                Console.WriteLine("4 - Konyv kolcsonzese");
                Console.WriteLine("5 - Konyv visszavetele");
                Console.WriteLine("6 - Kilepes");

                Console.Write("Valasztas: ");
                valasztas = Convert.ToInt32(Console.ReadLine());

                if (valasztas == 1)
                {
                    
                    Console.Write("Konyv cime: ");
                    string cim = Console.ReadLine();

                    Console.Write("Szerzo: ");
                    string szerzo = Console.ReadLine();
                    Console.ReadKey();
                    
                }

                else if (valasztas == 2)
                {
                    Console.ReadKey(); 
                }

                else if (valasztas == 3)
                {
                    
                    Console.Write("Keresett konyv cime: ");
                    string cim = Console.ReadLine();
                    Console.ReadKey();
                    
                }

                else if (valasztas == 4)
                {
                    
                    Console.Write("Konyv ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.ReadKey();
                    
                }

                else if (valasztas == 5)
                {
                    Console.Write("Konyv ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.ReadKey();
                   
                }

                else if (valasztas == 6)
                {
                    Console.Write("Torolni kivant konyv ID-je: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    
                    Console.ReadKey();
                    
                }
                else if (valasztas == 7)
                {
                    Console.WriteLine("Kilepes...");
                    Console.ReadKey();
                }

                else
                {
                    Console.WriteLine("hibas a valasz pupak!");
                }
            }
        }
    }
}
