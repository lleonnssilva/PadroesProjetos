using AbstractFactory_Interface_UI.Interfaces;

namespace AbstractFactory_Interface_UI.Concretes
{
    public class WindowsButton : IButton
    {
        public void Render()
        {
            Console.WriteLine("Renderizando botão no estilo Windows.");
        }
    }
}
