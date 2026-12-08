namespace TV_Übung_07._12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TV fernseher1 = new TV();
            fernseher1.TurnOn();
            fernseher1.RaiseVolume(50);
            fernseher1.ChangeChannel(5);
            fernseher1.GetInfo();
        }

        class TV
        {
            private bool switchedOn = false;
            private int volume = 0;
            private int channel = 1;

            public void TurnOn()
            {
                switchedOn = true;
                Console.WriteLine("Der Fernseher wurde eingeschaltet.");
            }
            public void TurnOff()
            {
                switchedOn = false;
                Console.WriteLine("Der Fernseher wurde ausgeschaltet.");
            }
            public void RaiseVolume(int amount)
            {
                if (volume + amount <= 100 && amount >= 0)
                {
                    volume += amount;
                }
            }
            public void LowerVolume(int amount)
            {
                if (volume - amount >= 0 && amount >= 0)
                {
                    volume -= amount;
                }
            }

            public void ChangeChannel(int newChannel)
            {
                channel = newChannel;
            }
            public void PreviousChannel()
            {
                channel--;

                if (channel == 0)
                {
                    channel = 99;
                }
            }
            public bool IsOn()
            {
                return switchedOn;
            }
            public void GetInfo()
            {
                if (switchedOn)
                {
                    Console.WriteLine($"Der Fernseher ist an, es läuft Kanal {channel} und auf Lautstärke {volume}");
                }

                else
                {
                    Console.WriteLine($"Der Fernseher ist aus.");
                }
            }
        }
    }
}