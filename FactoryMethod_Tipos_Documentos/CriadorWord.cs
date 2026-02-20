namespace FactoryMethod_Tipos_Documentos
{
    public class CriadorWord : CriadorDocumento
    {
        public override IDocumento CriarDocumento()
        => new Word();
    }
}
