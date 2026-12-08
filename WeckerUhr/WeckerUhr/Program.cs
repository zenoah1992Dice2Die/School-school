namespace WeckerUhr
{

    class Uhr
    {
        private int _stunde;
        private int _minute;
        private int _weckStunde;
        private int _weckMinute;
        private bool _weckerAktiv;


        public void SetzeZeit(int stunden, int minuten)
        {
            if (stunden < 24 && stunden >= 0)
            {
                _stunde = stunden;
                Console.WriteLine("Der Tag hat 24 Stunden");
            }

            if (minuten < 60 && minuten >= 0)
            {

                _minute = minuten;
                Console.WriteLine("Die Stunde hat 60 Minuten");
            }
        }
        public void ZeigeZeit()
        {
            Console.WriteLine($"Es ist {_stunde:D2}:{_minute:D2} Uhr.");
        }
        public void Tick()
        {
            if (_minute < 59)
            {
                _minute++;
            }
            else
            {
                _minute = 0;
                if (_stunde < 23)
                {
                    _stunde++;
                }
                else
                {
                    _stunde = 0;
                }
            }

            if (_weckerAktiv)
            {
                if (_weckStunde == _stunde && _weckMinute == _minute)
                {
                    Console.WriteLine("RIIIIING!");
                    if (Random.Shared.Next(2) == 0)
                        Schlummern();
                    else
                        _weckerAktiv = false;
                }
            }
        }
        public void Vorstellen(int n)
        {
            if (n > 0)
            {
                for (int i = 0; i < n; i++)
                {
                    Tick();
                }
            }
        }
        public void StelleWecker(int stunde, int minute)
        {
            if (stunde <= 23 && minute <= 59 && stunde >= 0 && minute >= 0)
            {
                _weckStunde = stunde;
                _weckMinute = minute;
                _weckerAktiv = true;
            }
        }
        public void WeckerAus()
        {
            _weckerAktiv = false;
        }
        public void Schlummern()
        {
            if (_minute < 55)
            {
                StelleWecker(_stunde, _minute + 5);
            }
            else
            {
                int neueMinute = (_minute + 5) - 60;
                int neueStunde = _stunde + 1;
                if (neueStunde > 23)
                {
                    neueStunde = 0;
                }
                StelleWecker(neueStunde, neueMinute);
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Uhr eins = new Uhr();
            eins.SetzeZeit(22, 50);
            eins.SetzeZeit(99, 5990);
            eins.StelleWecker(23, 51);
            eins.StelleWecker(999, 999);

            //eins.Vorstellen(250);
            while (true)
            {
                eins.Tick();
                eins.ZeigeZeit();
                Thread.Sleep(200);
            }
        }
    }
}