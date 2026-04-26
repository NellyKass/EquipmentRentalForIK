namespace EquipmentRental.Models.EquipmentItem
{
    public class EquipmentItemFormIndexViewModel
    {
        public IEnumerable<EquipmentRental.Data.Models.EquipmentItem> Items { get; set; }
        public string SearchString { get; set; }
    }
}
