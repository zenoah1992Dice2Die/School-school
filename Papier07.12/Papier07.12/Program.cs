using System.Runtime.ConstrainedExecution;

namespace Papier07._12

//Aufgabe Papier:
//Erstellen Sie die Klasse Papier:
// Es gibt eine Methode zur Berechnung der Fläche(Länge x Breite)
// Es gibt eine Methode zur Ausgabe der Fläche im Format:
//"Das Papier mit der Länge xx.x cm und Breite yy.y cm hat eine Fläche von zz.z Quadratmeter.“
//Erstellen Sie die Klasse Papier in C#. Erzeugen Sie dann in der
//Main()-Methode der Klasse Program mehrere Objekte vom Typ
//Papier mit unterschiedlichen Maßen und prüfen Sie die
//Funktionalitäten.


{
    internal class Program
    {
        static void Main(string[] args)
        {
            Papier papier1 = new Papier(29.7, 21.0);
            papier1.FlaecheAusgeben();
        }

        class Papier
        {
            private double laenge;
            private double breite;

            public Papier(double l, double b)
            {
                laenge = l;
                breite = b;
            }
            public double FlaecheBerechnen()
            {

                double flaeche = laenge * breite;
                return flaeche *= 0.0001;
            }

            public void FlaecheAusgeben()
            {
                double flaeche = FlaecheBerechnen();
                Console.WriteLine($"Die Flaeche beträgt {flaeche:F5}");
                Console.WriteLine($"Die Breite beträgt {breite}");
                Console.WriteLine($"Die Länge beträgt {laenge}");
            }
        }
    }
}