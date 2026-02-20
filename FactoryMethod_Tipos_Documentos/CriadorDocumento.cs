namespace FactoryMethod_Tipos_Documentos
{
    public abstract class CriadorDocumento
    {
        public abstract IDocumento CriarDocumento();
        public void GerarDocumento()
        {
            var documento = CriarDocumento();
            documento.GerarDocumento();
        }
    }
}
