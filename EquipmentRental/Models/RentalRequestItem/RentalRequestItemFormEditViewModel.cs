using EquipmentRental.Constants;
using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.RentalRequestItem
{
    public class RentalRequestItemFormEditViewModel
    {
        public int Id { get; set; }

        public string EquipmentName { get; set; }

        [Required]
        [Range(ValidationConstants.RentalRequestItem.MinRequestedQuantity, ValidationConstants.RentalRequestItem.MaxRequestedQuantity)]
        public int RequestedQuantity { get; set; }

    }
}
