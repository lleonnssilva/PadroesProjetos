using AbstractFactory_Interface_UI.Concretes;
using AbstractFactory_Interface_UI.Interfaces;

namespace AbstractFactory_Interface_UI
{
    public class WindowsFactory : IGUIFactory
    {
        public IButton CreateButton()
        {
            return new WindowsButton();
        }

        public ICheckbox CreateCheckbox()
        {
            return new WindowsCheckbox();
        }
    }
}
