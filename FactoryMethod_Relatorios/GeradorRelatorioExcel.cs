namespace FactoryMethod_Relatorios
{
    public class GeradorRelatorioExcel : GeradorRelatorio
    {
        protected override IRelatorio CriarRelatorio()
        {
            return new RelatorioExcel();
        }
    }
}
