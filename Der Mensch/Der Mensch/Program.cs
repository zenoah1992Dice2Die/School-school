//Aufgabe Mensch:
//Grundlagen
//25. Februar 2025
//Erstellen Sie eine Klasse Mensch. Ein Mensch hat neben einem Namen und einem Geschlecht
//auch Größe, Gewicht und Alter. Darüber hinaus hat ein Mensch eine gewisse Position (X, Y) an
//der er sich befindet sowie einen gewissen Energievorrat.
//Ein Mensch kann sich selbst vorstellen. Dabei nennt er alle Details seiner Eigenschaften, darunter
//auch sein Alter.
//Um seine Position zu verändern kann sich ein Mensch natürlich bewegen. Man kann ihm sagen,
//wie weit er sich in X- und Y-Richtung bewegen soll. Diese Bewegung kostet ihn natürlich Energie,
//nämlich die Summe des zurückgelegten Weges in X- und Y-Richtung. Ist nicht genügend Energie
//vorhanden, kann der Mensch die gewünschte Bewegung auch nicht ausführen.
//Um seinen Energievorrat aufzufüllen kann der Mensch essen. Allerdings ist sein Energievorrat
//nach oben begrenzt (z.B. bei 100). Nimmt er beim Essen zu viel Energie zu sich, wird ihm schlecht
//und die zu viel aufgenommene Energie wird ihm doppelt wieder abgezogen (Bsp.: 90 + 25 = 85).
//a)Erstellen Sie die Klasse Mensch in C#. Erzeugen Sie in der Main()-Methode der Klasse
//Program ein Objekt der Klasse Mensch und testen Sie alle Funktionalitäten.
//b)Erzeugen Sie mit einer Schleife und einem kleinen Menu ein Spiel, in dem man den Mensch
//steuern kann.

namespace Der_Mensch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mensch mensch1 = new Mensch("Dniel", "Männlich", 1.80, 82, 30);
            Mensch mensch2 = new Mensch("Grizzelle", "Weiblich", 1.75, 65, 26);
            mensch1.Vorstellen();
            mensch2.Vorstellen();
            mensch1.Bewegen(10, 10);
            mensch1.Bewegen(20, 30);
            mensch1.Vorstellen();
            mensch1.Bewegen(-20, 10);
            mensch1.Bewegen(90, 90);
            mensch1.Bewegen(-20, -30);
            mensch1.Bewegen(5, 5);
        }
    }
    public struct Position()
    {
        public int x_posi;
        public int y_posi;

        public override string ToString()
        {
            return $"{x_posi}:{y_posi}";
        }
    }
    class Mensch
    {
        private string name;
        private string geschlecht;
        private double groesse;
        private int gewicht;
        private int alter;
        private Position position = new Position
        {
            x_posi = 40,
            y_posi = 25
        };
        private int energie = 200;
        private int maxEnergie = 250;

        public void Vorstellen()
        {
            if (geschlecht == "Männlich")

            {
                Console.WriteLine($"Guten Tag, Ich bin {this.name}, offensichtlich {this.geschlecht} wir sind heute hier bei {this.position} zusammen gekommen um mich zu feiern.");
                Console.WriteLine($"Ich Wiege Übrigens {this.gewicht}, bin {this.groesse} und {this.alter} Jahre alt.");
                Console.WriteLine($"Ich besitze einen ManaPool von {this.energie}/{this.maxEnergie} und bin darauf sehr stolz");
            }
            else
            {
                Console.WriteLine($"Guten Tag, Ich bin die {this.name}, offensichtlich {this.geschlecht} wir sind heute hier bei {this.position}.");
                Console.WriteLine($"Ich Wiege Übrigens sportliche {this.gewicht}, bin {this.groesse} groß und {this.alter} Jahre alt.");
                Console.WriteLine($"Ich besitze einen ManaPool von {this.energie}/{this.maxEnergie} das hat nicht jeder");
            }
        }
        public void Bewegen(int x = 55,int y = 55)
        {
            int verbrauch = Math.Abs (x) + Math.Abs(y);
            if (energie >= verbrauch)
            {
                position.x_posi += x;
                position.y_posi += y;
                energie -= verbrauch;
                Console.WriteLine($"{this.position}.");
            }
            else
            {
                Console.WriteLine($"Na Prima! {energie} ist nicht genug Mana.");
            }
        }

        public void Essen()
        {
            Console.WriteLine("");
        }
        public Mensch(string name, string geschlecht, double groesse, int gewicht, int alter)
        {
            this.name = name;
            this.geschlecht = geschlecht;
            this.groesse = groesse;
            this.gewicht = gewicht;
            this.alter = alter;
            if (alter < 18 || alter > 90)
            {
                this.alter = 20;
            }
            if (groesse < 1.0 || groesse > 2.50)
            {
                this.groesse = 1.77;
            }
            if (gewicht <= 49 || gewicht > 250)
            {
                this.gewicht = 80;
            }
        }
    }
}