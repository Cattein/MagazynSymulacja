using System;
using System.Collections.Generic;
using System.Text;

namespace MagazynSymulacja
{
    internal class Itrefejsy
    {
        public interface IRaportowalny
        {
            string Raport();
        }

        public interface INaprawialny
        {
            bool CzyZepsuty();
            void Napraw();
        }

    }
}
