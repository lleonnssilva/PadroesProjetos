namespace Abstract_Factory_FamiliaProdutos
{
    public sealed class WebhookHandler(IPaymentProviderFactory factory)
    {
        private readonly IWebhookVerifier _verifier = factory.
        CreateWebhookVerifier();
        public bool Handle(string payload, string signatureHeader)
        => _verifier.Verify(payload, signatureHeader);
    }
}
