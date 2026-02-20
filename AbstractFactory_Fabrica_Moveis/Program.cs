using AbstractFactory_Fabrica_Moveis;
using AbstractFactory_Fabrica_Moveis.Concretes.ArtDeco;
using AbstractFactory_Fabrica_Moveis.Concretes.Moderna;
using AbstractFactory_Fabrica_Moveis.Concretes.Vitoriano;

Console.WriteLine("--- Fábrica de Móveis ---");
Console.WriteLine("");
Console.WriteLine("1- Linha Moderna");
IMobiliarioFactory factory = new ModernoFactory();
Loja loja = new Loja(factory);
loja.MostrarProdutos();

Console.WriteLine("");
Console.WriteLine("2- Linha Vitoriana");
factory = new VitorianoFactory();
loja = new Loja(factory);
loja.MostrarProdutos();


Console.WriteLine("");
Console.WriteLine("3- Linha ArtDeco");

factory = new ArtDecoFactory(); 
loja = new Loja(factory);
loja.MostrarProdutos();
