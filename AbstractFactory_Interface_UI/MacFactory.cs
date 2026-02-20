using AbstractFactory_Interface_UI.Concretes;
using AbstractFactory_Interface_UI.Interfaces;

namespace AbstractFactory_Interface_UI
{
    public class MacFactory : IGUIFactory
    {
        public IButton CreateButton()
        {
            return new MacButton();
        }

        public ICheckbox CreateCheckbox()
        {
            return new MacCheckbox();
        }
    }
}
