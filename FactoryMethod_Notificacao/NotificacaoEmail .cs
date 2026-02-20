namespace FactoryMethod_Notificacao
{
    public class NotificacaoEmail : INotificacao
    {
        public void Enviar(string mensagem)
        {
            Console.WriteLine($"Enviando email:{mensagem}");
        }
    }
}
