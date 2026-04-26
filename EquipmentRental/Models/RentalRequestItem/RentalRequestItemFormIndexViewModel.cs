namespace EquipmentRental.Models.RentalRequestItem
{
    public class RentalRequestItemFormIndexViewModel
    {
        public int RentalRequestId { get; set; }
        public IEnumerable<EquipmentRental.Data.Models.RentalRequestItem> Items { get; set; }
    }
}
