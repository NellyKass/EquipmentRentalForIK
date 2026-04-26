using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.RentalRequest
{
    public class RentalRequestFormEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Status { get; set; } 
}
}
