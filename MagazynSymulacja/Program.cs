using static MagazynSymulacja.Interfejsy;

namespace MagazynSymulacja
{
    public class Program
    {
        private const int LiczbaTur = 50;
        private static readonly string[] NazwyProduktow = { "Laptop", "Monitor", "Klawiatura", "Mysz" };

        static void Main(string[] args)
        {
            // żeby w konsoli były polskie litery
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Magazyn magazyn = new Magazyn();
            foreach (string nazwa in NazwyProduktow)
            {
                magazyn.DodajProdukt(nazwa, 25);
            }


            Pracownik pracownik = new Pracownik("Marek");

            // polimorfizm: lista typu bazowego, w środku różne roboty
            List<Robot> roboty = new List<Robot>();
            roboty.Add(new RobotKompletujacy());
            roboty.Add(new RobotKompletujacy());
            roboty.Add(new RobotUzupelniajacy());

            Console.WriteLine("=== SYMULACJA AUTOMATYCZNEGO MAGAZYNU ===");
            Console.WriteLine("Liczba robotów: " + Robot.GetLiczbaRobotow() + ", liczba tur: " + LiczbaTur);
            Console.WriteLine();

            for (int tura = 1; tura <= LiczbaTur; tura++)
            {
                Console.WriteLine("--- Tura " + tura + " ---");

                GenerujZamowienia(magazyn);

                foreach (string log in magazyn.AktualizujDostawy())
                {
                    Console.WriteLine("  [rampa] " + log);
                }

                foreach (Robot robot in roboty)
                {
                    Console.WriteLine("  " + robot.Tura(magazyn));
                }
                pracownik.Tura(roboty, magazyn);

                pracownik.Tura(roboty, magazyn);
                Console.WriteLine("Magazyn:");
                Console.WriteLine(magazyn.Raport());
                Console.WriteLine("Roboty:");
                foreach (IRaportowalny r in roboty)
                {
                    Console.WriteLine(r.Raport());
                }
                Console.WriteLine();

                Thread.Sleep(400);
            }

            Console.WriteLine("=== PODSUMOWANIE ===");
            Console.WriteLine("Zrealizowane zamówienia: " + Magazyn.GetZrealizowane());
            Console.WriteLine("Odrzucone zamówienia:    " + Magazyn.GetOdrzucone());
            Console.WriteLine("Naprawy robotów:         " + pracownik.GetNaprawy());
        }

        // losowe zamówienia klientów w każdej turze
        private static void GenerujZamowienia(Magazyn magazyn)
        {
            int ile = Narzedzia.Rng.Next(0, 4);   // 0-3 zamówienia na turę

            for (int i = 0; i < ile; i++)
            {
                string produkt = NazwyProduktow[Narzedzia.Rng.Next(NazwyProduktow.Length)];
                int ilosc = Narzedzia.Rng.Next(1, 7);   // 1-6 sztuk
                Zlecenie zamowienie = new Zlecenie(produkt, ilosc);
                magazyn.ZlozZamowienie(zamowienie);
                Console.WriteLine("  [klient] nowe zamówienie: " + zamowienie);
            }
        }
    }
}