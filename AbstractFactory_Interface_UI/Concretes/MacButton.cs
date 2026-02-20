using AbstractFactory_Interface_UI.Interfaces;

namespace AbstractFactory_Interface_UI.Concretes
{
    public class MacButton : IButton
    {
        public void Render()
        {
            Console.WriteLine("Renderizando botão no estilo macOS.");
        }
    }
}
