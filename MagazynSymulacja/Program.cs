namespace MagazynSymulacja
{
    public class Program
    {
        static void Main(string[] args)
        {
            Zlecenie a = new Zlecenie("Laptop", 3);
            Zlecenie b = new Zlecenie("Monitor", 10);

            Console.WriteLine($"{a.GetIlosc()} x {a.GetProdukt()}");
            Console.WriteLine($"{b.GetIlosc()} x {b.GetProdukt()}");

        }
    }
}
