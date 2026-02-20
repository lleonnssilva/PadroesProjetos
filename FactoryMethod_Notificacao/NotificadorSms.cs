namespace FactoryMethod_Notificacao
{
    public class NotificadorSms:Notificador
    {
        protected override INotificacao CriarNotificacao()
        {
            return new NotificacaoSms();
        }
    }
}
