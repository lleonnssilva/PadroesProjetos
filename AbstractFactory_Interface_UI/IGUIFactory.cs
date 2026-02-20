using AbstractFactory_Interface_UI.Interfaces;

namespace AbstractFactory_Interface_UI
{
    public interface IGUIFactory
    {
        IButton CreateButton();
        ICheckbox CreateCheckbox();
    }
}
