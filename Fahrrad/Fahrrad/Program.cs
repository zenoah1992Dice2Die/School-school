namespace Fahrrad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Fahrrad rad1 = new Fahrrad("rote", 28, 0);
            Fahrrad rad2 = new Fahrrad("blaue", 26, 0);
            rad1.TrittSchneller();
            rad2.TrittSchneller();
            rad1.TrittSchneller();
            rad1.Bremsen();
            rad2.TrittSchneller();
            rad1.Anhalten();
            rad2.Anhalten();
            rad1.info();
            rad2.info();
        }
    }

    class Fahrrad
    {
        private string _farbe;
        private int _groesse;
        private double _schnell;


        public Fahrrad(string farbe, int groesse, double schnell)
        {
            _farbe = farbe;
            _groesse = groesse;
            _schnell = schnell;
        }

        public void TrittSchneller()
        {
            _schnell += 5;
            Console.WriteLine($"Das {_farbe} Fahrrad nimmt Fahrt auf: {_schnell} km/h.");
        }

        public void Bremsen()
        {
            _schnell -= 5;
            Console.WriteLine($"Das {_farbe} Fahrrad verlangsamt sich: {_schnell} km/h.");
        }

        public void Anhalten()
        {
            _schnell = 0;
            Console.WriteLine($"Das {_farbe} Fahrrad bleibt stehen.");
        }

        public void info()
        {
            Console.WriteLine($"Das {_farbe} Fahrrad fährt {_schnell} km/h schnell und hat eine Größe von {_groesse} zoll.");
        }

    }
}
