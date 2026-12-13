namespace MagazynSymulacja
{
    public class Pracownik :IRaport
    {
        int naprawa;
        string imie;
        private const int ProgZapasu = 10;      // <  zamawiamy dostawę
        private const int WielkoscDostawy = 15;
        private const int CzasDostawy = 3;
        private int zamowioneDostawy = 0;
        public Pracownik(string imie)
        {
            this.naprawa = 0;
            this.imie = imie;
        }
        public int GetNaprawy()
        {
            return naprawa;
        }
        public void Tura(List<Robot> roboty, Magazyn magazyn)
        {
            int naprawyTura = 0;
            for (int i = 0; i < roboty.Count && naprawyTura < 2; i++)
            {
                if (roboty[i].CzyZepsuty())
                {
                    RobotNieDziała(roboty[i]);
                    naprawyTura++;
                    Console.WriteLine(imie + " naprawił robota " + roboty[i].GetId());
                }
            }
            // jeśli nie było napraw, sprawdza zapasy
            if (naprawyTura == 0)
            {
                bool cosZamowil = false;
                foreach (string produkt in magazyn.Produkty())
                {
                    if (magazyn.GetStan(produkt) < ProgZapasu && !magazyn.CzyDostawaWDrodze(produkt))
                    {
                        magazyn.ZamowDostawe(new Zlecenie(produkt, WielkoscDostawy, CzasDostawy));
                        zamowioneDostawy++;
                        Console.WriteLine(imie + " zamawia dostawę: " + WielkoscDostawy + " x " + produkt
                        + " (mało na półkach: " + magazyn.GetStan(produkt) + ")");
                        cosZamowil = true;

                    }
                }
                if (!cosZamowil) Console.WriteLine(imie + " gra w Minecraft");
            }
        }
        private string RobotNieDziała(Robot robot)
        {
            robot.Napraw();
            naprawa++;
            return imie + " naprawił robota " + robot.GetId();
        }
        public string Raport()
        {
            return "  " + imie.PadRight(8) + " naprawy: " + naprawa + ", zamówione dostawy: " + zamowioneDostawy;
        }
    }
}
