// Why an order can or can't be placed with the supplier – lets the supplier screen show a clear message.
namespace Hafaka.Supplier
{
    public enum OrderCheck
    {
        Ok,
        SupplierNotHere,
        InvalidOrder,
        NoPrefab, // NOTE: The item has no 3D object, so it couldn't be delivered.
        NotEnoughMoney,
        NoRoomInBackroom
    }
}