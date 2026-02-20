namespace FactoryMethod_Logistica
{
    public class LogisticaRodoviaria : Logistica
    {
        public override ITransporte CriarTransporte()
        {
            return new Caminhao();
        }
    }
}
