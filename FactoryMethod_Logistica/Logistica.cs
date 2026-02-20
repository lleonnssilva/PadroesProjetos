namespace FactoryMethod_Logistica
{
    public abstract class Logistica
    {
        public abstract ITransporte CriarTransporte();

        public void PlanejarEntrega()
        {
            ITransporte transporte = CriarTransporte();
            transporte.Entregar();
        }
    }
}
