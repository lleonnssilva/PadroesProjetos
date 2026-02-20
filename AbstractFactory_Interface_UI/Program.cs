using AbstractFactory_Interface_UI;
using Application = AbstractFactory_Interface_UI.Application;

IGUIFactory factory;

if (OperatingSystem.IsWindows())
{
    factory = new WindowsFactory();
}
else if (OperatingSystem.IsMacOS())
{
    factory = new MacFactory();
}
else
{
    throw new Exception("Sistema operacional não suportado.");
}

var app = new Application(factory);
app.RenderUI();