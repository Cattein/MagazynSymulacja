using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MagazynSymulacja
{
    public class Pracownik
    {
        int naprawa;
        string imie;
        private const int ProgZapasu = 10;      // <  zamawiamy dostawę
        private const int WielkoscDostawy = 15;
        private const int CzasDostawy = 3;

        public Pracownik( string imie)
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
            for(int i = 0; i < Robot.GetLiczbaRobotow() && naprawyTura < 2; i++) {
                if (roboty[i].CzyZepsuty())
                {
                    RobotNieDziała(roboty[i]);
                    naprawyTura++;
                    Console.WriteLine(imie + " naprawił robota " + roboty[i].GetId());
                }
             
                }

            // jeśli nie było napraw, sprawdza zapasy
            if (naprawyTura == 0) {
                    foreach (string produkt in magazyn.Produkty())
                    {
                    if (magazyn.GetStan(produkt) < ProgZapasu && !magazyn.CzyDostawaWDrodze(produkt))
                    {
                        magazyn.ZamowDostawe(new Zlecenie(produkt, WielkoscDostawy, CzasDostawy));
                        Console.WriteLine(imie + " zamawia dostawę: " + WielkoscDostawy + " x " + produkt
                        + " (mało na półkach: " + magazyn.GetStan(produkt) + ")");

                    }
                }
                
            }
                
        }

       private string RobotNieDziała(Robot robot)
        {
            robot.Napraw();
            naprawa++;
            return imie + " naprawił robota " + robot.GetId();
        }


    }
}
