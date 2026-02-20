namespace Abstract_Factory_FamiliaProdutos
{
    public interface IWebhookVerifier
    {
        bool Verify(
        string payload,
        string signatureHeader);
    }
}
