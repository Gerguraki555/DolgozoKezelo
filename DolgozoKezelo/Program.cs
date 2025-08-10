using ConsoleTools;

namespace DolgozoKezelo
{
    internal class Program
    {
        private static List<Dolgozo> Dolgozok = new List<Dolgozo>();

        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;

            ConsoleMenu menu = new ConsoleMenu();

            menu.Add("Dolgozó hozzáadása", Hozzaadas);
            menu.Add("Dolgozók kiírása", Kiiras);
            menu.Add("Dolgozó adatainak módosítása", Modositas);
            menu.Add("Dolgozó törlése", Torles);
            menu.Add("Kilépés", menu.CloseMenu);

            menu.Show();

        }

        private static void Modositas()
        {
            for (int i = 0; i < Dolgozok.Count; i++)
            {
                Console.WriteLine(Dolgozok[i].Azonosito + " - " + Dolgozok[i].Nev);
            }

            Console.WriteLine("Add meg az azonosítót!");

            string bekertAzonosito = Console.ReadLine();

            bool talalat = false;

            for (int i = 0; i < Dolgozok.Count; i++) //Megnézzük, hogy létezik-e dolgozó az adott azonosítón
            {
                string konvertaltAzonosito = Dolgozok[i].Azonosito.ToString();

                if (konvertaltAzonosito == bekertAzonosito)
                {
                    talalat = true;
                }
            }

            if (talalat == true) //Van dolgozó és módosítunk is
            {
                Console.Write("Név: ");

                string bekertNev = Console.ReadLine();

                Console.Write("Pozíció: ");

                string bekertPozicio = Console.ReadLine();

                try
                {
                    Console.Write("Fizetés: ");
                    int bekertFizetes = int.Parse(Console.ReadLine());

                    //Módosítjuk a dolgozót

                    for (int i = 0; i < Dolgozok.Count; ++i)
                    {
                        string konvertaltAzonosito = Dolgozok[i].Azonosito.ToString();

                        if (konvertaltAzonosito == bekertAzonosito) //Megtaláltuk a dolgozót és módosítunk is
                        {
                            Dolgozok[i].Nev = bekertNev;
                            Dolgozok[i].Pozicio = bekertPozicio;
                            Dolgozok[i].Fizetes = bekertFizetes;
                        }
                    }

                    Console.WriteLine("Dolgozó sikeresen módosítva.");
                }
                catch
                {
                    Console.WriteLine("HIBA: Nem számot adtál meg.");
                }
            }
            else //Hibaüzenettel térünk vissza
            {
                Console.WriteLine("Nincs dolgozó ezen az azonosítón: " + bekertAzonosito);
            }

            Console.ReadKey();
        }

        private static void Torles()
        {
            for (int i = 0; i < Dolgozok.Count; i++)
            {
                Console.WriteLine(Dolgozok[i].Azonosito + " - " + Dolgozok[i].Nev);
            }

            Console.WriteLine("Add meg a törlendő dolgozó azonosítóját!");

            string bekertAzonosito = Console.ReadLine();

            bool sikeresTorles = false;

            for (int i = 0; i < Dolgozok.Count; i++)
            {
                string konvertaltAzonoto = Dolgozok[i].Azonosito.ToString(); //stringgé konvertáljuk a dolgozó int típusú azonosítóját

                if (bekertAzonosito == konvertaltAzonoto) //Megtalálja a dolgozót
                {
                    sikeresTorles = true;

                    Dolgozok.Remove(Dolgozok[i]); //Kitöröljük a dolgozót, ha van találat
                }
            }

            if (sikeresTorles == true)
            {
                Console.WriteLine("Dolgozó sikeresen törölve");
            }
            else
            {
                Console.WriteLine("Nem volt dolgozó ilyen azonosítón: " + bekertAzonosito);
            }

            Console.ReadKey();
        }

        private static void Kiiras()
        {
            for (int i = 0; i < Dolgozok.Count; i++)
            {
                Console.WriteLine(Dolgozok[i]);
            }

            Console.ReadKey();
        }

        private static void Hozzaadas()
        {
            Console.Write("Név: ");

            string bekertNev = Console.ReadLine();

            Console.Write("Pozíczió: ");

            string bekertPozicio = Console.ReadLine();

            Console.Write("Fizetés: ");

            try
            {
                int bekertFizetes = int.Parse(Console.ReadLine());

                Dolgozo ujDolgozo = new Dolgozo()
                {
                    Nev = bekertNev,
                    Pozicio = bekertPozicio,
                    Fizetes = bekertFizetes
                };

                Dolgozok.Add(ujDolgozo);

                Console.WriteLine("Új dolgozó hozzáadva a listához.");

            }
            catch
            {
                Console.WriteLine("HIBA: Nem számot adtál meg.");
            }

            Console.ReadKey();
        }
    }
}