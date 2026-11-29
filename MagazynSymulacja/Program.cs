namespace MagazynSymulacja
{
    public class Program
    {
        static void Main(string[] args)
        {
            Magazyn magazyn = new Magazyn();
            magazyn.DodajProdukt("Laptop", 10);
            magazyn.DodajProdukt("Monitor", 5);

            Zlecenie z1 = new Zlecenie("Laptop", 3);
            Zlecenie z2 = new Zlecenie("Monitor", 8);

            Console.WriteLine("Laptopy na stanie: " + magazyn.GetStan("Laptop"));

            if (magazyn.Wydaj(z1.GetProdukt(), z1.GetIlosc()))
            {
                Console.WriteLine("Zrealizowano: " + z1);
            }
            else
            {
                Console.WriteLine("Brak towaru: " + z1);
            }

            if (magazyn.Wydaj(z2.GetProdukt(), z2.GetIlosc()))
            {
                Console.WriteLine("Zrealizowano: " + z2);
            }
            else
            {
                Console.WriteLine("Brak towaru: " + z2);
            }

            Console.WriteLine("Laptopy po zamówieniach: " + magazyn.GetStan("Laptop"));
        }
    }
}
