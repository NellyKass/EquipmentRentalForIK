namespace EquipmentRental.Models.RentalRequest
{
    public class RentalRequestFormDetailsViewModel
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public string Comment { get; set; }
        public string UserFullName { get; set; }

        // Списък с конкретните наети предмети
        public List<RentalRequestItemViewModel> Items { get; set; } = new List<RentalRequestItemViewModel>();

    }
    public class RentalRequestItemViewModel
    {
        public string EquipmentName { get; set; }
        public int RequestedQuantity { get; set; }
    }
}
