namespace Abstract_Factory_FamiliaProdutos.Stripe.Services
{
    public sealed class StripeChargeService(StripeClient client) : IChargeService
    {
        public Task<string> CreateChargeAsync(decimal amount, string
        currency, string customerId, CancellationToken ct)
        {
            // Aqui você chamaria o SDK/HTTP da Stripe.
            // Retornando um id fictício.
            return Task.FromResult($"stripe_charge_{Guid.NewGuid():N}");
        }
    }
}
