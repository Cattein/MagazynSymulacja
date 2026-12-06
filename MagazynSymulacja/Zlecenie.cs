using System;
using System.Collections.Generic;
using System.Text;

namespace MagazynSymulacja
{
    public class Zlecenie
    {
        private string produkt;
        private int ilosc;
        private int turDoPrzyjazdu; // wartość jest potrzebna wyłącznie w przypadku dostaw
        private StatusZlecenia status = StatusZlecenia.Oczekuje;
        private int proby;   // ile razy robot próbował zrealizować zamówienie



        //konstruktor dla dostaw
        public Zlecenie(string podanyProdukt, int podanaIlosc, int turDoPrzyjazdu)
        {

            if (podanaIlosc < 1)
            {
                throw new Exception("Ilość musi być dodatnia");
            }

            this.produkt = podanyProdukt;
            this.ilosc = podanaIlosc;
            this.turDoPrzyjazdu = turDoPrzyjazdu;
        }

        //konstruktor dla zamowień klientów
        public Zlecenie(string produkt, int ilosc) : this(produkt, ilosc, 0)
        {
        }

        public int GetProby(){ return proby; }

        public void ZwiekszProby(){proby++; }
        public StatusZlecenia GetStatus() { return status; }
        public void SetStatus(StatusZlecenia nowyStatus) { status = nowyStatus; }

        public string GetProdukt() { return produkt; }
        public int GetIlosc() { return ilosc; }
        public int GetTurDoPrzyjazdu() { return turDoPrzyjazdu; }
        public void SetTurDoPrzyjazdu(int nowaWartosc) { turDoPrzyjazdu = nowaWartosc; }

        public bool CzyPrzyjechalo()
        {
            return turDoPrzyjazdu <= 0;
        }

        public void OdliczTure()
        {
            if (turDoPrzyjazdu > 0)
            {
                turDoPrzyjazdu--;
            }
        }

        //dla CW
        public override string ToString()
        {
            return ilosc + " x " + produkt;
        }
    }
}
