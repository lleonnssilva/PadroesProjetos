namespace FactoryMethod_Relatorios
{
    public class GeradorRelatorioPdf : GeradorRelatorio
    {
        protected override IRelatorio CriarRelatorio()
        {
            return new RelatorioPdf();
        }
    }
}
