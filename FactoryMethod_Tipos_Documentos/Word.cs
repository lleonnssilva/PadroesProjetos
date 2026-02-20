namespace FactoryMethod_Tipos_Documentos
{
    internal class Word : IDocumento
    {
        public void GerarDocumento()
        {
            Console.WriteLine("Documento Word Gerado.");
        }
    }
}
