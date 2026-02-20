namespace Abstract_Factory_FamiliaProdutos.Stripe.Services
{
    public sealed class StripeRefundService(StripeClient client) :IRefundService
    {
        public Task RefundAsync(string chargeId, decimal amount,
        CancellationToken ct)
        {
            // Chamaria o endpoint/SDK de refund da Stripe
            return Task.CompletedTask;
        }
    }
}
