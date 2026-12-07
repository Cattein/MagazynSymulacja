using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static MagazynSymulacja.Itrefejsy;

namespace MagazynSymulacja
{
    public abstract class Robot : INaprawialny, IRaportowalny
    {
        private static int licznik = 0;
        private string id;
        private const double SzansaAwarii = 0.12;
        private const int MinBateria = 15;
        private int bateria;
        private StanRobota stan;

        protected Robot(string prefiks)
        {
            licznik++;
            this.id = prefiks + "-" + licznik;
            this.bateria = 100;
            this.stan = StanRobota.Sprawny;
        }

        public string GetId()
        {
            return id;
        }

        public static int GetLiczbaRobotow()
        {
            return licznik;
        }
        public bool CzyZepsuty()
        {
            return stan == StanRobota.Zepsuty;
        }
        public void Napraw()
        {
            stan = StanRobota.Sprawny;
            bateria = 100;
        }


        protected abstract string WykonajZadanie(Magazyn magazyn);


        // wspólna logika tury: awaria -> ładowanie -> praca
        public string Tura(Magazyn magazyn)
        {
            if (stan == StanRobota.Zepsuty)
            {
                return id + ": uszkodzony, czeka na serwisanta";
            }
            if (bateria < MinBateria)
            {
                bateria = Math.Min(bateria, MinBateria + 50);
                return id + ": ładuje baterię (" + bateria + "%)";
            }
            if (Narzedzia.Szansa(SzansaAwarii))
            {
                stan = StanRobota.Zepsuty;
                return id + ": awaria robota";

            }
            bateria -= 10;

            try
            {
                return id + ": " + WykonajZadanie(magazyn);
            }
            catch (Exception e)
            {
                {
                    return id + ": Błąd operacji :( " + e.Message;
                }
            }
        }

        public string Raport()
        {
            string opis;

            switch (stan)
            {
                case StanRobota.Zepsuty:
                    opis = "Zepsuty -.-";
                    break;
                case StanRobota.Sprawny:
                    opis = "Oki-doki:)";
                    break;

                default:
                    opis = "Nieznany stan";
                    break;
            }
            return "  " + id.PadRight(8) + " bateria " + " " + bateria + "%  " + opis;

        }

    }
}
