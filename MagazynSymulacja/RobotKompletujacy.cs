
namespace MagazynSymulacja
{
    public class RobotKompletujacy : Robot
    {
        private const int MaksProb = 3;
        public RobotKompletujacy() : base("PI")
        {
        }

        protected override string WykonajZadanie(Magazyn magazyn)
        {
            //1 - pobieramy zamowienie ? - mogę zawierać 0
            Zlecenie? zamowienie = magazyn.PobierzZamowienie();
            //2 - czy nie null>
            if (zamowienie == null)
            {
                return "brak zamówień, myślę o tym, jaki jest sens życia";
            }

            try
            {

                // wydanie towaru
            if (magazyn.TryWydaj(zamowienie.GetProdukt(), zamowienie.GetIlosc()))
                zamowienie.SetStatus(StatusZlecenia.Zrealizowane);
                return "skompletował zamówienie " + zamowienie;
            }
            catch (Exception e)
            {

                if (!magazyn.CzyDostawaWDrodze(zamowienie.GetProdukt()))
                {
                    zamowienie.ZwiekszProby();
                }
                // po kilku próbach odrzucamy zamówienie
                if (zamowienie.GetProby() >= MaksProb)
                {
                    magazyn.OdrzucZamowienie(zamowienie);
                    return "ODRZUCIŁ zamówienie " + zamowienie + " (" + e.Message + ")";
                }


                //4- zwraca zamówienie do kolejki
                magazyn.ZwrocZamowienie(zamowienie);
                return "brak towaru dla " + zamowienie + ", odkłada na później";
            }
        }
    }
}
