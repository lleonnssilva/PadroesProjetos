namespace FactoryMethod_Tipos_Documentos
{
    public class CriadorPdf : CriadorDocumento
    {
        public override IDocumento CriarDocumento()
       => new Pdf();
    }
}
