using Abstract_Factory_FamiliaProdutos.Paypal;
using Abstract_Factory_FamiliaProdutos.Stripe;

namespace Abstract_Factory_FamiliaProdutos
{
    public class UseCaseFactory
    {
        static IPaymentProviderFactory BuildFactory(string provider)
        {
            return provider switch
            {
                "Stripe" => new StripePaymentFactory(
                    new StripeClient(),
                    webhookSecret: "whsec_xxx"
                ),

                "Paypal" => new PaypalPaymentFactory(
                    new PaypalClient(),
                    webhookCert: "cert_xxx"
                ),

                _ => throw new NotSupportedException(
                    $"Provider inválido: {provider}"
                )
            };
        }

        public async Task Execute()
        {
            var factory = BuildFactory(provider: "Paypal");
            var checkout = new CheckoutService(factory);
            var chargeId = await checkout.CheckoutAsync(199.90m, "BRL", "cust_123", CancellationToken.None);

            var webhook = new WebhookHandler(factory);
            var ok = webhook.Handle(payload: "{}", signatureHeader: "sig");
        }
    }
    

   
}