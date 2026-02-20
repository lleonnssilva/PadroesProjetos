namespace FactoryMethod_Notificacao
{
    public abstract class Notificador
    {
        protected abstract INotificacao CriarNotificacao();
        public void Notificar(string mensagem)
        {
            INotificacao notificacao = CriarNotificacao();
            notificacao.Enviar(mensagem);
        }
    }
}
