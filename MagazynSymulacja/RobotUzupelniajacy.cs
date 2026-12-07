using System;
using System.Collections.Generic;
using System.Text;

namespace MagazynSymulacja
{
    public class RobotUzupelniajacy : Robot
    {
        public RobotUzupelniajacy() : base("ETA")
        {
        }

        protected override string WykonajZadanie(Magazyn magazyn)
        {
            // pobiera dostawę z kolejki
            Zlecenie? dostawa = magazyn.PobierzDostawe();

            // sprawdza czy są dostawy do rozładunku
            if (dostawa == null)
            {
                return GetId() + ": brak dostaw do rozładunku";
            }

            // dodaje produkty do magazynu
            magazyn.Przyjmij(dostawa.GetProdukt(), dostawa.GetIlosc());
            return GetId() + ": rozładował dostawę: " + dostawa;
        }
    }
}
