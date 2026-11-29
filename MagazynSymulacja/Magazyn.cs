using System.Reflection.Metadata;

using System;
using System.Collections.Generic;
using System.Text;

namespace MagazynSymulacja
{
    public class Magazyn
    {
        //słownik - możemy wyszukać liczbę laptopów według nazwy stany["Laptop"]
        private Dictionary<string, int> stany = new Dictionary<string, int>();

        public void DodajProdukt(string nazwa, int ilosc)
        {
            stany[nazwa] = ilosc;
        }
         public int GetStan(string produkt)
        {
            //sprawdza, czy dany termin występuje w słowniku
            if (stany.ContainsKey(produkt))
            {
                return stany[produkt];
            }
            return 0;
        }

        public bool Wydaj(string produkt, int ilosc) {
            if (GetStan(produkt) < ilosc){
                return false;
            }
            stany[produkt] = stany[produkt] -ilosc;
            return true;
        }
        
    } 
}
