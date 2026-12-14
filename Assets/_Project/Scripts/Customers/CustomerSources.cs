namespace Hafaka.Customers
{
    public interface ICustomerSource
    {
        // NOTE: How many customers can still come (int.MaxValue = unlimited).
        int RemainingCount { get; }
        bool TryGetNext(out CustomerData customer);
    }

    public class DayCustomerSource : ICustomerSource
    {
        private readonly CustomerFactory _factory;

        public DayCustomerSource(CustomerFactory factory) => _factory = factory;

        public int RemainingCount => int.MaxValue;

        public bool TryGetNext(out CustomerData customer)
        {
            customer = _factory.Create();
            return customer != null;
        }
    }
}