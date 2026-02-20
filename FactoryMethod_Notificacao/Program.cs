using FactoryMethod_Notificacao;

class Program
{
    static void Main(string[] args)
    {
        Notificador notificador;

        notificador = new NotificadorEmail();
        notificador.Notificar("Pedido confirmado!");

        notificador = new NotificadorSms();
        notificador.Notificar("Seu código é 1234");

        Console.ReadLine();
    }
}