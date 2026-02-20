using AbstractFactory_Interface_UI.Interfaces;

namespace AbstractFactory_Interface_UI.Concretes
{
    public class WindowsCheckbox : ICheckbox
    {
        public void Render()
        {
            Console.WriteLine("Renderizando checkbox no estilo Windows.");
        }
    }
}
