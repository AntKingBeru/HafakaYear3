// Why an order can or can't be placed – lets the PC's order page show a clear message.
namespace Hafaka.Supplier
{
    public enum OrderCheck
    {
        Ok,
        NotOpen, // NOTE: Orders are only taken after the shift.
        RentDue,
        InvalidOrder,
        NotSoldYet, // NOTE: Before the item's Available From Day.
        NoPrefab, // NOTE: The item has no 3D object, so it couldn't be delivered.
        NotEnoughMoney,
        NoRoomInBackroom
    }
}