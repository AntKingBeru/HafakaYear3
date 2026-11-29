// Where a shift's customers come from (Strategy): new random customers by day, the sent-over roster by night.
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

    public class NightCustomerSource : ICustomerSource
    {
        private readonly NightShiftRoster _roster;

        public NightCustomerSource(NightShiftRoster roster) => _roster = roster;

        public int RemainingCount => _roster.EligibleCount;

        public bool TryGetNext(out CustomerData customer) => _roster.TryTakeNext(out customer);
    }
}