namespace Abstract_Factory_FamiliaProdutos.Paypal.Services
{
    public sealed class PaypalRefundService(PaypalClient client) :
IRefundService
    {
        public Task RefundAsync(string chargeId, decimal amount,
        CancellationToken ct)
        => Task.CompletedTask;
    }
}
