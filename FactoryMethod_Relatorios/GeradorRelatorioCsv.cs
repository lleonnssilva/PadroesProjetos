namespace FactoryMethod_Relatorios
{
    public class GeradorRelatorioCsv : GeradorRelatorio
    {
        protected override IRelatorio CriarRelatorio()
        {
            return new RelatorioCsv();
        }
    }
}
