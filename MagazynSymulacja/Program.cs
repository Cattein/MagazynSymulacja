namespace MagazynSymulacja
{
    public class Program
    {
        static void Main(string[] args)
        {
            Zlecenie a = new Zlecenie("Laptop", 3);
            Zlecenie b = new Zlecenie("Monitor", 10);

            Console.WriteLine(a.ilosc + " x " + a.produkt);
            Console.WriteLine(b.ilosc + " x " + b.produkt);

        }
    }
}
