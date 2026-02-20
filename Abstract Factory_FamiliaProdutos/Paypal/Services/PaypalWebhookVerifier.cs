namespace Abstract_Factory_FamiliaProdutos.Paypal.Services
{
    public sealed class PaypalWebhookVerifier(string cert) :IWebhookVerifier
    {
        public bool Verify(string payload, string signatureHeader)
        => !string.IsNullOrWhiteSpace(payload); // simplificado
    }
}
