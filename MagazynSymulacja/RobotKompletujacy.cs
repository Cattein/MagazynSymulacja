using System;
using System.Collections.Generic;
using System.Text;

namespace MagazynSymulacja
{
    public class RobotKompletujacy : Robot
    {
        public RobotKompletujacy() : base("PI")
        {

        }

        public override string Tura(Magazyn magazyn)
        {
            //1 - pobieramy zamowienie
            Zlecenie zamowienie = magazyn.PobierzZamowienie();
            //2 - czy nie null>
            if (zamowienie == null)
            {
                return GetId()+ ": brak zamówień, czeka";
            }
            //3 - czy można wydać produkty
            if(magazyn.Wydaj(zamowienie.GetProdukt(),zamowienie.GetIlosc()))
            {
                return GetId() + ": skompletował zamówienie " + zamowienie;
            }
            //4- zwraca zamówienie do kolejki
            magazyn.ZwrocZamowienie(zamowienie);
            return GetId() + ": brak towaru dla " + zamowienie + ", odkłada na później";

    }
    }
}
