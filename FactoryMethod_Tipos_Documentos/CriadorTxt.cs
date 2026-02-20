using FactoryMethod_Tipos_Documentos;

namespace FactoryMethod_Criador_De_Documentos
{
    internal class CriadorTxt : CriadorDocumento
    {
        public override IDocumento CriarDocumento()
        => new Txt();
    }
}
