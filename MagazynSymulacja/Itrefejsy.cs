namespace MagazynSymulacja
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
