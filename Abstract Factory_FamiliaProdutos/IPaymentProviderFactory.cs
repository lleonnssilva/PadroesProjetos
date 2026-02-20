namespace Abstract_Factory_FamiliaProdutos
{
    public interface IPaymentProviderFactory
    {
        IChargeService CreateChargeService();
        IRefundService CreateRefundService();
        IWebhookVerifier CreateWebhookVerifier();
    }
}
