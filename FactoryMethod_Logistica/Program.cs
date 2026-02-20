using FactoryMethod_Logistica;

Logistica logistica;

Console.WriteLine("Escolha o tipo de transporte (1 - Caminhão, 2 - Navio):");
string escolha = Console.ReadLine();

if (escolha == "1")
    logistica = new LogisticaRodoviaria();
else
    logistica = new LogisticaMaritima();

logistica.PlanejarEntrega();
