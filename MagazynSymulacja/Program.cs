namespace MagazynSymulacja
{
    public class Program
    {
        static void Main(string[] args)
        {
            Magazyn magazyn = new Magazyn();
            magazyn.DodajProdukt("Laptop", 5);
            magazyn.DodajProdukt("Monitor", 5);

            magazyn.ZlozZamowienie(new Zlecenie("Laptop", 3));
            magazyn.ZlozZamowienie(new Zlecenie("Monitor", 8));
            magazyn.ZlozZamowienie(new Zlecenie("Laptop", 4));
            magazyn.ZamowDostawe(new Zlecenie("Monitor", 30, 2));

            List<Robot> roboty = new List<Robot>();
            roboty.Add(new RobotKompletujacy());
            roboty.Add(new RobotKompletujacy());
            roboty.Add(new RobotUzupelniajacy());

            Console.WriteLine("Liczba robotów: " + Robot.GetLiczbaRobotow());

            for (int tura = 1; tura <= 3; tura++)
            {
                Console.WriteLine("--- Tura " + tura + " ---");

                foreach (string log in magazyn.AktualizujDostawy())
                {
                    Console.WriteLine(log);
                }

                foreach (Robot robot in roboty)
                {
                    Console.WriteLine(robot.Tura(magazyn));
                }

                Console.WriteLine("Stan: Laptop " + magazyn.GetStan("Laptop") + ", Monitor " + magazyn.GetStan("Monitor"));
            }
        }
    }
}
