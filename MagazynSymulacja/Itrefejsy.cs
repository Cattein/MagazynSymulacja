namespace MagazynSymulacja
{
    public interface Interfejsy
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
