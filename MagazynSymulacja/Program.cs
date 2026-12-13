namespace MagazynSymulacja
{
	public class Program
	{
		private const int LiczbaTur = 50;
		private static string[] NazwyProduktow = { "Laptop", "Monitor", "Klawiatura", "Mysz" };
		private static string[] ImionaPracownikow = { "Marek", "Jan", "Piotr", "Adam", "Kamil", "Pawel", "Michal", "Filip" };
		static void Main(string[] args)
		{
			Console.OutputEncoding = System.Text.Encoding.UTF8;// żeby w konsoli były polskie litery
			// wybór konfiguracji symulacji
			Ustawienia ustawienia = WybierzUstawienia();
			// utworzenie magazynu
			Magazyn magazyn = UtworzMagazyn();
			// utworzenie pracowników i robotów
			List<Pracownik> pracownicy = UtworzPracownikow(ustawienia.Pracownicy);
			List<Robot> roboty = UtworzRoboty(ustawienia);

			Console.WriteLine("\n=== SYMULACJA AUTOMATYCZNEGO MAGAZYNU ===");
			Console.WriteLine("Konfiguracja: " + ustawienia.Nazwa);
			Console.WriteLine("Liczba robotów: " + Robot.GetLiczbaRobotow()+ ", liczba tur: " + ustawienia.Tury);
			Console.WriteLine();
			for (int tura = 1; tura <= ustawienia.Tury; tura++)
			{
				WykonajTure(tura, magazyn, roboty, pracownicy);
				Thread.Sleep(500); // pauza, żeby było widać, co się dzieje 
			}
			WypiszPodsumowanie(magazyn, pracownicy);
		}


		// wybór konfiguracji symulacji
		private static Ustawienia WybierzUstawienia()
		{
			Console.WriteLine("=== WYBÓR KONFIGURACJI ===");
			Console.WriteLine("1. Standardowa");
			Console.WriteLine("2. Dużo robotów");
			Console.WriteLine("3. Dużo pracowników");
			Console.WriteLine("4. Własna konfiguracja");
			Console.Write("Wybór: ");
			string wybor = Console.ReadLine();
			switch (wybor)
			{
				case "1":
					return new Ustawienia();

				case "2":
					return new Ustawienia
					{
						Nazwa = "Dużo robotów",
						Kompletujace = 8,
						Uzupelniajace = 3
					};
				case "3":
					return new Ustawienia
					{
						Nazwa = "Dużo pracowników",
						Pracownicy = 5,
					};

				case "4":
					int liczba1, liczba2, liczba3, liczba4;

					Console.WriteLine("Roboty kompletujące");
					liczba1 = int.Parse(Console.ReadLine());
					Console.WriteLine("Roboty uzupełniające");
					liczba2 = int.Parse(Console.ReadLine());
					Console.WriteLine("Liczba pracowników");
					liczba3 = int.Parse(Console.ReadLine());
					Console.WriteLine("Liczba tur symulacji");
					liczba4 = int.Parse(Console.ReadLine());

					return new Ustawienia
					{
						Nazwa = "Własna konfiguracja",
						Kompletujace = liczba1,
						Uzupelniajace = liczba2,
						Pracownicy = liczba3,
						Tury = liczba4
					};


				default:
					Console.WriteLine("Nieprawidłowy wybór. Wybrano konfigurację standardową");
					return new Ustawienia();
			}
		}
		private static Magazyn UtworzMagazyn()
		{
			Magazyn magazyn = new Magazyn();
			foreach (string nazwa in NazwyProduktow)
			{
				magazyn.DodajProdukt(nazwa, 25);
			}
			return magazyn;
		}
		private static List<Robot> UtworzRoboty(Ustawienia ustawienia)
		{
			List<Robot> roboty = new List<Robot>();
			for (int i = 0; i < ustawienia.Kompletujace; i++)
			{
				roboty.Add(new RobotKompletujacy());
			}
			for (int i = 0; i < ustawienia.Uzupelniajace; i++)
			{
				roboty.Add(new RobotUzupelniajacy());
			}
			return roboty;
		}
		private static List<Pracownik> UtworzPracownikow(int liczba)
		{
			List<Pracownik> pracownicy = new List<Pracownik>();
			for (int i = 0; i < liczba; i++)
			{
				// % zaczyna listę imion od początku, gdy się skończy
				pracownicy.Add(new Pracownik(ImionaPracownikow[i % ImionaPracownikow.Length]));
			}
			return pracownicy;
		}

		private static void WykonajTure(int tura, Magazyn magazyn, List<Robot> roboty, List<Pracownik> pracownicy)
		{
			Console.WriteLine("--- Tura " + tura + " ---");
			// generowanie nowych zamówień klientów
			GenerujZamowienia(magazyn);
			// aktualizacja dostaw
			foreach (string log in magazyn.AktualizujDostawy())// można zapisać w jednej linii, ale jest to mniej czytelne
			{
				Console.WriteLine("  [rampa] " + log);
			}
			foreach (Robot robot in roboty)
			{
				Console.WriteLine("  " + robot.Tura(magazyn));
			}
			// praca pracowników
			foreach (Pracownik pracownik in pracownicy)
			{
				pracownik.Tura(roboty, magazyn);
			}
			//aktualnego stan magazynu i robotów
			Console.WriteLine("Magazyn:");
			Console.WriteLine(magazyn.Raport());
			Console.WriteLine("Roboty:");
			foreach (IRaport r in roboty) Console.WriteLine(r.Raport());
			Console.WriteLine();

		}

		// losowe zamówienia klientów w każdej turze
		private static void GenerujZamowienia(Magazyn magazyn)
		{

			int ile = Narzedzia.Rng.Next(0, 4);   // 0-3 zamówienia na turę
			for (int i = 0; i < ile; i++)
			{
				string produkt = NazwyProduktow[Narzedzia.Rng.Next(NazwyProduktow.Length)];
				int ilosc = Narzedzia.Rng.Next(1, 20);   // 1-6 sztuk
				Zlecenie zamowienie = new Zlecenie(produkt, ilosc);
				magazyn.ZlozZamowienie(zamowienie);
				Console.WriteLine("  [klient] nowe zamówienie: " + zamowienie);
			}
		}
		private static void WypiszPodsumowanie(Magazyn magazyn, List<Pracownik> pracownicy)
		{
			int naprawy = 0;
			foreach (Pracownik pracownik in pracownicy)naprawy += pracownik.GetNaprawy();
			Console.WriteLine("\n=== PODSUMOWANIE ===");
			Console.WriteLine("Zrealizowane zamówienia: " + magazyn.GetZrealizowane());
			Console.WriteLine("Odrzucone zamówienia:    " + magazyn.GetOdrzucone());
			Console.WriteLine("Naprawy robotów:         " + naprawy);
		}

	}
}