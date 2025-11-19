using DataBaseBroker;

namespace SistemskeOperacije
{
    public abstract class OpstaSO
    {
        public void IzvrsiSO(object obj)
        {
            try
            {
                repo.OtvoriKonekciju();
                repo.ZapocniTransakciju();

                Validacija(obj);
                Izvrsi(obj);

                repo.Commit();
            }
            catch (Exception ex)
            {
                repo.RollBack();
                throw new Exception("Greška prilikom izvršenja sistemske operacije: " + ex.Message);
            }
            finally
            {
                repo.ZatvoriKonekciju();
            }
        }

        protected virtual void Validacija(object obj) { }

        protected abstract void Izvrsi(object obj);

        protected IGenerickiRepo repo = new GenerickiRepo();
        //interfejs=koju implementaciju koristi!
    }
}
