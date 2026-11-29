// What a placement spot is, plus the fixed rules for who can see into each kind.
namespace Hafaka.Storage
{
    public enum SpotKind { Display, Register, FakeWall, Trapdoor, UnderCounter, Backroom }

    public static class SpotRules
    {
        public static bool IsHidingSpot(SpotKind kind) =>
            kind is SpotKind.FakeWall or SpotKind.Trapdoor or SpotKind.UnderCounter;

        // NOTE: Customers only see the display shelves and the register.
        public static bool IsVisibleToCustomers(SpotKind kind) => kind is SpotKind.Display or SpotKind.Register;

        // NOTE: The inspector also sees under the counter and the backroom – fake wall and trapdoor stay hidden.
        public static bool IsVisibleToInspector(SpotKind kind) => kind is not (SpotKind.FakeWall or SpotKind.Trapdoor);
    }
}