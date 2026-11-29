using System;
using System.Collections.Generic;
using System.Text;

namespace MagazynSymulacja
{
    public class Zlecenie
    {
        private string produkt;
        private int ilosc;

        //konstruktor 
        public Zlecenie(string podanyProdukt, int podanaIlosc) 
        {
            if (podanaIlosc < 1)
            {
                podanaIlosc = 1; 

            }
            this.produkt = podanyProdukt;
            this.ilosc = podanaIlosc;
        }
        public string GetProdukt()
        {
            return produkt;
        }

        public int GetIlosc()
        {
            return ilosc;
        }

    }
}
