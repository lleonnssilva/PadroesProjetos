namespace Abstract_Factory_FamiliaProdutos
{
    public sealed class CheckoutService(IPaymentProviderFactory factory)
    {
        private readonly IChargeService _charges = factory.
        CreateChargeService();
        private readonly IRefundService _refunds = factory.
        CreateRefundService();

        public async Task<string> CheckoutAsync(decimal amount, string currency, string customerId, CancellationToken ct)
        {
            var chargeId = await _charges.CreateChargeAsync(amount, currency, customerId, ct);
            Console.WriteLine($"CheckoutService - CheckoutAsync - {chargeId}");
            return chargeId;
        }
        public Task RefundAsync(string chargeId, decimal amount,
        CancellationToken ct)
        => _refunds.RefundAsync(chargeId, amount, ct);
    }
}

