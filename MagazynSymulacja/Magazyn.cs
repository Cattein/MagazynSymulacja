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
        // dostawy które są jeszcze w drodze
        private List<Zlecenie> dostawyWDrodze = new List<Zlecenie>();
        //dostawy, które dotarły do magazynu
        private Queue<Zlecenie> przybyleDostawy = new Queue<Zlecenie>();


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

        // dodaje nową dostawę do listy dostaw w drodze
        public void ZamowDostawe(Zlecenie dostawa)
        {
            dostawyWDrodze.Add(dostawa);
        }


        // aktualizuje dostawy podczas każdej tury
        public void AktualizujDostawy()
        {
            // sprawdza dostawy od końca listy
            for (int i = dostawyWDrodze.Count - 1; i >= 0; i--)
            {
                Zlecenie dostawa = dostawyWDrodze[i];
                dostawa.OdliczTure();

                // sprawdza czy dostawa dotarła
                if (dostawa.CzyPrzyjechalo())
                {
                    // przenosi dostawę do kolejki przybyłych
                    dostawyWDrodze.RemoveAt(i);
                    przybyleDostawy.Enqueue(dostawa);

                }
            }
        }

        // pobiera dostawę z kolejki
        public Zlecenie? PobierzDostawe()
        {
            if (przybyleDostawy.Count > 0)
            {
                return przybyleDostawy.Dequeue();
            }

            return null;
        }

        // zwiększa stan produktu po przyjęciu dostawy
        public void Przyjmij(string produkt, int ilosc)
        {
            stany[produkt] = GetStan(produkt) + ilosc;
        }


    }
}
