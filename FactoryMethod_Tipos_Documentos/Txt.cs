using FactoryMethod_Tipos_Documentos;

namespace FactoryMethod_Criador_De_Documentos
{
    public class Txt : IDocumento
    {
        public void GerarDocumento()
        {
            Console.WriteLine("Documento Txt Gerado.");
        }
    }
}
