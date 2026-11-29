using System;
using System.Collections.Generic;
using System.Text;

namespace MagazynSymulacja
{
    public class Zlecenie
    {
        public string produkt;
        public int ilosc;

        //konstruktor 
        public Zlecenie(string podanyProdukt, int podanaIlosc) 
        {
            this.produkt = podanyProdukt;
            this.ilosc = podanaIlosc;
        }
    }
}
