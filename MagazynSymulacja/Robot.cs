using System;
using System.Collections.Generic;
using System.Text;

namespace MagazynSymulacja
{
    public abstract class Robot
    {
        private static int licznik = 0;
        private string id;

        protected Robot(string prefiks)
        {
            licznik++;
            this.id = prefiks + "-" + licznik;
        }

        public string GetId()
        {
            return id;
        }

        public static int GetLiczbaRobotow()
        {
            return licznik;
        }

        public abstract string Tura(Magazyn magazyn);
    }
}
