namespace Abstract_Factory_FamiliaProdutos.Paypal.Services
{
    public sealed class PaypalChargeService(PaypalClient client) :
IChargeService
    {
        public Task<string> CreateChargeAsync(decimal amount, string
        currency, string customerId, CancellationToken ct)
        => Task.FromResult($"paypal_order_{Guid.NewGuid():N}");
}
}
