namespace Fahrrad
{
    enum Gang
    {
        Erster = 1,
        Zweiter = 2,
        Dritter = 3,
        Vierter = 4,
        Fuenfter = 5,
        Sechster = 6,
        Siebter = 7
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Fahrrad rad1 = new Fahrrad("rote", 28, 15, 60, Gang.Erster);
            Fahrrad rad2 = new Fahrrad("blaue", 26, 10, 15, Gang.Erster);

            rad1.TrittSchneller();
            rad1.HochSchalten();
            rad1.TrittSchneller();
            rad1.HochSchalten();
            rad1.TrittSchneller();
            rad1.GetInfo();

            rad2.TrittSchneller();
            rad2.TrittSchneller();
            rad2.Bremse();
            rad2.RunterSchalten();
            rad2.Anhalten();
            rad2.GetInfo();
            rad1.Repariere();

            int tritte = 0;

            while (rad1.ReifenIstHeile())
            {
                rad1.TrittSchneller();
                tritte++;
            }

            Console.WriteLine($"Nach {tritte} Tritten hatte das Fahrrad einen Platten.");

            rad1.Repariere();
            rad1.TrittSchneller();
            rad1.GetInfo();

            for (int i = 0; i < 10; i++)
            {
                rad1.HochSchalten();
            }

            rad1.GetInfo();

            for (int i = 0; i < 10; i++)
            {
                rad1.RunterSchalten();
            }

            rad1.GetInfo();
        }
    }

    class Fahrrad
    {
        private string _farbe;
        private int _groesse;
        private double _schnell;
        private double _maxSchnell;
        private Gang _gang;
        private bool _reifenHeile = true;
        private Random _zufall = new Random();

        // Konstruktor
        public Fahrrad(string farbe, int groesse, double schnell,
                       double maxschnell, Gang gang)
        {
            _farbe = farbe;
            _groesse = groesse;

            if (maxschnell >= 0)
            {
                _maxSchnell = maxschnell;
            }
            else
            {
                _maxSchnell = 0;
            }

            if (schnell < 0)
            {
                _schnell = 0;
            }
            else if (schnell > _maxSchnell)
            {
                _schnell = _maxSchnell;
            }
            else
            {
                _schnell = schnell;
            }

            if (gang >= Gang.Erster && gang <= Gang.Siebter)
            {
                _gang = gang;
            }
            else
            {
                _gang = Gang.Erster;
            }
        }

        public void TrittSchneller()
        {
            if (_reifenHeile == false)
            {
                _schnell = 0;
                Console.WriteLine("Mit einem Platten kann man nicht fahren!");
            }
            else if (_zufall.Next(10) == 0)
            {
                _reifenHeile = false;
                _schnell = 0;
                Console.WriteLine("Pffff... Platten!");
            }
            else
            {
                int beschleunigung = (int)_gang * 5;

                if (_schnell + beschleunigung <= _maxSchnell)
                {
                    _schnell += beschleunigung;
                    Console.WriteLine($"Das {_farbe} Fahrrad nimmt Fahrt auf: {_schnell} km/h.");
                }
                else
                {
                    _schnell = _maxSchnell;
                    Console.WriteLine($"Höchstgeschwindigkeit von {_maxSchnell} km/h erreicht.");
                }
            }
        }
        
        public void Bremse()
        {
            if (_schnell >= 5)
            {
                _schnell -= 5;
                Console.WriteLine($"Das {_farbe} Fahrrad verlangsamt sich: {_schnell} km/h.");
            }
            else
            {
                Anhalten();
            }
        }

        public void Anhalten()
        {
            _schnell = 0;
            Console.WriteLine($"Das {_farbe} Fahrrad bleibt stehen.");
        }

        public void HochSchalten()
        {
            if (_gang < Gang.Siebter)
            {
                _gang++;
                Console.WriteLine($"Der {(int)_gang} Gang wurde eingelegt.");

            }
            else
            {
                Console.WriteLine("Der höchste Gang wurde erreicht (7).");
            }
        }

        public void RunterSchalten()
        {
            if (_gang > Gang.Erster)
            {
                _gang--;
            }
            else
            {
                Console.WriteLine("Der niedrigste Gang wurde erreicht (1).");
            }
        }
        public void Repariere()
        {
            _reifenHeile = true;
            Console.WriteLine($"Der Reifen des {_farbe}n Fahrrads wurde repariert.");
        }
        public void GetInfo()
        {
            if (_schnell == 0)
            {
                Console.WriteLine($"Das {_farbe} Fahrrad ({_groesse} Zoll) steht.");
            }
            else
            {
                Console.WriteLine($"Das {_farbe} Fahrrad ({_groesse} Zoll) fährt mit {_schnell:F1} km/h.");
            }

            Console.WriteLine($"Aktueller Gang: {(int)_gang}");

            if (_reifenHeile == true)
            {
                Console.WriteLine("Der Reifen ist in Ordnung.");
            }
            else
            {
                Console.WriteLine("Das Fahrrad hat einen Platten.");
            }
        } // Ende von GetInfo()

        public bool ReifenIstHeile()
        {
            return _reifenHeile;
        }

    } // Ende der Klasse Fahrrad
} //Ende von Aallen