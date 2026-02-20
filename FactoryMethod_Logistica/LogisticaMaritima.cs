namespace FactoryMethod_Logistica
{
    public class LogisticaMaritima : Logistica
    {
        public override ITransporte CriarTransporte()
        {
            return new Navio();
        }
    }
}
