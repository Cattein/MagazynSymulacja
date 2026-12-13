namespace MagazynSymulacja
{
    public class Magazyn : IRaport
    {
        //słownik - możemy wyszukać liczbę laptopów według nazwy stany["Laptop"]
        private Dictionary<string, int> stany = new Dictionary<string, int>();
        // dostawy które są jeszcze w drodze
        private List<Zlecenie> dostawyWDrodze = new List<Zlecenie>();
        //dostawy, które dotarły do magazynu
        private Queue<Zlecenie> przybyleDostawy = new Queue<Zlecenie>();
        //zamowienie dla robotów
        private Queue<Zlecenie> zamowienia = new Queue<Zlecenie>();
        //no lista z zamówieniami, które były odrzucone
        private Queue<Zlecenie> odrzuconeZamowienia = new Queue<Zlecenie>();
        // statyczne liczniki
        private static int zrealizowane = 0;
        private static int odrzucone = 0;
        public int GetZrealizowane() { return zrealizowane; }
        public int GetOdrzucone() { return odrzucone; }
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
        //zabranie produkta z półki
        public void Wydaj(string produkt, int ilosc)
        {
            if (GetStan(produkt) < ilosc)
            {
                throw new Exception("Brak towaru: " + produkt);
            }
            stany[produkt] -= ilosc;
            zrealizowane++;
        }
        // dodaje nową dostawę do listy dostaw w drodze
        public void ZamowDostawe(Zlecenie dostawa)
        {
            dostawyWDrodze.Add(dostawa);
        }
        // aktualizuje dostawy podczas każdej tury
        public string AktualizujDostawy()
        {
            string wynik = "";
            // tworzy listę komunikatów do CW
            List<string> logi = new List<string>();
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
                    przybyleDostawy.Enqueue(dostawa); //Enqueue - dodaje nowy element na koniec kolejki.
                    wynik += "  [rampa] Ciężarówka przyjechała na rampę: " + dostawa + Environment.NewLine;
                }
            }
            return wynik;
        }
        // pobiera dostawę z kolejki ? = zwraca albo dostawę, albo wartość null, jeśli kolejka jest pusta.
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
        // dodaje zamówienie do kolejki
        public void ZlozZamowienie(Zlecenie zamowienie)
        {
            zamowienia.Enqueue(zamowienie);
        }
        // pobiera pierwsze zamówienie z kolejki
        public Zlecenie? PobierzZamowienie()
        {
            if (zamowienia.Count > 0)
            {
                return zamowienia.Dequeue();//jednocześnie usuwa zamówienie stamtąd
            }
            return null;
        }
        // dodaje ponownie zamówienie do kolejki(jeśli robot nie zdołał zrealizować zamówienia)
        public void ZwrocZamowienie(Zlecenie zamowienie)
        {
            zamowienia.Enqueue(zamowienie);
        }
        //orzucenie zamowienie oraz licznik
        public void OdrzucZamowienie(Zlecenie zamowienie)
        {
            zamowienie.SetStatus(StatusZlecenia.Odrzucone);
            odrzuconeZamowienia.Enqueue(zamowienie);
            odrzucone++;
        }
        //otrzymanie odrzuconego zamówienia
        public Zlecenie? PobierzOdrzuconeZamowienie()
        {
            if (odrzuconeZamowienia.Count > 0)
            {
                return odrzuconeZamowienia.Dequeue();
            }
            return null;
        }
        // lista nazw produktów w magazynie
        public List<string> Produkty()
        {
            return stany.Keys.ToList();
        }
        // czy dostawa tego produktu jest już w drodze albo czeka na rampie
        public bool CzyDostawaWDrodze(string produkt)
        {
            foreach (Zlecenie d in dostawyWDrodze)
            {
                if (d.GetProdukt() == produkt)
                {
                    return true;
                }
            }
            foreach (Zlecenie d in przybyleDostawy)
            {
                if (d.GetProdukt() == produkt)
                {
                    return true;
                }
            }
            return false;
        }
        // raport stanu magazynu do konsoli
        public string Raport()
        {
            List<string> linie = new List<string>();
            // dodanie aktualnego stanu każdego produktu
            foreach (KeyValuePair<string, int> para in stany) //KeyValuePair -  pobieranie nazwy produktu (Key) i jego ilości (Value) ze słownika
            {
                linie.Add("  " + para.Key.PadRight(12) + " " + " " + para.Value + " szt.");//uzupelnienie spacjami, aby wyrównać raport
            }
            linie.Add("  Zamówienia w kolejce: " + zamowienia.Count + ", dostawy na rampie: " + przybyleDostawy.Count
                + ", w drodze: " + dostawyWDrodze.Count);
            return string.Join(Environment.NewLine, linie);// połączenie linii raportu w jeden tekst
            //Environment.NewLine - zamiast przecinków każdy wiersz będzie zaczynał się od nowego wiersza
        }
    }
}
