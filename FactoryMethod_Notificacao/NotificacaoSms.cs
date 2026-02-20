namespace FactoryMethod_Notificacao
{
    public class NotificacaoSms : INotificacao
    {
        public void Enviar(string mensagem)
        {
            Console.WriteLine($"Enviando notificação Sms:{mensagem}");
        }
    }
}
