using Abstract_Factory_FamiliaProdutos.Stripe.Services;

namespace Abstract_Factory_FamiliaProdutos.Stripe
{
    public sealed class StripePaymentFactory(StripeClient client, string webhookSecret) : IPaymentProviderFactory
    {
        public IChargeService CreateChargeService() => new
        StripeChargeService(client);
        public IRefundService CreateRefundService() => new
        StripeRefundService(client);
        public IWebhookVerifier CreateWebhookVerifier() => new StripeWebhookVerifier(webhookSecret);
    }
}
