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
            magazyn.ZamowDostawe(new Zlecenie("Monitor", 30, 2));


            for (int tura = 1; tura <= 3; tura++)
            {
                Console.WriteLine("--- Tura " + tura + " ---");

                magazyn.AktualizujDostawy();
               
                Zlecenie? dostawa = magazyn.PobierzDostawe();
                if (dostawa != null)
                {
                    magazyn.Przyjmij(dostawa.GetProdukt(), dostawa.GetIlosc());
                    Console.WriteLine("Rozładowano: " + dostawa);
                }

                Console.WriteLine("Monitory na stanie: " + magazyn.GetStan("Monitor"));
            }
        }
    }
}
