namespace DolgozoKezelo
{
    public class Dolgozo
    {
        private static int azonositoAdo = 1;

        public int Azonosito { get; }

        public string Nev { get; set; }

        public string Pozicio { get; set; }

        public int Fizetes { get; set; }

        public Dolgozo()
        {
            Azonosito = azonositoAdo;

            azonositoAdo += 1;
        }

        public override string ToString()
        {
            return Azonosito + " - Név: " + Nev + ",Pozíció: " + Pozicio + ",Fizetés: " + Fizetes + "Ft.";
        }
    }
}
