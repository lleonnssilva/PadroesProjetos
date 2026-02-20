namespace Abstract_Factory_FamiliaProdutos
{
    public interface IRefundService
    {
        Task RefundAsync(
        string chargeId,
        decimal amount,
        CancellationToken ct);
    }
    
}
