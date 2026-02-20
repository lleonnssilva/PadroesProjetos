namespace FactoryMethod_Notificacao
{
    public class NotificadorEmail : Notificador
    {
        protected override INotificacao CriarNotificacao()
        {
            return new NotificacaoEmail();
        }
    }

}
