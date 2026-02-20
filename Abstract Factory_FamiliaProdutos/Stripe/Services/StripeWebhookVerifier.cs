namespace Abstract_Factory_FamiliaProdutos.Stripe.Services
{
    public sealed class StripeWebhookVerifier(string secret) : IWebhookVerifier
    {
        public bool Verify(string payload, string signatureHeader)
        {
            // Verificação de assinatura (ex.: HMAC) — simplificado
            return !string.IsNullOrWhiteSpace(signatureHeader);
        }
    }
}
