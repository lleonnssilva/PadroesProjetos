namespace Abstract_Factory_FamiliaProdutos
{
    public interface IChargeService
    {
        Task<string> CreateChargeAsync(
        decimal amount,
        string currency,
        string customerId,
        CancellationToken cancellationToken);
    }
   
}
