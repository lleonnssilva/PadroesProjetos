namespace FactoryMethod_Tipos_Documentos
{
    public class Pdf : IDocumento
    {
        public void GerarDocumento()
        {
            Console.WriteLine("Documento PDF Gerado.");
        }
    }
}
