using Abstract_Factory_FamiliaProdutos.Paypal.Services;

namespace Abstract_Factory_FamiliaProdutos.Paypal
{
    public sealed class PaypalPaymentFactory(PaypalClient client,string webhookCert) : IPaymentProviderFactory
    {
        public IChargeService CreateChargeService() => new
        PaypalChargeService(client);
        public IRefundService CreateRefundService() => new
        PaypalRefundService(client);
        public IWebhookVerifier CreateWebhookVerifier() => new PaypalWebhookVerifier(webhookCert);
    }
}
